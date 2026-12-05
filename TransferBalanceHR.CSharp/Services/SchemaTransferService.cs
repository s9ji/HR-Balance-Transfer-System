using System.Data;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using TransferBalanceHR.Models;

namespace TransferBalanceHR.Services;

public sealed class SchemaTransferService
{
    private static readonly Regex GoBatchRegex = new(@"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public async Task<bool> DatabaseExistsAsync(ConnectionSettings settings, string dbName, CancellationToken ct = default)
    {
        var result = await SqlConnectionFactory.ExecuteScalarAsync(
            settings,
            "SELECT DB_ID(@name)",
            "master",
            ct,
            new SqlParameter("@name", dbName));
        return result != null && result != DBNull.Value;
    }

    public async Task<string> BackupDatabaseAsync(
        ConnectionSettings source,
        string backupFolder,
        string suffixTag,
        Action<string, LogLevel> log,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(backupFolder))
            throw new TransferException("النسخ الاحتياطي", "يرجى تحديد مسار مجلد النسخ الاحتياطي.");

        if (!Directory.Exists(backupFolder))
            Directory.CreateDirectory(backupFolder);

        string fileName = Path.Combine(backupFolder, $"{source.DatabaseName}_{suffixTag}_{DateTime.Now:yyyy-MM-dd_HHmm}.bak");
        log($"جاري أخذ نسخة احتياطية من قاعدة البيانات [{source.DatabaseName}] إلى: {fileName}", LogLevel.Info);

        string sql = $@"
BACKUP DATABASE [{EscapeBracket(source.DatabaseName)}]
TO DISK = @path
WITH FORMAT, NAME = @setName;";

        try
        {
            await SqlConnectionFactory.ExecuteNonQueryAsync(
                source,
                sql,
                "master",
                ct,
                new SqlParameter("@path", fileName),
                new SqlParameter("@setName", $"Full Backup of {source.DatabaseName}"));

            log("تم إنشاء النسخة الاحتياطية بنجاح.", LogLevel.Success);
            return fileName;
        }
        catch (SqlException ex)
        {
            throw new TransferException("النسخ الاحتياطي", SqlConnectionFactory.TranslateSqlException(ex, "إنشاء النسخة الاحتياطية"), ex);
        }
    }

    public async Task DropDatabaseIfExistsAsync(
        ConnectionSettings settings,
        string dbName,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dbName)) return;

        string sql = $@"
