using System.Data;
using Microsoft.Data.SqlClient;
using TransferBalanceHR.Models;

namespace TransferBalanceHR.Services;

public sealed class DataTransferService
{
    private static readonly string[] HrAndAssetExtraTables =
    {
        "tblspe_BoardAdministration", "tblspe_Sectors", "tblspe_DataWorkAndWages", "tblspe_WagesSalariesSetting",
        "tblspe_Allowances_Discounts", "tblspe_Vactions", "tblSPE_Company", "tblSPE_EmployeeSchedule",
        "tblCustomers", "tblFix_FixedAssets", "tblFIX_LSAssetStates", "tblFIX_LSDepreciationMethods",
        "tblFIX_LSDepreciationPeriod", "tblFIX_LSDepreciationTypes", "tblFIX_LSHowToGetAsset",
        "tblFix_LSTheMethodOfExchangeAsset", "tblFix_Temp", "tblFIX_FixedAssetsLocations",
        "tblFIX_FixedAssetsCategories", "tblSPE_AccountsTypes", "tblSPE_AttendanceCase",
        "tblSPE_AttendanceType", "tblSPE_AttendanceWageCaces", "tblSPE_GroupsList",
        "tblSPE_LSMotivateTypes", "tblSPE_LSPeriorety", "tblSPE_LSPermissions",
        "tblSPE_LS_Problems_Type", "tblSPE_LSPointsDescription", "tblSPE_LSTaxStates",
        "tblSPE_LSTimeUnits", "tblSPE_LSWorkPeriod", "tblspe_BoardAdministrationDetails",
        "tblspe_CompanyDetails", "tblSPE_Courses", "tblSPE_CoursesDetails", "tblSPE_Customers",
        "tblSPE_DataDevice", "tblSPE_Departments", "tblSPE_DepartmentsAccounts", "tblSPE_Devices",
        "tblspe_DeviceWatching", "tblSPE_Employees", "tblSPE_EmployeesAccounts", "tblSPE_Exeprience",
        "tblSPE_ExeprienceDetails", "tblSPE_Governorates", "tblSPE_Jobs", "tblspe_JobsDetails",
        "tblspe_JobsType", "tblSPE_Management", "tblspe_MembershipAdministration", "tblSPE_Nationalities",
        "tblSPE_Penalties", "tblSPE_PersonalData", "tblSPE_Qualifications", "tblSPE_QualificationsDetails",
        "tblSPE_RanksAndGrades", "tblspe_SectorsDetails", "tblSPE_SelfServicePermission",
        "tblSpe_Training_RankingTrainer", "tblSPE_TrainingAllowanceTravel", "tblSpe_TrainingCourses",
        "tblSPE_TraningCost", "tblSPE_TrainingStandard", "tblSPE_TrainingEvaluationLevels",
        "tblSpe_EvaulationsGroups", "tblsPE_PointsAndPercents", "tblSPE_MonthlyMotiveStandards",
        "tblSPE_MonthlyMotiveStandardsDetails", "tblSPE_TaxTypes", "tblSPE_SystemsSoftware",
        "tblSPE_EmploySystems", "tblSPE_Vacations", "tblSPE_Holidays", "tblSPE_JobTraining",
        "tblSPE_EmployeesWages", "tblSPE_ViolationsTypes", "tblSPE_Violations", "tblSPE_ViolationsDetails",
        "tblSPE_EvaluationLevels", "tblSPE_EvaluationTypes", "tblSPE_EvaluationElements",
        "tblSPE_EntryPeriod", "tblSPE_PeriodEvaluations", "tblSPE_EvaluationsPeriodEvaluator",
        "tblSPE_Evaluations", "tblSPE_EvaluationsDetials", "tblSPE_ApplicantEvaluationLevels",
        "tblSPE_ApplicantEvaluationElements", "tblSPE_ApplicantEvaluations",
        "tblSPE_ApplicantEvaluationsDetials", "tblSPE_DepartmentEvaluationTypes",
        "tblSPE_DepartmentEvaluationElements", "tblSPE_DepartEntryPeriod", "tblSPE_DepartPeriodEvaluations",
        "tblSPE_EmployeesAncestors", "tblSPE_EmployeesAncestorsStop", "tblSPE_EmployeesAllowances_Discounts",
        "tblSPE_DepartmentEvaluations", "tblSPE_DepartmentEvaluationsDetials", "tblSPE_Schedules",
        "tblSPE_SchedulesDetails", "tblSPE_WeekEnds", "tblSPE_EmployeesUsedOneFinger",
        "tblSPE_HealthServices", "tblSPE_FamilyMembers", "tblSPE_FamilyMembersDetails", "tblSPE_Relatives",
        "tblSPE_HealthInsurancePrivteEmployeeDetails", "tblSPE_HealthInsurancePrivteEmployee",
        "tblSPE_HospitalServicesDetails", "tblSPE_HospitalServices", "tblSPE_HealthInsurancesComapnyDetails",
        "tblSPE_HealthInsurancesComapny", "tblspe_InsuranceCompaniesDetails", "tblspe_InsuranceCompanies",
        "tblSPE_LSAbsence", "tblSPE_LSCardType", "tblSPE_LSCaseAdditional", "tblSPE_LSCaseAttindance",
        "tblSPE_LsDataType", "tblSPE_LSDayName", "tblSPE_LSDiscountType", "tblSPE_LSEmployeeStates",
        "tblSPE_LSEmployeeStatesJob", "tblSPE_LSEvaluationType", "tblSPE_LSGender",
        "tblSPE_LSMathodCalculation", "tblSPE_LSNameDays", "tblSPE_LSResponddirectly",
        "tblSPE_LSTypePeriod", "tblSPE_Hobbies", "tblSPE_HealthGuide", "tblSPE_EmployeeContacts",
        "tblSPE_EmployeeContactsDetails", "tblSPE_HealthGuideDetails", "tblSPE_HobbiesDetails",
        "tblspe_LSBloodType", "tblSPE_EmergencyMembers", "tblSPE_EmergencyMembersDetails",
        "tblSPE_LSEmployeeDocumentName", "tblspe_LsEmployeeLevel", "tblSPE_LSMeetingAbsenceEmloyeesStatus",
        "tblSpe_LSRelationShipType", "tblSPE_LSRewardTypes", "tblspe_lsStatusEmployeeAbcence",
        "tblFixNew_AddAsset", "tblFIXNew_Locations", "tblFixNew_EmployeeHeadDetailss",
        "tblFixNew_FixedAssetsCategories", "tblFixNew_ApplicationGeneralAccounts",
        "tblfixnew_StoppingJustification", "tblFixNew_DepreciationInfo", "tblFixNew_AddedColumn",
        "tblFixNew_CategoryAccounts", "tblFixNew_AssetBuyingInfo", "tblFixNew_AssetBuingDate",
        "tblfixnew_OutSourceTypes", "tblfixnew_InventoryAssetStatus", "tblFixNew_AssetActivity",
        "tblFixNew_EmployeeStatus", "tblFixNew_AssetDocumentation", "tblFixNew_DepriciationSetting",
        "tblfixnew_RemoveTypes", "tblFixNew_AccountSetting", "tblFixNew_AddAsset_AddColumn_Data"
    };

