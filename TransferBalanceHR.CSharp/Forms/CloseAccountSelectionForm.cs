using System.Data;

namespace TransferBalanceHR.Forms;

public partial class CloseAccountSelectionForm : Form
{
    private readonly DataTable _accountsDt;
    public string? SelectedAccountName { get; private set; }

    public CloseAccountSelectionForm(DataTable summaryDt, DataTable accountsDt)
    {
        _accountsDt = accountsDt;
        InitializeComponent();

        PopulateGridWithTotals(summaryDt);

        // يجب تعيين DisplayMember و ValueMember قبل DataSource لضمان عمل القائمة والبحث التلقائي بشكل صحيح
        _cmbAccounts.DisplayMember = "AccountName";
        _cmbAccounts.ValueMember = "AccountName";
        _cmbAccounts.DataSource = _accountsDt;

        SelectDefaultProfitLossAccount();
    }

    private void SelectDefaultProfitLossAccount()
    {
        string[] preferredNames =
        {
            "حساب الأرباح والخسائر",
            "حساب الارباح والخسائر",
            "حساب الارباح والخساير العام",
            "الارباح والخسائر",
            "الأرباح والخسائر"
        };

        for (int i = 0; i < _cmbAccounts.Items.Count; i++)
        {
            if (_cmbAccounts.Items[i] is DataRowView drv)
            {
                string name = drv["AccountName"]?.ToString()?.Trim() ?? "";
                if (preferredNames.Any(p => string.Equals(name, p, StringComparison.OrdinalIgnoreCase)))
                {
                    _cmbAccounts.SelectedIndex = i;
                    return;
                }
            }
        }

        if (_cmbAccounts.Items.Count > 0)
            _cmbAccounts.SelectedIndex = 0;
    }

    private void PopulateGridWithTotals(DataTable summaryDt)
    {
        var dtCopy = summaryDt.Copy();
        if (dtCopy.Rows.Count > 0 && dtCopy.Columns.Count >= 6)
        {
            var totalRow = dtCopy.NewRow();
            if (dtCopy.Columns.Count > 0) totalRow[0] = "الإجمالي";

            decimal sumCreditLocal = 0m, sumDebitLocal = 0m;
            foreach (DataRow r in summaryDt.Rows)
            {
                if (r[4] != DBNull.Value) sumCreditLocal += Convert.ToDecimal(r[4]);
                if (r[5] != DBNull.Value) sumDebitLocal += Convert.ToDecimal(r[5]);
            }

            foreach (int idx in new[] { 1, 2, 4, 5 })
            {
                if (idx >= dtCopy.Columns.Count) continue;
                decimal colSum = 0m;
                foreach (DataRow r in summaryDt.Rows)
                {
                    if (r[idx] != DBNull.Value) colSum += Convert.ToDecimal(r[idx]);
                }
                totalRow[idx] = colSum;
            }

            if (dtCopy.Columns.Count > 6)
            {
                totalRow[6] = $"الفرق: {(sumCreditLocal - sumDebitLocal):#,##0.00}";
            }

            dtCopy.Rows.Add(totalRow);
        }

        _grid.DataSource = dtCopy;

        foreach (DataGridViewColumn col in _grid.Columns)
        {
            if (col.ValueType == typeof(decimal) || col.ValueType == typeof(double) || col.ValueType == typeof(float))
            {
                col.DefaultCellStyle.Format = "#,##0.00";
            }
        }

        if (_grid.Rows.Count > 0 && summaryDt.Rows.Count > 0)
        {
            var lastRow = _grid.Rows[_grid.Rows.Count - 1];
            lastRow.DefaultCellStyle.BackColor = SystemColors.Control;
            lastRow.DefaultCellStyle.Font = new Font("Tahoma", 8.5F, FontStyle.Bold);
            lastRow.Height = 28;
        }
    }

    private void _btnConfirm_Click(object? sender, EventArgs e)
    {
        string entered = (_cmbAccounts.SelectedValue?.ToString() ?? _cmbAccounts.Text).Trim();
        if (string.IsNullOrWhiteSpace(entered))
        {
            MessageBox.Show(this, "يرجى اختيار حساب الإقفال أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string? matchedName = null;
        foreach (DataRow row in _accountsDt.Rows)
        {
            string accName = row["AccountName"]?.ToString()?.Trim() ?? "";
            if (string.Equals(accName, entered, StringComparison.OrdinalIgnoreCase))
            {
                matchedName = accName;
                break;
            }
        }

        if (matchedName == null)
        {
            MessageBox.Show(this, "اسم الحساب المدخل غير موجود ضمن الحسابات المتاحة للإقفال.\nيرجى اختيار حساب صحيح من القائمة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        SelectedAccountName = matchedName;
        DialogResult = DialogResult.OK;
        Close();
    }
}
