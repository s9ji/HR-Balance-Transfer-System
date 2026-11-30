using System.Data;
using Microsoft.Data.SqlClient;
using TransferBalanceHR.Models;

namespace TransferBalanceHR.Services;

public static class SqlConnectionFactory
{
    public static string BuildConnectionString(ConnectionSettings settings, string? overrideDatabase = null)
    {
        var builder = new SqlConnectionStringBuilder
        {
            DataSource = settings.ServerName.Trim(),
            InitialCatalog = string.IsNullOrWhiteSpace(overrideDatabase)
                ? (string.IsNullOrWhiteSpace(settings.DatabaseName) ? "master" : settings.DatabaseName.Trim())
                : overrideDatabase.Trim(),
            TrustServerCertificate = true,
            Encrypt = SqlConnectionEncryptOption.Optional,
            ConnectTimeout = 15,
            MaxPoolSize = 500,
            PersistSecurityInfo = true
        };

        if (settings.AuthMode == SqlAuthMode.WindowsIntegrated)
        {
            builder.IntegratedSecurity = true;
        }
        else
        {
            builder.IntegratedSecurity = false;
            builder.UserID = settings.Username.Trim();
            builder.Password = settings.Password;
        }

        return builder.ConnectionString;
    }

    public static SqlConnection OpenConnection(ConnectionSettings settings, string? overrideDatabase = null)
    {
        var conn = new SqlConnection(BuildConnectionString(settings, overrideDatabase));
        conn.Open();
        return conn;
    }

    public static async Task<SqlConnection> OpenConnectionAsync(
        ConnectionSettings settings,
        string? overrideDatabase = null,
        CancellationToken ct = default)
    {
        var conn = new SqlConnection(BuildConnectionString(settings, overrideDatabase));
        await conn.OpenAsync(ct);
        return conn;
    }

    public static string GetFriendlySqlVersionName(int majorVersion, string productVersion)
    {
        string year = majorVersion switch
        {
            9 => "2005",
            10 => productVersion.StartsWith("10.50") ? "2008 R2" : "2008",
            11 => "2012",
            12 => "2014",
            13 => "2016",
            14 => "2017",
            15 => "2019",
            16 => "2022",
            17 => "2025+",
            _ => $"v{majorVersion}"
        };
        return $"SQL Server {year} ({productVersion})";
    }

    public static async Task<List<string>> ConnectAndListDatabasesAsync(
        ConnectionSettings settings,
        CancellationToken ct = default)
    {
        try
        {
            await using var conn = await OpenConnectionAsync(settings, "master", ct);

            await using (var verCmd = new SqlCommand(
                "SELECT CAST(SERVERPROPERTY('ProductVersion') AS NVARCHAR(128)), CAST(SERVERPROPERTY('Edition') AS NVARCHAR(128))", conn))
            await using (var reader = await verCmd.ExecuteReaderAsync(ct))
            {
                if (await reader.ReadAsync(ct))
                {
                    string prodVer = reader.IsDBNull(0) ? "10.0" : reader.GetString(0);
                    string edition = reader.IsDBNull(1) ? "" : reader.GetString(1);
                    if (int.TryParse(prodVer.Split('.')[0], out int major))
                    {
                        settings.ServerMajorVersion = major;
                        settings.ServerVersionDisplay = $"{GetFriendlySqlVersionName(major, prodVer)} - {edition}";
                    }
                }
            }

            var dbs = new List<string>();
            await using var dbCmd = new SqlCommand(
                "SELECT name FROM sys.databases WHERE database_id > 4 AND state = 0 ORDER BY name", conn);
            await using var dbReader = await dbCmd.ExecuteReaderAsync(ct);
            while (await dbReader.ReadAsync(ct))
            {
                dbs.Add(dbReader.GetString(0));
            }
            return dbs;
        }
        catch (SqlException ex)
        {
            throw new TransferException("الاتصال بالسيرفر", TranslateSqlException(ex, "الاتصال بسيرفر قواعد البيانات"), ex);
        }
    }

    public static async Task<DataTable> ExecuteDataTableAsync(
        ConnectionSettings settings,
        string sql,
        string? database = null,
        CancellationToken ct = default,
        params SqlParameter[] parameters)
    {
        await using var conn = await OpenConnectionAsync(settings, database, ct);
        await using var cmd = new SqlCommand(sql, conn) { CommandTimeout = 0 };
        if (parameters.Length > 0)
            cmd.Parameters.AddRange(parameters);

        var dt = new DataTable();
        using var adapter = new SqlDataAdapter(cmd);
        adapter.Fill(dt);
        return dt;
    }

    public static async Task<object?> ExecuteScalarAsync(
        ConnectionSettings settings,
        string sql,
        string? database = null,
        CancellationToken ct = default,
        params SqlParameter[] parameters)
    {
        await using var conn = await OpenConnectionAsync(settings, database, ct);
        await using var cmd = new SqlCommand(sql, conn) { CommandTimeout = 0 };
        if (parameters.Length > 0)
            cmd.Parameters.AddRange(parameters);

        return await cmd.ExecuteScalarAsync(ct);
    }