    internal const string AdditionalHrTableNamesSql =
        "'tblSPE_EmployeeVacationLowringOneSelf', 'tblSPE_AdditionalVacations', " +
        "'tblSPE_EmployeesAdditionalWorkTemp', 'tblSPE_EmployeesAncestorsDeferral', " +
        "'tblSPE_EmployeeVacationLowringOneSelfDetails', 'tblSPE_EvaulationsGroup', 'tblSPE_EvaulationsGroupsItems'";

    public async Task TransferMasterAndIndexDataAsync(
        ConnectionSettings source,
        ConnectionSettings target,
        TransferOptions options,
        Action<string, LogLevel> log,
        CancellationToken ct = default)
    {
        bool isExistingDbMode = options.Mode == TransferMode.ExistingDatabase;
        var tables = await BuildTableListAsync(source, options, isExistingDbMode, ct);

        log($"جاري نقل بيانات الأدلة والجداول الأساسية ({tables.Count} جدول)...", LogLevel.Info);

        await using var sourceConn = await SqlConnectionFactory.OpenConnectionAsync(source, source.DatabaseName, ct);
        await using var targetConn = await SqlConnectionFactory.OpenConnectionAsync(target, target.DatabaseName, ct);

        var sourceTables = await GetExistingTableSetAsync(sourceConn, ct);
        var targetTables = await GetExistingTableSetAsync(targetConn, ct);
        int transferredCount = 0;

        foreach (string tableName in tables)
        {
            ct.ThrowIfCancellationRequested();
            if (!sourceTables.Contains(tableName))
                continue;

            bool verifyCopy = tableName.StartsWith("tblSPE_", StringComparison.OrdinalIgnoreCase)
                || string.Equals(tableName, "tblCountries", StringComparison.OrdinalIgnoreCase);
            if (!targetTables.Contains(tableName))
            {
                if (verifyCopy)
                    throw new TransferException("نقل بيانات الموارد البشرية", $"الجدول [{tableName}] موجود في المصدر ومفقود في الهدف.");
                continue;
            }

            try
            {
                var (commonCols, hasCollationDifference) = await GetCopyableColumnsAsync(sourceConn, targetConn, tableName, verifyCopy, ct);
                if (commonCols.Count == 0)
                    continue;

                string whereClause = await BuildWhereClauseAsync(targetConn, tableName, isExistingDbMode, ct);
                if (whereClause == "__SKIP__")
                {
                    if (verifyCopy)
                        log($"لم تُنسخ بيانات [{tableName}] لأن الجدول يحتوي مسبقًا على سجلات في قاعدة الهدف.", LogLevel.Warning);
                    continue;
                }

                string selectCols = string.Join(", ", commonCols.Select(QuoteIdentifier));
                string qualifiedName = $"[dbo].{QuoteIdentifier(tableName)}";
                string selectSql = $"SELECT {selectCols} FROM {qualifiedName} {whereClause}";

                if (isExistingDbMode && string.Equals(tableName, "tblusers", StringComparison.OrdinalIgnoreCase))
                {
                    await TransferUsersWithNumberingAsync(sourceConn, targetConn, selectSql, commonCols, ct);
                    transferredCount++;
                    continue;
                }

                await using var readCmd = new SqlCommand(selectSql, sourceConn) { CommandTimeout = 0 };
                await using var reader = await readCmd.ExecuteReaderAsync(ct);

                await using var transaction = verifyCopy
                    ? (SqlTransaction)await targetConn.BeginTransactionAsync(ct)
                    : null;
                var copyOptions = SqlBulkCopyOptions.KeepIdentity;
                if (verifyCopy)
                    copyOptions |= SqlBulkCopyOptions.KeepNulls;
                using var bulk = new SqlBulkCopy(targetConn, copyOptions, transaction)
                {
                    DestinationTableName = qualifiedName,
                    BulkCopyTimeout = 0,
                    BatchSize = 5000,
                    EnableStreaming = true
                };

                foreach (string col in commonCols)
                    bulk.ColumnMappings.Add(col, col);

                if (hasCollationDifference)
                    await WriteBatchesAsync(bulk, reader, ct);
                else
                    await bulk.WriteToServerAsync(reader, ct);
                if (transaction is not null)
                    await transaction.CommitAsync(ct);
                transferredCount++;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                if (verifyCopy)
                    throw new TransferException("نقل بيانات الموارد البشرية", $"تعذر نقل [{tableName}]: {ex.Message}", ex);
                log($"تحذير: تعذر نقل بيانات الجدول [{tableName}]: {ex.Message}", LogLevel.Warning);
            }
        }

        log($"تم نقل بيانات {transferredCount} جدول من الأدلة والبيانات الأساسية بنجاح.", LogLevel.Success);
    }

