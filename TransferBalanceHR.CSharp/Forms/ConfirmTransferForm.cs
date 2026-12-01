using System.Data;
using TransferBalanceHR.Models;
using TransferBalanceHR.Services;

namespace TransferBalanceHR.Forms;

/// <summary>
/// شاشة مطابقة نقل الأرصدة والبيانات بين القاعدة المصدر والقاعدة الهدف (مطابقة لشاشة frmConfirmTransfer الأصلية مع تفاصيل إضافية للموارد البشرية).
/// </summary>
public partial class ConfirmTransferForm : Form
{
    private readonly ConnectionSettings _source;
    private readonly ConnectionSettings _target;

    private static readonly (string TableName, string ArabicTitle)[] KeyHrTables =
    {
        ("tblSPE_Employees", "الموظفون"),
        ("tblSPE_EmployeesVacationBalances", "أرصدة إجازات الموظفين"),
        ("tblSPE_EmployeesVacations", "حركات الإجازات"),
        ("tblSPE_AdditionalVacations", "الإجازات الإضافية"),
        ("tblSPE_EmployeesWages", "رواتب وأجور الموظفين"),
        ("tblSPE_Management", "الإدارات"),
        ("tblSPE_Departments", "الأقسام"),
        ("tblSPE_Jobs", "الوظائف"),
        ("tblSPE_EmployeesAllowances_Discounts", "البدلات والخصومات"),
        ("tblSPE_EmployeesAncestors", "السلف والقروض"),
        ("tblSPE_Violations", "المخالفات والجزاءات"),
        ("tblSPE_EmployeesAccounts", "حسابات الموظفين"),
        ("tblSPE_DepartmentsAccounts", "حسابات الأقسام"),
        ("tblSPE_Years", "السنوات المالية"),
        ("tblFix_FixedAssets", "الأصول الثابتة (القديمة)"),
        ("tblFixNew_AddAsset", "الأصول الثابتة (الجديدة)"),
        ("tblusers", "المستخدمون")
    };

    public ConfirmTransferForm(ConnectionSettings source, ConnectionSettings target)
    {
        _source = source;
        _target = target;
        InitializeComponent();
    }

    private async void ConfirmTransferForm_Load(object? sender, EventArgs e)
    {
        Text = $" | مطابقة نقل الأرصدة | القاعدة المصدر: {_source.DatabaseName} | القاعدة الهدف: {_target.DatabaseName} | ";
        ClampToScreen();
        await LoadDatabaseStructureAsync();
    }

    private void ClampToScreen()
    {
        var wa = Screen.FromControl(this).WorkingArea;
        if (Width > wa.Width - 20) Width = wa.Width - 20;
        if (Height > wa.Height - 20) Height = wa.Height - 20;
    }

    private async void _btnDBStructure_Click(object? sender, EventArgs e)
    {
        await LoadDatabaseStructureAsync();
    }

    private async void _btnShowHrStats_Click(object? sender, EventArgs e)
    {
        await LoadHrCountsAsync();
    }

    private async void _btnShowAccounts_Click(object? sender, EventArgs e)
    {
        await LoadAccountsComparisonAsync();
    }

    private async void _btnAllTablesCounts_Click(object? sender, EventArgs e)
    {
        await LoadAllTablesCountsAsync();
    }