    public static async Task<int> ExecuteNonQueryAsync(
        ConnectionSettings settings,
        string sql,
        string? database = null,
        CancellationToken ct = default,
        params SqlParameter[] parameters)
    {
        await using var conn = await OpenConnectionAsync(settings, database, ct);
        await using var cmd = new SqlCommand(sql, conn) { CommandTimeout = 0 };
        if (parameters.Length > 0)
            cmd.Parameters.AddRange(parameters);

        return await cmd.ExecuteNonQueryAsync(ct);
    }

    public static bool IsSameServer(ConnectionSettings source, ConnectionSettings target)
    {
        return string.Equals(source.ServerName.Trim(), target.ServerName.Trim(), StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// يكتشف جميع نسخ وسيرفرات SQL Server المثبتة على الجهاز المحلي عبر السجل والخدمات
    /// </summary>
    public static List<string> GetLocalSqlServers()
    {
        var servers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        string machine = Environment.MachineName;

        // 1. فحص سجل ويندوز (Registry 64-bit & 32-bit)
        var registryViews = new[] { Microsoft.Win32.RegistryView.Registry64, Microsoft.Win32.RegistryView.Registry32 };
        foreach (var view in registryViews)
        {
            try
            {
                using var hklm = Microsoft.Win32.RegistryKey.OpenBaseKey(Microsoft.Win32.RegistryHive.LocalMachine, view);
                using var key = hklm.OpenSubKey(@"SOFTWARE\Microsoft\Microsoft SQL Server\Instance Names\SQL");
                if (key != null)
                {
                    foreach (var name in key.GetValueNames())
                    {
                        if (string.Equals(name, "MSSQLSERVER", StringComparison.OrdinalIgnoreCase))
                        {
                            servers.Add(".");
                            servers.Add("(local)");
                            servers.Add(machine);
                        }
                        else
                        {
                            servers.Add($@".\{name}");
                            servers.Add($@"{machine}\{name}");
                        }
                    }
                }
            }
            catch { }
        }

        // 2. فحص خدمات SQL Server المسجلة في النظام
        try
        {
            using var hklm = Microsoft.Win32.RegistryKey.OpenBaseKey(Microsoft.Win32.RegistryHive.LocalMachine, Microsoft.Win32.RegistryView.Registry64);
            using var servicesKey = hklm.OpenSubKey(@"SYSTEM\CurrentControlSet\Services");
            if (servicesKey != null)
            {
                foreach (var sName in servicesKey.GetSubKeyNames())
                {
                    if (string.Equals(sName, "MSSQLSERVER", StringComparison.OrdinalIgnoreCase))
                    {
                        servers.Add(".");
                        servers.Add("(local)");
                        servers.Add(machine);
                    }
                    else if (sName.StartsWith("MSSQL$", StringComparison.OrdinalIgnoreCase))
                    {
                        string inst = sName.Substring(6);
                        servers.Add($@".\{inst}");
                        servers.Add($@"{machine}\{inst}");
                    }
                }
            }
        }
        catch { }

        // خيارات افتراضية في حال عدم العثور
        if (servers.Count == 0)
        {
            servers.Add(".");
            servers.Add("(local)");
            servers.Add($@"{machine}\SQL2019");
            servers.Add($@"{machine}\SQLEXPRESS");
            servers.Add(@".\SQLEXPRESS");
        }

        return servers.OrderBy(s => s.StartsWith(".") ? 0 : s.StartsWith("(") ? 1 : 2).ThenBy(s => s).ToList();
    }

    public static string TranslateSqlException(SqlException ex, string contextAction)
    {
        string hint = ex.Number switch
        {
            18456 => "فشل تسجيل الدخول: تأكد من اسم المستخدم وكلمة المرور أو صلاحية الدخول على السيرفر.",
            4060 => "لا يمكن فتح قاعدة البيانات المطلوبة: تأكد من وجودها وصلاحيات المستخدم.",
            -1 or 2 or 53 or 40 => "تعذر الوصول إلى سيرفر SQL Server: تأكد من اسم السيرفر، أن خدمة SQL Server تعمل، وأن المنفذ (Port) مفتوح.",
            1801 => "توجد قاعدة بيانات بنفس الاسم مسبقاً على السيرفر الهدف.",
            3201 => "لا يملك السيرفر صلاحية الوصول إلى مجلد النسخ الاحتياطي أو مسار الملفات المحدد.",
            2627 or 2601 => "تعارض مفتاح مكرر (Duplicate Key) أثناء إدخال البيانات.",
            547 => "تعارض في العلاقات (Foreign Key Constraint) بين الجداول.",
            1205 => "حدث تعارض قفل بيانات (Deadlock)، يرجى إغلاق البرامج المتصلة بقاعدة البيانات وإعادة المحاولة.",
            -2 => "انتهت مهلة تنفيذ العملية (Timeout).",
            _ => $"خطأ SQL رقم ({ex.Number})."
        };

        return $"حدث خطأ أثناء ({contextAction}):\n{hint}\nالتفاصيل: {ex.Message}";
    }
}