    private static async Task<List<string>> BuildTableListAsync(
        ConnectionSettings source,
        TransferOptions options,
        bool isExistingDbMode,
        CancellationToken ct)
    {
        var tables = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        void AddUnique(string name)
        {
            string clean = name.Trim();
            if (!string.IsNullOrEmpty(clean) && seen.Add(clean))
                tables.Add(clean);
        }

        if (!isExistingDbMode)
        {
            foreach (var t in options.ExtraIndexTablesCsv.Split(',', StringSplitOptions.RemoveEmptyEntries))
                AddUnique(t);
        }

        string dynamicSql = isExistingDbMode
            ? @"
SELECT DISTINCT t.name AS TableName FROM sys.tables t
WHERE t.name NOT IN ('sysdiagrams','tblInv_Accept_ProductionOrder')
  AND t.object_id IN (SELECT object_id FROM sys.columns WHERE name = 'ID')
  AND (t.name LIKE 'tblLS%' OR t.object_id NOT IN (SELECT object_id FROM sys.columns WHERE name IN ('TheDate', 'ParentID')))
  AND (t.name NOT IN ('tblSessions','tblHistory','tblPos_SalesReturnInvoiceReview','tblEdaraAgreeData','tblTaxSheduling','tblWorkReportsSechdule','tblWorkReportsList','tblWorkReports')
       OR t.name IN ('tblPOS_SalesPointUsers','tblPos_CardItemTemplateDetails','tblSysUpdateList','tblInv_BuyOrderModel','tblInv_BuyOrderModelDetails','tblInv_ItemsConvertingModel','tblInv_ItemsConvertingModelDetails','tblInv_ManufactringModel','tblInv_ManufactringModelDetails'))
  AND (t.name LIKE 'tblSPE_%' OR t.name LIKE 'tblspe_%' OR t.name LIKE 'tblfix_%' OR t.name LIKE 'tblFIX_%' OR t.name LIKE 'tblFixNew_%')
ORDER BY t.name"
            : @"
SELECT DISTINCT t.name AS TableName FROM sys.tables t
WHERE t.name NOT IN ('sysdiagrams','tblInv_Accept_ProductionOrder')
  AND t.object_id IN (SELECT object_id FROM sys.columns WHERE name = 'ID')
  AND (t.name LIKE 'tblLS%' OR t.object_id NOT IN (SELECT object_id FROM sys.columns WHERE name IN ('TheDate', 'ParentID')))
  AND (t.name NOT IN ('tblSessions','tblHistory','tblPos_SalesReturnInvoiceReview','tblEdaraAgreeData','tblTaxSheduling','tblWorkReportsSechdule','tblWorkReportsList','tblWorkReports')
       OR t.name IN ('tblPOS_SalesPointUsers','tblPos_CardItemTemplateDetails','tblSysUpdateList','tblInv_BuyOrderModel','tblInv_BuyOrderModelDetails','tblInv_ItemsConvertingModel','tblInv_ItemsConvertingModelDetails','tblInv_ManufactringModel','tblInv_ManufactringModelDetails'))
  AND t.name NOT LIKE 'tblHos_%'
ORDER BY t.name";

        var dtDyn = await SqlConnectionFactory.ExecuteDataTableAsync(source, dynamicSql, source.DatabaseName, ct);
        foreach (DataRow row in dtDyn.Rows)
            AddUnique(row["TableName"].ToString()!);

        if (isExistingDbMode)
        {
            if (options.TransferAccountsInExistingMode)
                AddUnique("tblAccounts");

            AddUnique("tblUsersGroups");
            AddUnique("tblusers");
            AddUnique("tblPermissions");
        }

        AddUnique("tblSysUpdateListHR");
        AddUnique("tblSPE_EmployeesAllowances_Discounts");

        string hrFilter = string.Join(",", HrAndAssetExtraTables.Select(t => $"'{t.Replace("'", "''")}'"));
        var dtHr = await SqlConnectionFactory.ExecuteDataTableAsync(
            source,
            $"SELECT DISTINCT t.name AS TableName FROM sys.tables t WHERE t.name IN ({hrFilter}, 'tblCountries', {AdditionalHrTableNamesSql}) ORDER BY t.name",
            source.DatabaseName,
            ct);

        foreach (DataRow row in dtHr.Rows)
            AddUnique(row["TableName"].ToString()!);

        return tables;
    }

    private static async Task<HashSet<string>> GetExistingTableSetAsync(SqlConnection conn, CancellationToken ct)
    {
        var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        await using var cmd = new SqlCommand("SELECT name FROM sys.tables WHERE is_ms_shipped = 0 AND schema_id = SCHEMA_ID(N'dbo')", conn);
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
            set.Add(reader.GetString(0));
        return set;
    }

    private static async Task<(List<string> Columns, bool HasCollationDifference)> GetCopyableColumnsAsync(
        SqlConnection sourceConn,
        SqlConnection targetConn,
        string tableName,
        bool verifyCopy,
        CancellationToken ct)
    {
        // استثناء الأعمدة المحسوبة (is_computed = 1) وأعمدة timestamp/rowversion (system_type_id = 189)
        const string colSql = @"
SELECT c.name, c.collation_name
FROM sys.columns c
INNER JOIN sys.tables t ON t.object_id = c.object_id
WHERE t.name = @tableName AND t.schema_id = SCHEMA_ID(N'dbo') AND c.is_computed = 0 AND c.system_type_id <> 189
ORDER BY c.column_id";

        var srcCols = new List<(string Name, string? Collation)>();
        await using (var cmd = new SqlCommand(colSql, sourceConn))
        {
            cmd.Parameters.AddWithValue("@tableName", tableName);
            await using var r = await cmd.ExecuteReaderAsync(ct);
            while (await r.ReadAsync(ct))
                srcCols.Add((r.GetString(0), r.IsDBNull(1) ? null : r.GetString(1)));
        }

        var tgtCols = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        await using (var cmd = new SqlCommand(colSql, targetConn))
        {
            cmd.Parameters.AddWithValue("@tableName", tableName);
            await using var r = await cmd.ExecuteReaderAsync(ct);
            while (await r.ReadAsync(ct))
                tgtCols.Add(r.GetString(0), r.IsDBNull(1) ? null : r.GetString(1));
        }

        if (verifyCopy)
        {
            var missingColumns = srcCols.Select(c => c.Name).Where(c => !tgtCols.ContainsKey(c)).ToList();
            if (missingColumns.Count > 0)
                throw new InvalidOperationException($"الأعمدة التالية مفقودة في الهدف: {string.Join(", ", missingColumns)}.");
        }

        var commonCols = srcCols.Where(c => tgtCols.ContainsKey(c.Name)).ToList();
        return (commonCols.Select(c => c.Name).ToList(),
            commonCols.Any(c => !string.Equals(c.Collation, tgtCols[c.Name], StringComparison.OrdinalIgnoreCase)));
    }

    private static string QuoteIdentifier(string name) => $"[{name.Replace("]", "]]")}]";

    private static async Task WriteBatchesAsync(SqlBulkCopy bulk, SqlDataReader reader, CancellationToken ct)
    {
        // SqlBulkCopy rejects a live SqlDataReader when the source and target locales differ.
        using var batch = new DataTable();
        for (int i = 0; i < reader.FieldCount; i++)
            batch.Columns.Add(reader.GetName(i), reader.GetProviderSpecificFieldType(i));

        var values = new object[reader.FieldCount];
        while (await reader.ReadAsync(ct))
        {
            reader.GetProviderSpecificValues(values);
            batch.Rows.Add(values);
            if (batch.Rows.Count >= bulk.BatchSize)
            {
                await bulk.WriteToServerAsync(batch, ct);
                batch.Clear();
            }
        }

        if (batch.Rows.Count > 0)
            await bulk.WriteToServerAsync(batch, ct);
    }

    private static async Task<string> BuildWhereClauseAsync(
        SqlConnection targetConn,
        string tableName,
        bool isExistingDbMode,
        CancellationToken ct)
    {
        if (isExistingDbMode &&
            (string.Equals(tableName, "tblusers", StringComparison.OrdinalIgnoreCase) ||
             string.Equals(tableName, "tblspe_ExitPermit", StringComparison.OrdinalIgnoreCase) ||
             string.Equals(tableName, "tblAccounts", StringComparison.OrdinalIgnoreCase)))
        {
            var ids = new List<string>();
            await using var cmd = new SqlCommand($"SELECT ID FROM [dbo].[{tableName}]", targetConn);
            await using var r = await cmd.ExecuteReaderAsync(ct);
            while (await r.ReadAsync(ct))
                ids.Add(r[0].ToString()!);

            return ids.Count > 0 ? $"WHERE ID NOT IN ({string.Join(",", ids)})" : string.Empty;
        }

        if (isExistingDbMode)
        {
            await using var cntCmd = new SqlCommand($"SELECT TOP 1 1 FROM [dbo].{QuoteIdentifier(tableName)}", targetConn);
            var hasRows = await cntCmd.ExecuteScalarAsync(ct);
            if (hasRows != null && hasRows != DBNull.Value)
                return "__SKIP__";
        }

        if (string.Equals(tableName, "tblSysUpdateListHR", StringComparison.OrdinalIgnoreCase))
        {
            var versions = new List<string>();
            await using var cmd = new SqlCommand("SELECT VersionNumber FROM [dbo].[tblSysUpdateListHR]", targetConn);
            await using var r = await cmd.ExecuteReaderAsync(ct);
            while (await r.ReadAsync(ct))
                versions.Add(r[0].ToString()!);

            return versions.Count > 0 ? $"WHERE VersionNumber NOT IN ({string.Join(",", versions)})" : string.Empty;
        }

        if (string.Equals(tableName, "tblSPE_EmployeesAncestors", StringComparison.OrdinalIgnoreCase))
            return "WHERE ISNULL(Stoped, 0) = 0";

        if (string.Equals(tableName, "tblSPE_EmployeesAllowances_Discounts", StringComparison.OrdinalIgnoreCase))
            return "WHERE ISNULL(StopAllowances_Discounts, 0) = 0";

        return string.Empty;
    }

    private static async Task TransferUsersWithNumberingAsync(
        SqlConnection sourceConn,
        SqlConnection targetConn,
        string selectSql,
        List<string> cols,
        CancellationToken ct)
    {
        var dt = new DataTable();
        using (var adapter = new SqlDataAdapter(selectSql, sourceConn))
            adapter.Fill(dt);

        if (dt.Rows.Count == 0) return;

        long maxNum = 0;
        await using (var maxCmd = new SqlCommand("SELECT ISNULL(MAX(TheNumber), 0) FROM [dbo].[tblusers]", targetConn))
        {
            var res = await maxCmd.ExecuteScalarAsync(ct);
            if (res != null && res != DBNull.Value)
                maxNum = Convert.ToInt64(res);
        }

        if (dt.Columns.Contains("TheNumber"))
        {
            for (int i = 0; i < dt.Rows.Count; i++)
                dt.Rows[i]["TheNumber"] = maxNum + i + 1;
        }

        using var bulk = new SqlBulkCopy(targetConn, SqlBulkCopyOptions.KeepIdentity, null)
        {
            DestinationTableName = "[dbo].[tblusers]",
            BulkCopyTimeout = 0
        };
        foreach (string col in cols)
            bulk.ColumnMappings.Add(col, col);

        await bulk.WriteToServerAsync(dt, ct);
    }
}