    private async Task LoadDatabaseStructureAsync()
    {
        try
        {
            SetLoadingState("جاري فحص ومطابقة بنية قاعدة البيانات...");
            var srcCounts = await FetchStructureMetricsAsync(_source);
            var tgtCounts = await FetchStructureMetricsAsync(_target);

            var dt = new DataTable();
            dt.Columns.Add("العنوان", typeof(string));
            dt.Columns.Add("قاعدة بيانات المصدر", typeof(long));
            dt.Columns.Add("قاعدة بيانات الهدف", typeof(long));
            dt.Columns.Add("الحالة", typeof(string));

            int matched = 0;
            foreach (var item in srcCounts)
            {
                tgtCounts.TryGetValue(item.Key, out long tgtVal);
                string status = tgtVal < item.Value ? "غير مطابق" : "مطابق";
                if (status == "مطابق") matched++;
                dt.Rows.Add(item.Key, item.Value, tgtVal, status);
            }

            FillGridWithTotals(dt, totalLabelCol: 0, numericCols: new[] { 1, 2 }, statusCol: 3);
            _grpMain.Text = "مطابقة بنية قاعدة البيانات";

            long totalHrTransferred = await GetTotalHrTransferredSummaryAsync();
            _lblSummary.Text = $"بنية القاعدة: ({matched} من {srcCounts.Count} عناصر متطابقة)   |   إجمالي سجلات الموارد البشرية المنقولة في الهدف: {totalHrTransferred:N0}";
        }
        catch (Exception ex)
        {
            _lblSummary.Text = "تعذر تحميل مطابقة البنية: " + ex.Message;
            MessageBox.Show(this, ex.Message, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }
    }

    private async Task LoadHrCountsAsync()
    {
        try
        {
            SetLoadingState("جاري حصر أعداد بيانات الموارد البشرية المنقولة...");
            var srcMap = await FetchTableRowCountsAsync(_source);
            var tgtMap = await FetchTableRowCountsAsync(_target);

            var dt = new DataTable();
            dt.Columns.Add("البيان", typeof(string));
            dt.Columns.Add("اسم الجدول", typeof(string));
            dt.Columns.Add("العدد في المصدر", typeof(long));
            dt.Columns.Add("العدد في الهدف", typeof(long));
            dt.Columns.Add("الفرق", typeof(long));
            dt.Columns.Add("الحالة", typeof(string));

            int matched = 0;
            long sumSrc = 0, sumTgt = 0;

            foreach (var (tbl, title) in KeyHrTables)
            {
                bool inSrc = srcMap.TryGetValue(tbl, out long sCount);
                bool inTgt = tgtMap.TryGetValue(tbl, out long tCount);
                if (!inSrc && !inTgt) continue;

                long diff = tCount - sCount;
                string status = !inTgt ? "غير موجود بالهدف"
                              : tCount == sCount ? "مطابق"
                              : tCount > 0 ? "منقول (جزئي/محدث)"
                              : sCount == 0 ? "مطابق (فارغ)"
                              : "غير مطابق";

                if (status.StartsWith("مطابق") || status.StartsWith("منقول")) matched++;
                sumSrc += sCount;
                sumTgt += tCount;
                dt.Rows.Add(title, tbl, sCount, tCount, diff, status);
            }

            FillGridWithTotals(dt, totalLabelCol: 0, numericCols: new[] { 2, 3, 4 }, statusCol: 5);
            _grpMain.Text = "إحصائيات أعداد بيانات الموارد البشرية المنقولة";
            _lblSummary.Text = $"إجمالي السجلات في المصدر: {sumSrc:N0}   |   إجمالي المنقول إلى الهدف: {sumTgt:N0}   |   العناصر المستعرضة: {dt.Rows.Count - 1}";
        }
        catch (Exception ex)
        {
            _lblSummary.Text = "تعذر تحميل إحصائيات الموارد البشرية: " + ex.Message;
            MessageBox.Show(this, ex.Message, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private async Task LoadAccountsComparisonAsync()
    {
        try
        {
            SetLoadingState("جاري مطابقة أرصدة الحسابات بين المصدر والهدف...");
            var srcDt = await FetchAccountBalancesAsync(_source);
            var tgtDt = await FetchAccountBalancesAsync(_target);

            var combined = new Dictionary<(string Acc, string Cur), (decimal Src, decimal Tgt)>();
            foreach (DataRow r in srcDt.Rows)
            {
                string acc = r["AccountName"]?.ToString() ?? "";
                string cur = r["CurrencyName"]?.ToString() ?? "";
                decimal amt = r["Amount"] == DBNull.Value ? 0m : Convert.ToDecimal(r["Amount"]);
                combined[(acc, cur)] = (amt, 0m);
            }
            foreach (DataRow r in tgtDt.Rows)
            {
                string acc = r["AccountName"]?.ToString() ?? "";
                string cur = r["CurrencyName"]?.ToString() ?? "";
                decimal amt = r["Amount"] == DBNull.Value ? 0m : Convert.ToDecimal(r["Amount"]);
                if (combined.TryGetValue((acc, cur), out var existing))
                    combined[(acc, cur)] = (existing.Src, amt);
                else
                    combined[(acc, cur)] = (0m, amt);
            }

            var dt = new DataTable();
            dt.Columns.Add("اسم الحساب", typeof(string));
            dt.Columns.Add("العملة", typeof(string));
            dt.Columns.Add("الرصيد المصدر", typeof(decimal));
            dt.Columns.Add("الرصيد الهدف", typeof(decimal));
            dt.Columns.Add("الحالة", typeof(string));

            int matched = 0;
            foreach (var kv in combined.OrderBy(k => k.Value.Src == k.Value.Tgt ? 1 : 0).ThenBy(k => k.Key.Acc))
            {
                string status = kv.Value.Src == kv.Value.Tgt ? "مطابق" : "غير مطابق";
                if (status == "مطابق") matched++;
                dt.Rows.Add(kv.Key.Acc, kv.Key.Cur, kv.Value.Src, kv.Value.Tgt, status);
            }

            FillGridWithTotals(dt, totalLabelCol: 1, numericCols: new[] { 2, 3 }, statusCol: 4);
            _grpMain.Text = "مطابقة الحسابات";
            _lblSummary.Text = $"عدد الحسابات: {combined.Count:N0}   |   الحسابات المتطابقة: {matched:N0}   |   غير المتطابقة: {(combined.Count - matched):N0}";
        }
        catch (Exception ex)
        {
            _lblSummary.Text = "تعذر تحميل مطابقة الحسابات: " + ex.Message;
            MessageBox.Show(this, ex.Message, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private async Task LoadAllTablesCountsAsync()
    {
        try
        {
            SetLoadingState("جاري حصر عدد البيانات في جميع الجداول...");
            var srcMap = await FetchTableRowCountsAsync(_source);
            var tgtMap = await FetchTableRowCountsAsync(_target);

            var allNames = srcMap.Keys.Union(tgtMap.Keys, StringComparer.OrdinalIgnoreCase)
                .OrderBy(n => n, StringComparer.OrdinalIgnoreCase)
                .ToList();

            var dt = new DataTable();
            dt.Columns.Add("اسم الجدول", typeof(string));
            dt.Columns.Add("عدد السجلات (المصدر)", typeof(long));
            dt.Columns.Add("عدد السجلات (الهدف)", typeof(long));
            dt.Columns.Add("الفرق", typeof(long));
            dt.Columns.Add("الحالة", typeof(string));

            long totalSrc = 0, totalTgt = 0;
            int nonZeroTransferred = 0;

            foreach (var tbl in allNames)
            {
                srcMap.TryGetValue(tbl, out long sCount);
                tgtMap.TryGetValue(tbl, out long tCount);
                if (sCount == 0 && tCount == 0) continue;

                long diff = tCount - sCount;
                string status = tCount == sCount ? "مطابق" : (tCount > 0 ? "منقول جزئياً" : "غير منقول");
                if (tCount > 0) nonZeroTransferred++;
                totalSrc += sCount;
                totalTgt += tCount;

                dt.Rows.Add(tbl, sCount, tCount, diff, status);
            }

            FillGridWithTotals(dt, totalLabelCol: 0, numericCols: new[] { 1, 2, 3 }, statusCol: 4);
            _grpMain.Text = "عدد البيانات بجميع الجداول (غير الفارغة)";
            _lblSummary.Text = $"جداول تحتوي على بيانات منقولة: {nonZeroTransferred:N0}   |   إجمالي سجلات المصدر: {totalSrc:N0}   |   إجمالي سجلات الهدف: {totalTgt:N0}";
        }
        catch (Exception ex)
        {
            _lblSummary.Text = "تعذر تحميل حصر الجداول: " + ex.Message;
            MessageBox.Show(this, ex.Message, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private static async Task<Dictionary<string, long>> FetchStructureMetricsAsync(ConnectionSettings settings)
    {
        const string sql = @"
SELECT N'جميع العناصر' AS Title, CAST(COUNT(*) AS BIGINT) AS Cnt FROM sys.all_objects
UNION ALL SELECT N'الجداول', CAST(COUNT(*) AS BIGINT) FROM sys.tables WHERE is_ms_shipped = 0
UNION ALL SELECT N'العروض', CAST(COUNT(*) AS BIGINT) FROM sys.views
UNION ALL SELECT N'الفهارس', CAST(COUNT(*) AS BIGINT) FROM sys.indexes
UNION ALL SELECT N'القوادح', CAST(COUNT(*) AS BIGINT) FROM sys.triggers
UNION ALL SELECT N'القوادح المعطلة', CAST(COUNT(*) AS BIGINT) FROM sys.triggers WHERE is_disabled = 1
UNION ALL SELECT N'القوادح المفعلة', CAST(COUNT(*) AS BIGINT) FROM sys.triggers WHERE is_disabled = 0
UNION ALL SELECT N'المفاتيح الاجنبية', CAST(COUNT(*) AS BIGINT) FROM sys.foreign_keys
UNION ALL SELECT N'حقول المفاتيح الاجنبية', CAST(COUNT(*) AS BIGINT) FROM sys.foreign_key_columns";

        var dt = await SqlConnectionFactory.ExecuteDataTableAsync(settings, sql, settings.DatabaseName);
        var dict = new Dictionary<string, long>();
        foreach (DataRow row in dt.Rows)
        {
            dict[row["Title"]?.ToString() ?? ""] = Convert.ToInt64(row["Cnt"]);
        }
        return dict;
    }

    private static async Task<Dictionary<string, long>> FetchTableRowCountsAsync(ConnectionSettings settings)
    {
        const string sql = @"
SELECT t.name AS TableName, CAST(SUM(p.rows) AS BIGINT) AS RowCnt
FROM sys.tables t
INNER JOIN sys.partitions p ON t.object_id = p.object_id AND p.index_id IN (0, 1)
WHERE t.is_ms_shipped = 0
GROUP BY t.name";

        var dt = await SqlConnectionFactory.ExecuteDataTableAsync(settings, sql, settings.DatabaseName);
        var dict = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
        foreach (DataRow row in dt.Rows)
        {
            dict[row["TableName"]?.ToString() ?? ""] = Convert.ToInt64(row["RowCnt"]);
        }
        return dict;
    }

    private static async Task<DataTable> FetchAccountBalancesAsync(ConnectionSettings settings)
    {
        const string sql = @"
IF OBJECT_ID('dbo.vewmain', 'V') IS NOT NULL
BEGIN
    SELECT AccountName, CurrencyName, SUM(Amount) AS Amount
    FROM dbo.vewmain
    GROUP BY AccountName, CurrencyName
    HAVING SUM(Amount) <> 0
END
ELSE
BEGIN
    SELECT CAST(N'' AS NVARCHAR(200)) AS AccountName, CAST(N'' AS NVARCHAR(100)) AS CurrencyName, CAST(0 AS DECIMAL(18,2)) AS Amount WHERE 1 = 0
END";
        return await SqlConnectionFactory.ExecuteDataTableAsync(settings, sql, settings.DatabaseName);
    }

    private async Task<long> GetTotalHrTransferredSummaryAsync()
    {
        try
        {
            var tgtMap = await FetchTableRowCountsAsync(_target);
            long total = 0;
            foreach (var (tbl, _) in KeyHrTables)
            {
                if (tgtMap.TryGetValue(tbl, out long cnt))
                    total += cnt;
            }
            return total;
        }
        catch
        {
            return 0;
        }
    }

    private void SetLoadingState(string msg)
    {
        _lblSummary.Text = msg;
        _dgvMain.Rows.Clear();
        _dgvMain.Columns.Clear();
    }

    private void FillGridWithTotals(DataTable sourceDt, int totalLabelCol, int[] numericCols, int statusCol)
    {
        _dgvMain.SuspendLayout();
        _dgvMain.Rows.Clear();
        _dgvMain.Columns.Clear();

        _dgvMain.ColumnCount = sourceDt.Columns.Count;
        for (int c = 0; c < sourceDt.Columns.Count; c++)
        {
            var col = _dgvMain.Columns[c];
            col.Name = sourceDt.Columns[c].ColumnName;
            col.HeaderText = sourceDt.Columns[c].ColumnName;
            col.ValueType = sourceDt.Columns[c].DataType;

            if (sourceDt.Columns[c].DataType == typeof(decimal))
                col.DefaultCellStyle.Format = "#,##0.00";
            else if (sourceDt.Columns[c].DataType == typeof(long) || sourceDt.Columns[c].DataType == typeof(int))
                col.DefaultCellStyle.Format = "#,##0";
        }

        foreach (DataRow dr in sourceDt.Rows)
        {
            int idx = _dgvMain.Rows.Add(dr.ItemArray);
            string status = dr[statusCol]?.ToString() ?? "";
            if (status.StartsWith("مطابق"))
            {
                _dgvMain.Rows[idx].Cells[statusCol].Style.BackColor = Color.FromArgb(220, 245, 225);
                _dgvMain.Rows[idx].Cells[statusCol].Style.ForeColor = Color.FromArgb(15, 110, 45);
            }
            else if (!string.IsNullOrEmpty(status))
            {
                _dgvMain.Rows[idx].Cells[statusCol].Style.BackColor = status.Contains("جزئي")
                    ? Color.FromArgb(255, 248, 220)
                    : Color.FromArgb(253, 228, 228);
                _dgvMain.Rows[idx].Cells[statusCol].Style.ForeColor = status.Contains("جزئي")
                    ? Color.FromArgb(145, 95, 0)
                    : Color.FromArgb(180, 25, 25);
            }
        }

        // إضافة صف الإجمالي في نهاية الجدول (كما في ModulelGrid.ColsTotalDGV)
        var totalRow = new object[_dgvMain.ColumnCount];
        totalRow[totalLabelCol] = "الإجمالي";
        foreach (int colIdx in numericCols)
        {
            decimal sum = 0m;
            for (int r = 0; r < sourceDt.Rows.Count; r++)
            {
                object val = sourceDt.Rows[r][colIdx];
                if (val != null && val != DBNull.Value)
                    sum += Convert.ToDecimal(val);
            }
            totalRow[colIdx] = sourceDt.Columns[colIdx].DataType == typeof(long) ? (long)sum : sum;
        }

        int totalIdx = _dgvMain.Rows.Add(totalRow);
        _dgvMain.Rows[totalIdx].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        _dgvMain.Rows[totalIdx].DefaultCellStyle.BackColor = SystemColors.Control;
        _dgvMain.Rows[totalIdx].Height = 28;
        _dgvMain.Rows[totalIdx].DefaultCellStyle.Font = new Font("Tahoma", 8.5F, FontStyle.Bold);

        _dgvMain.ResumeLayout();
    }
}