IF EXISTS (SELECT 1 FROM sys.databases WHERE name = @name)
BEGIN
    ALTER DATABASE [{EscapeBracket(dbName)}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [{EscapeBracket(dbName)}];
END";

        await SqlConnectionFactory.ExecuteNonQueryAsync(
            settings,
            sql,
            "master",
            ct,
            new SqlParameter("@name", dbName));
    }

    public async Task CreateTargetDatabaseAsync(
        ConnectionSettings target,
        string newDbName,
        string? customDataFolder,
        Func<string, bool>? confirmOverwriteCallback,
        Action<string, LogLevel> log,
        CancellationToken ct = default)
    {
        if (await DatabaseExistsAsync(target, newDbName, ct))
        {
            bool overwrite = false;
            if (confirmOverwriteCallback != null)
            {
                overwrite = confirmOverwriteCallback(newDbName);
            }

            if (overwrite)
            {
                log($"قاعدة البيانات [{newDbName}] موجودة مسبقاً، جاري حذفها وإعادة إنشائها نظيفة بناءً على اختيار المستخدم...", LogLevel.Warning);
                await DropDatabaseIfExistsAsync(target, newDbName, ct);
            }
            else
            {
                throw new TransferException(
                    "إنشاء قاعدة البيانات الجديدة",
                    $"قاعدة البيانات [{newDbName}] موجودة مسبقاً على السيرفر الهدف [{target.ServerName}]. يرجى اختيار اسم آخر أو استخدام خيار النقل إلى قاعدة موجودة.");
            }
        }

        log($"جاري إنشاء قاعدة البيانات الجديدة [{newDbName}] على السيرفر [{target.ServerName}] ({target.ServerVersionDisplay})...", LogLevel.Info);

        string sql;
        if (!string.IsNullOrWhiteSpace(customDataFolder))
        {
            if (!Directory.Exists(customDataFolder))
                Directory.CreateDirectory(customDataFolder);

            string mdfPath = Path.Combine(customDataFolder, $"{newDbName}.mdf");
            string ldfPath = Path.Combine(customDataFolder, $"{newDbName}_log.ldf");
            sql = $@"
CREATE DATABASE [{EscapeBracket(newDbName)}]
ON PRIMARY (NAME = N'{EscapeSqlLiteral(newDbName)}', FILENAME = N'{EscapeSqlLiteral(mdfPath)}', SIZE = 50MB, FILEGROWTH = 10MB)
LOG ON (NAME = N'{EscapeSqlLiteral(newDbName)}_log', FILENAME = N'{EscapeSqlLiteral(ldfPath)}', SIZE = 10MB, FILEGROWTH = 10MB)
COLLATE Arabic_CI_AS;";
        }
        else
        {
            sql = $"CREATE DATABASE [{EscapeBracket(newDbName)}] COLLATE Arabic_CI_AS;";
        }

        try
        {
            await SqlConnectionFactory.ExecuteNonQueryAsync(target, sql, "master", ct);
            target.DatabaseName = newDbName;
            log($"تم إنشاء قاعدة البيانات [{newDbName}] بنجاح.", LogLevel.Success);
        }
        catch (SqlException ex)
        {
            throw new TransferException("إنشاء قاعدة البيانات الجديدة", SqlConnectionFactory.TranslateSqlException(ex, $"إنشاء القاعدة [{newDbName}]"), ex);
        }
    }

    /// <summary>
    /// توليد وتطبيق بنية قاعدة البيانات (الجداول، الفهارس، الدوال، العروض، الإجراءات)
    /// باستخدام كتالوجات SQL القياسية المتوافقة مع SQL Server 2008 حتى 2022+.
    /// </summary>
    public async Task ScriptAndApplySchemaAsync(
        ConnectionSettings source,
        ConnectionSettings target,
        Action<string, LogLevel> log,
        CancellationToken ct = default)
    {
        log($"جاري قراءة بنية قاعدة البيانات المصدر [{source.DatabaseName}] وتطبيقها على [{target.DatabaseName}] ({target.ServerVersionDisplay})...", LogLevel.Info);

        var brokenObjects = await GetBrokenDependentObjectsAsync(source, ct);

        await using var sourceConn = await SqlConnectionFactory.OpenConnectionAsync(source, source.DatabaseName, ct);
        await using var targetConn = await SqlConnectionFactory.OpenConnectionAsync(target, target.DatabaseName, ct);

        // 1. الجداول + القيود الأساسية + الفهارس
        await TransferTablesSchemaAsync(sourceConn, targetConn, log, ct);

        // 2. الدوال (UDFs)
        await TransferSqlModulesAsync(
            sourceConn,
            targetConn,
            "o.type IN ('FN', 'IF', 'TF')",
            "الدوال البرمجية",
            brokenObjects,
            name => string.Equals(name, "VacationBalance", StringComparison.OrdinalIgnoreCase),
            log,
            ct);

        // 3. العروض (Views) مرتبة حسب الاعتماديات
        await TransferViewsOrderedAsync(sourceConn, targetConn, brokenObjects, log, ct);

        // 4. الإجراءات المخزنة (Stored Procedures)
        await TransferSqlModulesAsync(
            sourceConn,
            targetConn,
            "o.type = 'P'",
            "الإجراءات المخزنة",
            brokenObjects,
            _ => false,
            log,
            ct);

        log("تم الانتهاء من بناء هيكل قاعدة البيانات الهدف بنجاح.", LogLevel.Success);
    }

    public async Task TransferTablesSchemaAsync(
        ConnectionSettings source,
        ConnectionSettings target,
        Action<string, LogLevel> log,
        CancellationToken ct = default)
    {
        await using var sourceConn = await SqlConnectionFactory.OpenConnectionAsync(source, source.DatabaseName, ct);
        await using var targetConn = await SqlConnectionFactory.OpenConnectionAsync(target, target.DatabaseName, ct);
        await TransferTablesSchemaAsync(sourceConn, targetConn, log, ct);
    }

    private static async Task TransferTablesSchemaAsync(
        SqlConnection sourceConn,
        SqlConnection targetConn,
        Action<string, LogLevel> log,
        CancellationToken ct)
    {
        var tablesDt = new DataTable();
        using (var da = new SqlDataAdapter(@"
SELECT t.object_id, SCHEMA_NAME(t.schema_id) AS SchemaName, t.name AS TableName
FROM sys.tables t
WHERE t.is_ms_shipped = 0 AND t.name <> 'sysdiagrams'
ORDER BY t.name", sourceConn))
        {
            da.Fill(tablesDt);
        }

        var colsDt = new DataTable();
        using (var da = new SqlDataAdapter(@"
SELECT
    c.object_id,
    c.column_id,
    c.name AS ColumnName,
    tp.name AS TypeName,
    c.max_length,
    c.precision,
    c.scale,
    c.is_nullable,
    c.is_identity,
    CAST(ISNULL(ic.seed_value, 1) AS BIGINT) AS SeedValue,
    CAST(ISNULL(ic.increment_value, 1) AS BIGINT) AS IncrementValue,
    c.is_computed,
    cc.[definition] AS ComputedDef,
    cc.is_persisted,
    dc.name AS DefaultName,
    dc.[definition] AS DefaultDef
FROM sys.columns c
INNER JOIN sys.types tp ON c.user_type_id = tp.user_type_id
LEFT JOIN sys.identity_columns ic ON ic.object_id = c.object_id AND ic.column_id = c.column_id
LEFT JOIN sys.computed_columns cc ON cc.object_id = c.object_id AND cc.column_id = c.column_id
LEFT JOIN sys.default_constraints dc ON dc.parent_object_id = c.object_id AND dc.parent_column_id = c.column_id
WHERE c.object_id IN (SELECT object_id FROM sys.tables WHERE is_ms_shipped = 0)
ORDER BY c.object_id, c.column_id", sourceConn))
        {
            da.Fill(colsDt);
        }

        var indexesDt = new DataTable();
        using (var da = new SqlDataAdapter(@"
SELECT
    i.object_id,
    i.index_id,
    i.name AS IndexName,
    i.type_desc,
    i.is_primary_key,
    i.is_unique,
    i.is_unique_constraint,
    c.name AS ColumnName,
    ic.is_descending_key,
    ic.is_included_column,
    ic.key_ordinal,
    ic.index_column_id
FROM sys.indexes i
INNER JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id
INNER JOIN sys.columns c ON ic.object_id = c.object_id AND ic.column_id = c.column_id
WHERE i.object_id IN (SELECT object_id FROM sys.tables WHERE is_ms_shipped = 0)
  AND i.type > 0
ORDER BY i.object_id, i.index_id, ic.is_included_column, ic.key_ordinal, ic.index_column_id", sourceConn))
        {
            da.Fill(indexesDt);
        }

        var colsByTable = colsDt.AsEnumerable().GroupBy(r => Convert.ToInt32(r["object_id"])).ToDictionary(g => g.Key, g => g.ToList());
        var idxByTable = indexesDt.AsEnumerable().GroupBy(r => Convert.ToInt32(r["object_id"])).ToDictionary(g => g.Key, g => g.ToList());

        log($"جاري إنشاء الجداول والفهارس ({tablesDt.Rows.Count} جدول)...", LogLevel.Info);

        int createdCount = 0;
        foreach (DataRow tRow in tablesDt.Rows)
        {
            ct.ThrowIfCancellationRequested();
            int objId = Convert.ToInt32(tRow["object_id"]);
            string schema = tRow["SchemaName"].ToString()!;
            string tableName = tRow["TableName"].ToString()!;

            if (!colsByTable.TryGetValue(objId, out var cols) || cols.Count == 0)
                continue;

            var sb = new StringBuilder();
            sb.AppendLine($"IF OBJECT_ID(N'[{EscapeSqlLiteral(schema)}].[{EscapeSqlLiteral(tableName)}]', 'U') IS NULL");
            sb.AppendLine("BEGIN");
            sb.AppendLine($"CREATE TABLE [{schema}].[{tableName}] (");

            var colLines = new List<string>();
            var defaultStatements = new List<string>();

            foreach (var col in cols)
            {
                string colName = col["ColumnName"].ToString()!;
                bool isComputed = Convert.ToBoolean(col["is_computed"]);

                if (isComputed)
                {
                    string compDef = col["ComputedDef"]?.ToString() ?? "NULL";
                    bool persisted = col["is_persisted"] != DBNull.Value && Convert.ToBoolean(col["is_persisted"]);
                    colLines.Add($"    [{colName}] AS {compDef}{(persisted ? " PERSISTED" : "")}");
                    continue;
                }

                string typeSql = FormatColumnType(col);
                bool isNullable = Convert.ToBoolean(col["is_nullable"]);
                bool isIdentity = Convert.ToBoolean(col["is_identity"]);
                string idSql = isIdentity ? $" IDENTITY({col["SeedValue"]},{col["IncrementValue"]})" : "";
                string nullSql = isNullable ? " NULL" : " NOT NULL";

                colLines.Add($"    [{colName}] {typeSql}{idSql}{nullSql}");

                if (col["DefaultDef"] != DBNull.Value)
                {
                    string defName = col["DefaultName"].ToString()!;
                    string defExpr = col["DefaultDef"].ToString()!;
                    defaultStatements.Add($"ALTER TABLE [{schema}].[{tableName}] ADD CONSTRAINT [{defName}] DEFAULT {defExpr} FOR [{colName}];");
                }
            }

            if (idxByTable.TryGetValue(objId, out var idxRows))
            {
                var pkGroup = idxRows.Where(r => Convert.ToBoolean(r["is_primary_key"])).ToList();
                if (pkGroup.Count > 0)
                {
                    string pkName = pkGroup[0]["IndexName"].ToString()!;
                    string pkType = pkGroup[0]["type_desc"].ToString()!.Contains("CLUSTERED") && !pkGroup[0]["type_desc"].ToString()!.Contains("NONCLUSTERED")
                        ? "CLUSTERED"
                        : "NONCLUSTERED";
                    var pkCols = pkGroup.Select(r => $"[{r["ColumnName"]}] {(Convert.ToBoolean(r["is_descending_key"]) ? "DESC" : "ASC")}");
                    colLines.Add($"    CONSTRAINT [{pkName}] PRIMARY KEY {pkType} ({string.Join(", ", pkCols)})");
                }
            }

            sb.AppendLine(string.Join("," + Environment.NewLine, colLines));
            sb.AppendLine(");");
            foreach (var defStmt in defaultStatements)
                sb.AppendLine(defStmt);
            sb.AppendLine("END");

            try
            {
                await using var cmd = new SqlCommand(sb.ToString(), targetConn) { CommandTimeout = 0 };
                await cmd.ExecuteNonQueryAsync(ct);
                createdCount++;
            }
            catch (SqlException ex)
            {
                if (ct.IsCancellationRequested) throw new OperationCanceledException(ct);
                log($"تحذير أثناء إنشاء الجدول [{tableName}]: {ex.Message}", LogLevel.Warning);
                continue;
            }

            // إنشاء الفهارس الإضافية والـ Unique Constraints
            if (idxByTable.TryGetValue(objId, out var allIdx))
            {
                var extraGroups = allIdx
                    .Where(r => !Convert.ToBoolean(r["is_primary_key"]))
                    .GroupBy(r => Convert.ToInt32(r["index_id"]));

                foreach (var grp in extraGroups)
                {
                    var first = grp.First();
                    string idxName = first["IndexName"].ToString()!;
                    bool isUniqueConst = Convert.ToBoolean(first["is_unique_constraint"]);
                    bool isUnique = Convert.ToBoolean(first["is_unique"]);
                    string idxType = first["type_desc"].ToString()!;

                    var keyCols = grp.Where(r => !Convert.ToBoolean(r["is_included_column"]))
                        .Select(r => $"[{r["ColumnName"]}] {(Convert.ToBoolean(r["is_descending_key"]) ? "DESC" : "ASC")}")
                        .ToList();

                    if (keyCols.Count == 0) continue;

                    var incCols = grp.Where(r => Convert.ToBoolean(r["is_included_column"]))
                        .Select(r => $"[{r["ColumnName"]}]")
                        .ToList();

                    string idxSql;
                    if (isUniqueConst)
                    {
                        idxSql = $"ALTER TABLE [{schema}].[{tableName}] ADD CONSTRAINT [{idxName}] UNIQUE NONCLUSTERED ({string.Join(", ", keyCols)});";
                    }
                    else
                    {
                        string uniqueKw = isUnique ? "UNIQUE " : "";
                        string clusKw = idxType == "CLUSTERED" ? "CLUSTERED " : "NONCLUSTERED ";
                        string incKw = incCols.Count > 0 ? $" INCLUDE ({string.Join(", ", incCols)})" : "";
                        idxSql = $"CREATE {uniqueKw}{clusKw}INDEX [{idxName}] ON [{schema}].[{tableName}] ({string.Join(", ", keyCols)}){incKw};";
                    }

                    try
                    {
                        await using var idxCmd = new SqlCommand(idxSql, targetConn) { CommandTimeout = 0 };
                        await idxCmd.ExecuteNonQueryAsync(ct);
                    }
                    catch (SqlException ex)
                    {
                        if (ct.IsCancellationRequested) throw new OperationCanceledException(ct);
                        log($"تحذير أثناء إنشاء الفهرس [{idxName}] على [{tableName}]: {ex.Message}", LogLevel.Warning);
                    }
                }
            }
        }

        log($"تم إنشاء {createdCount} جدول بنجاح.", LogLevel.Success);
    }

    private static async Task TransferViewsOrderedAsync(
        SqlConnection sourceConn,
        SqlConnection targetConn,
        HashSet<string> brokenObjects,
        Action<string, LogLevel> log,
        CancellationToken ct)
    {
        var viewsDt = new DataTable();
        using (var da = new SqlDataAdapter(@"
SELECT o.object_id, o.name AS ObjName, m.[definition] AS ObjDef
FROM sys.objects o
INNER JOIN sys.sql_modules m ON o.object_id = m.object_id
WHERE o.type = 'V' AND o.is_ms_shipped = 0 AND o.name LIKE 'vew%'
ORDER BY o.name", sourceConn))
        {
            da.Fill(viewsDt);
        }

        var depsDt = new DataTable();
        using (var da = new SqlDataAdapter(@"
SELECT DISTINCT OBJECT_NAME(referencing_id) AS ViewName, referenced_entity_name AS RefName
FROM sys.sql_expression_dependencies
WHERE referencing_id IN (SELECT object_id FROM sys.objects WHERE type = 'V' AND name LIKE 'vew%')
  AND referenced_entity_name LIKE 'vew%'", sourceConn))
        {
            da.Fill(depsDt);
        }

        var defs = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (DataRow r in viewsDt.Rows)
        {
            string name = r["ObjName"].ToString()!;
            if (brokenObjects.Contains(name)) continue;
            string def = r["ObjDef"]?.ToString() ?? "";
            if (!string.IsNullOrWhiteSpace(def))
                defs[name] = def;
        }

        var depMap = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        foreach (DataRow r in depsDt.Rows)
        {
            string v = r["ViewName"]?.ToString() ?? "";
            string refV = r["RefName"]?.ToString() ?? "";
            if (!defs.ContainsKey(v) || !defs.ContainsKey(refV) || string.Equals(v, refV, StringComparison.OrdinalIgnoreCase))
                continue;
            if (!depMap.TryGetValue(v, out var list))
            {
                list = new List<string>();
                depMap[v] = list;
            }
            list.Add(refV);
        }

        var ordered = TopologicalSort(defs.Keys, depMap);
        log($"جاري إنشاء العروض ({ordered.Count} عرض)...", LogLevel.Info);

        int created = 0;
        foreach (string vName in ordered)
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                await ExecuteBatchesAsync(defs[vName], targetConn, ct);
                created++;
            }
            catch (SqlException ex)
            {
                if (ct.IsCancellationRequested) throw new OperationCanceledException(ct);
                log($"تحذير: تعذر إنشاء العرض [{vName}]: {ex.Message}", LogLevel.Warning);
            }
        }

        log($"تم إنشاء {created} من أصل {ordered.Count} عرض.", LogLevel.Success);
    }

    private static async Task TransferSqlModulesAsync(
        SqlConnection sourceConn,
        SqlConnection targetConn,
        string typeFilterSql,
        string label,
        HashSet<string> brokenObjects,
        Func<string, bool> skipPredicate,
        Action<string, LogLevel> log,
        CancellationToken ct)
    {
        var dt = new DataTable();
        using (var da = new SqlDataAdapter($@"
SELECT o.name AS ObjName, m.[definition] AS ObjDef
FROM sys.objects o
INNER JOIN sys.sql_modules m ON o.object_id = m.object_id
WHERE {typeFilterSql} AND o.is_ms_shipped = 0
ORDER BY o.name", sourceConn))
        {
            da.Fill(dt);
        }

        log($"جاري إنشاء {label} ({dt.Rows.Count} عنصر)...", LogLevel.Info);

        int created = 0;
        foreach (DataRow row in dt.Rows)
        {
            ct.ThrowIfCancellationRequested();
            string name = row["ObjName"].ToString()!;
            if (brokenObjects.Contains(name) || skipPredicate(name))
                continue;

            string def = row["ObjDef"]?.ToString() ?? "";
            if (string.IsNullOrWhiteSpace(def))
                continue;

            try
            {
                await ExecuteBatchesAsync(def, targetConn, ct);
                created++;
            }
            catch (SqlException ex)
            {
                if (ct.IsCancellationRequested) throw new OperationCanceledException(ct);
                log($"تحذير: تعذر نقل {label} [{name}]: {ex.Message}", LogLevel.Warning);
            }
        }

        log($"تم إنشاء {created} من أصل {dt.Rows.Count} ({label}).", LogLevel.Success);
    }

    public async Task TransferTriggersAsync(
        ConnectionSettings source,
        ConnectionSettings target,
        Action<string, LogLevel> log,
        CancellationToken ct = default)
    {
        log("جاري نقل القوادح (Triggers) إلى قاعدة البيانات الهدف...", LogLevel.Info);

        var dt = await SqlConnectionFactory.ExecuteDataTableAsync(source, @"
SELECT obj.name AS TriggerName, m.[definition] AS TriggerDef
FROM sys.sql_modules m
INNER JOIN sys.objects obj ON obj.object_id = m.object_id
WHERE obj.type = 'TR'", source.DatabaseName, ct);

        await using var targetConn = await SqlConnectionFactory.OpenConnectionAsync(target, target.DatabaseName, ct);

        int successCount = 0;
        foreach (DataRow row in dt.Rows)
        {
            ct.ThrowIfCancellationRequested();
            string name = row["TriggerName"]?.ToString() ?? "";
            string def = row["TriggerDef"]?.ToString() ?? "";

            if (string.Equals(name, "trgRowVersion_tblInv_ItemsEntries", StringComparison.OrdinalIgnoreCase))
                continue;

            if (string.IsNullOrWhiteSpace(def))
                continue;

            try
            {
                await ExecuteBatchesAsync(def, targetConn, ct);
                successCount++;
            }
            catch (SqlException ex)
            {
                if (ct.IsCancellationRequested) throw new OperationCanceledException(ct);
                log($"تحذير: تعذر إنشاء القادح [{name}]: {ex.Message}", LogLevel.Warning);
            }
        }

        try
        {
            await using var dropCmd = new SqlCommand(@"
IF EXISTS (SELECT 1 FROM sys.triggers WHERE name = 'trgRowVersion_tblInv_ItemsEntries')
    DROP TRIGGER [dbo].[trgRowVersion_tblInv_ItemsEntries];", targetConn);
            await dropCmd.ExecuteNonQueryAsync(ct);
        }
        catch { /* ignore */ }

        log($"تم نقل {successCount} من أصل {dt.Rows.Count} قادح (Trigger).", LogLevel.Success);
    }

    public async Task TransferForeignKeysAsync(
        ConnectionSettings source,
        ConnectionSettings target,
        Action<string, LogLevel> log,
        CancellationToken ct = default)
    {
        log("جاري بناء علاقات الجداول (Foreign Keys) في قاعدة البيانات الهدف...", LogLevel.Info);

        var dtFk = await SqlConnectionFactory.ExecuteDataTableAsync(source, @"
SELECT
    fk.object_id AS FkObjectId,
    OBJECT_SCHEMA_NAME(fk.parent_object_id) AS ParentSchema,
    OBJECT_NAME(fk.parent_object_id) AS ParentTable,
    fk.name AS ConstraintName,
    OBJECT_SCHEMA_NAME(fk.referenced_object_id) AS RefSchema,
    OBJECT_NAME(fk.referenced_object_id) AS RefTable,
    fk.is_disabled,
    fk.is_not_for_replication,
    fk.delete_referential_action,
    fk.update_referential_action
FROM sys.foreign_keys fk
ORDER BY ParentTable, ConstraintName", source.DatabaseName, ct);

        var dtCols = await SqlConnectionFactory.ExecuteDataTableAsync(source, @"
SELECT
    fkc.constraint_object_id AS FkObjectId,
    COL_NAME(fkc.parent_object_id, fkc.parent_column_id) AS FkCol,
    COL_NAME(fkc.referenced_object_id, fkc.referenced_column_id) AS PkCol
FROM sys.foreign_key_columns fkc
ORDER BY fkc.constraint_object_id, fkc.constraint_column_id", source.DatabaseName, ct);

        var colsByFk = dtCols.AsEnumerable()
            .GroupBy(r => Convert.ToInt32(r["FkObjectId"]))
            .ToDictionary(
                g => g.Key,
                g => (
                    FkCols: g.Select(r => $"[{r["FkCol"]}]").ToList(),
                    PkCols: g.Select(r => $"[{r["PkCol"]}]").ToList()
                ));

        await using var targetConn = await SqlConnectionFactory.OpenConnectionAsync(target, target.DatabaseName, ct);

        int created = 0;
        foreach (DataRow row in dtFk.Rows)
        {
            ct.ThrowIfCancellationRequested();
            int fkId = Convert.ToInt32(row["FkObjectId"]);
            if (!colsByFk.TryGetValue(fkId, out var cols)) continue;

            string pSchema = row["ParentSchema"].ToString()!;
            string pTable = row["ParentTable"].ToString()!;
            string cName = row["ConstraintName"].ToString()!;
            string rSchema = row["RefSchema"].ToString()!;
            string rTable = row["RefTable"].ToString()!;
            bool isDisabled = Convert.ToBoolean(row["is_disabled"]);
            bool notForRepl = Convert.ToBoolean(row["is_not_for_replication"]);
            int delAct = Convert.ToInt32(row["delete_referential_action"]);
            int updAct = Convert.ToInt32(row["update_referential_action"]);

            string checkClause = isDisabled ? "WITH NOCHECK" : "WITH CHECK";
            string sql = $@"
IF OBJECT_ID(N'[{EscapeSqlLiteral(pSchema)}].[{EscapeSqlLiteral(pTable)}]', 'U') IS NOT NULL
   AND OBJECT_ID(N'[{EscapeSqlLiteral(rSchema)}].[{EscapeSqlLiteral(rTable)}]', 'U') IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'{EscapeSqlLiteral(cName)}')
BEGIN
    ALTER TABLE [{pSchema}].[{pTable}] {checkClause} ADD CONSTRAINT [{cName}]
    FOREIGN KEY ({string.Join(", ", cols.FkCols)})
    REFERENCES [{rSchema}].[{rTable}] ({string.Join(", ", cols.PkCols)})
    ON UPDATE {ReferentialActionSql(updAct)}
    ON DELETE {ReferentialActionSql(delAct)}
    {(notForRepl ? "NOT FOR REPLICATION" : "")};
END";

            try
            {
                await using var cmd = new SqlCommand(sql, targetConn) { CommandTimeout = 0 };
                await cmd.ExecuteNonQueryAsync(ct);
                created++;
            }
            catch (SqlException ex)
            {
                if (ct.IsCancellationRequested) throw new OperationCanceledException(ct);
                log($"تحذير: تعذر إنشاء العلاقة [{cName}] على الجدول [{pTable}]: {ex.Message}", LogLevel.Warning);
            }
        }

        log($"تم بناء {created} علاقة (Foreign Key) من أصل {dtFk.Rows.Count}.", LogLevel.Success);
    }

    public async Task FastBackupRestoreTransferAsync(
        ConnectionSettings source,
        ConnectionSettings target,
        TransferOptions options,
        Action<string, LogLevel> log,
        CancellationToken ct = default)
    {
        if (!SqlConnectionFactory.IsSameServer(source, target))
        {
            throw new TransferException(
                "النقل السريع (Backup/Restore)",
                "خيار النقل السريع عبر النسخ الاحتياطي والاستعادة يعمل فقط عندما يكون السيرفر المصدر والهدف هما نفس السيرفر. للنقل بين سيرفرين مختلفين استخدم خيار (إنشاء قاعدة بيانات جديدة).");
        }

        if (target.ServerMajorVersion < source.ServerMajorVersion)
        {
            throw new TransferException(
                "النقل السريع (Backup/Restore)",
                $"لا يدعم SQL Server استعادة نسخة احتياطية من إصدار أحدث ({source.ServerVersionDisplay}) إلى إصدار أقدم ({target.ServerVersionDisplay}). يرجى استخدام خيار (إنشاء قاعدة بيانات جديدة) الذي يدعم النقل بين جميع الإصدارات.");
        }

        string bakFolder = string.IsNullOrWhiteSpace(options.BackupFolderPath)
            ? Path.Combine(AppContext.BaseDirectory, "Backups")
            : options.BackupFolderPath;

        string bakFile = await BackupDatabaseAsync(source, bakFolder, "FAST", log, ct);
        string newDb = target.DatabaseName;

        if (await DatabaseExistsAsync(target, newDb, ct))
            throw new TransferException("النقل السريع", $"قاعدة البيانات [{newDb}] موجودة مسبقاً.");

        log($"جاري استعادة النسخة الاحتياطية باسم [{newDb}]...", LogLevel.Info);

        var fileList = await SqlConnectionFactory.ExecuteDataTableAsync(
            source,
            "RESTORE FILELISTONLY FROM DISK = @bak",
            "master",
            ct,
            new SqlParameter("@bak", bakFile));

        if (fileList.Rows.Count < 2)
            throw new TransferException("النقل السريع", "تعذر قراءة الملفات المنطقية من النسخة الاحتياطية.");

        string logicalData = fileList.Rows[0]["LogicalName"].ToString()!;
        string logicalLog = fileList.Rows[1]["LogicalName"].ToString()!;
        string dataDir = string.IsNullOrWhiteSpace(options.NewDatabaseDataFolderPath) ? bakFolder : options.NewDatabaseDataFolderPath;
        if (!Directory.Exists(dataDir)) Directory.CreateDirectory(dataDir);

        string restoreSql = $@"
RESTORE DATABASE [{EscapeBracket(newDb)}]
FROM DISK = @bak
WITH MOVE @logicalData TO @mdf,
     MOVE @logicalLog TO @ldf,
     NOUNLOAD;";

        await SqlConnectionFactory.ExecuteNonQueryAsync(
            source,
            restoreSql,
            "master",
            ct,
            new SqlParameter("@bak", bakFile),
            new SqlParameter("@logicalData", logicalData),
            new SqlParameter("@mdf", Path.Combine(dataDir, $"{newDb}.mdf")),
            new SqlParameter("@logicalLog", logicalLog),
            new SqlParameter("@ldf", Path.Combine(dataDir, $"{newDb}_log.ldf")));

        log("تمت استعادة القاعدة. جاري تفريغ سجلات العمليات والاحتفاظ بالأدلة...", LogLevel.Info);

        const string clearSql = $@"
BEGIN TRY
    BEGIN TRAN;
    DECLARE @sql NVARCHAR(MAX) = N'';

    SELECT @sql = @sql + N'ALTER TABLE ' + QUOTENAME(SCHEMA_NAME(schema_id)) + N'.' + QUOTENAME(name) + N' NOCHECK CONSTRAINT ALL; '
                        + N'ALTER TABLE ' + QUOTENAME(SCHEMA_NAME(schema_id)) + N'.' + QUOTENAME(name) + N' DISABLE TRIGGER ALL; '
    FROM sys.tables WHERE is_ms_shipped = 0;
    EXEC sp_executesql @sql;

    SET @sql = N'';
    SELECT @sql = @sql + N'DELETE FROM ' + QUOTENAME(SCHEMA_NAME(t.schema_id)) + N'.' + QUOTENAME(t.name) + N'; '
    FROM sys.tables t
    WHERE t.is_ms_shipped = 0
      AND t.name NOT IN ('sysdiagrams', 'tblInv_Accept_ProductionOrder')
      AND NOT (t.schema_id = SCHEMA_ID(N'dbo') AND t.name IN ({DataTransferService.AdditionalHrTableNamesSql}))
      AND NOT (
          t.object_id IN (SELECT object_id FROM sys.columns WHERE name = 'ID')
          AND (
              t.name LIKE 'tblLS%'
              OR t.object_id NOT IN (SELECT object_id FROM sys.columns WHERE name IN ('TheDate', 'ParentID'))
          )
          AND (
              t.name NOT IN ('tblSessions', 'tblHistory')
              OR t.name IN ('tblInv_BuyOrderModel', 'tblInv_BuyOrderModelDetails', 'tblInv_ItemsConvertingModel', 'tblInv_ItemsConvertingModelDetails', 'tblInv_ManufactringModel', 'tblInv_ManufactringModelDetails')
          )
      );
    EXEC sp_executesql @sql;

    SET @sql = N'';
    SELECT @sql = @sql
        + CASE WHEN OBJECTPROPERTY(object_id, 'TableHasIdentity') = 1
                    AND NOT (schema_id = SCHEMA_ID(N'dbo') AND name IN ({DataTransferService.AdditionalHrTableNamesSql}))
               THEN N'DBCC CHECKIDENT(''' + QUOTENAME(SCHEMA_NAME(schema_id)) + N'.' + QUOTENAME(name) + N''', RESEED, 0); '
               ELSE N'' END
        + N'ALTER TABLE ' + QUOTENAME(SCHEMA_NAME(schema_id)) + N'.' + QUOTENAME(name) + N' WITH CHECK CHECK CONSTRAINT ALL; '
        + N'ALTER TABLE ' + QUOTENAME(SCHEMA_NAME(schema_id)) + N'.' + QUOTENAME(name) + N' ENABLE TRIGGER ALL; '
    FROM sys.tables WHERE is_ms_shipped = 0;
    EXEC sp_executesql @sql;

    COMMIT TRAN;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRAN;
    DECLARE @ErrorMessage NVARCHAR(2048) = ERROR_MESSAGE();
    RAISERROR(N'%s', 16, 1, @ErrorMessage);
END CATCH;";

        await SqlConnectionFactory.ExecuteNonQueryAsync(target, clearSql, newDb, ct);
        log("تم تفريغ جداول العمليات وإعادة ضبط الترقيم التلقائي بنجاح.", LogLevel.Success);
    }

    public async Task SetDatabaseReadOnlyAsync(ConnectionSettings settings, string dbName, bool readOnly, Action<string, LogLevel> log, CancellationToken ct = default)
    {
        string mode = readOnly ? "READ_ONLY" : "READ_WRITE";
        try
        {
            await SqlConnectionFactory.ExecuteNonQueryAsync(
                settings,
                $"ALTER DATABASE [{EscapeBracket(dbName)}] SET {mode} WITH ROLLBACK IMMEDIATE;",
                "master",
                ct);
            log($"تم تعيين قاعدة البيانات [{dbName}] إلى وضع {(readOnly ? "للقراءة فقط" : "للقراءة والكتابة")}.", LogLevel.Info);
        }
        catch (Exception ex)
        {
            log($"تحذير: تعذر تغيير وضع القراءة فقط للقاعدة [{dbName}]: {ex.Message}", LogLevel.Warning);
        }
    }

    private static async Task<HashSet<string>> GetBrokenDependentObjectsAsync(ConnectionSettings source, CancellationToken ct)
    {
        var dt = await SqlConnectionFactory.ExecuteDataTableAsync(source, @"
SELECT DISTINCT OBJECT_NAME(referencing_id) AS ObjName
FROM sys.sql_expression_dependencies
WHERE referenced_database_name IS NULL
  AND referenced_entity_name NOT IN (SELECT name FROM sys.objects)", source.DatabaseName, ct);

        var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (DataRow row in dt.Rows)
        {
            var name = row["ObjName"]?.ToString();
            if (!string.IsNullOrWhiteSpace(name))
                set.Add(name);
        }
        return set;
    }

    private static async Task ExecuteBatchesAsync(string sql, SqlConnection targetConn, CancellationToken ct)
    {
        foreach (string batch in GoBatchRegex.Split(sql))
        {
            ct.ThrowIfCancellationRequested();
            string trimmed = batch.Trim();
            if (string.IsNullOrWhiteSpace(trimmed)) continue;

            await using var cmd = new SqlCommand(trimmed, targetConn) { CommandTimeout = 0 };
            await cmd.ExecuteNonQueryAsync(ct);
        }
    }

    private static List<string> TopologicalSort(IEnumerable<string> items, Dictionary<string, List<string>> deps)
    {
        var result = new List<string>();
        var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var visiting = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        void Visit(string node)
        {
            if (visited.Contains(node)) return;
            if (!visiting.Add(node)) return;

            if (deps.TryGetValue(node, out var list))
            {
                foreach (var d in list)
                    Visit(d);
            }

            visiting.Remove(node);
            visited.Add(node);
            result.Add(node);
        }

        foreach (var item in items)
            Visit(item);

        return result;
    }

    private static string FormatColumnType(DataRow col)
    {
        string typeName = col["TypeName"].ToString()!.ToLowerInvariant();
        int maxLen = Convert.ToInt32(col["max_length"]);
        int precision = Convert.ToInt32(col["precision"]);
        int scale = Convert.ToInt32(col["scale"]);

        return typeName switch
        {
            "varchar" or "char" or "varbinary" or "binary" =>
                maxLen == -1 ? $"[{typeName}](max)" : $"[{typeName}]({maxLen})",
            "nvarchar" or "nchar" =>
                maxLen == -1 ? $"[{typeName}](max)" : $"[{typeName}]({maxLen / 2})",
            "decimal" or "numeric" =>
                $"[{typeName}]({precision}, {scale})",
            "datetime2" or "datetimeoffset" or "time" =>
                $"[{typeName}]({scale})",
            _ => $"[{typeName}]"
        };
    }

    private static string ReferentialActionSql(int action) => action switch
    {
        1 => "CASCADE",
        2 => "SET NULL",
        3 => "SET DEFAULT",
        _ => "NO ACTION"
    };

    private static string EscapeBracket(string name) => name.Replace("]", "]]");
    private static string EscapeSqlLiteral(string text) => text.Replace("'", "''");
}
