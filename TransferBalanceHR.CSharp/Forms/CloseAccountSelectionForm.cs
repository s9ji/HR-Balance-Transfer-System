using System.Data;

namespace TransferBalanceHR.Forms;

public sealed class CloseAccountSelectionForm : Form
{
    private readonly ComboBox _cmbAccounts;
    public string? SelectedAccountName { get; private set; }

    public CloseAccountSelectionForm(DataTable summaryDt, DataTable accountsDt)
    {
        Text = "تأكيد إقفال المصروفات والإيرادات";
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        Size = new Size(880, 540);
        StartPosition = FormStartPosition.CenterParent;
        Font = new Font("Segoe UI", 9.5f);

        var lblInfo = new Label
        {
            Text = "يرجى مراجعة أرصدة المصروفات والإيرادات واختيار حساب الإقفال (مثل الأرباح والخسائر):",
            Dock = DockStyle.Top,
            Height = 38,
            Padding = new Padding(10, 8, 10, 4),
            Font = new Font("Segoe UI", 10f, FontStyle.Bold)
        };

        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            DataSource = summaryDt,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.White
        };

        var bottomPanel = new Panel { Dock = DockStyle.Bottom, Height = 64, Padding = new Padding(10) };

        var lblAcc = new Label
        {
            Text = "حساب الإقفال:",
            AutoSize = true,
            Location = new Point(740, 20)
        };

        _cmbAccounts = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Width = 340,
            Location = new Point(390, 16),
            DataSource = accountsDt,
            DisplayMember = "AccountName",
            ValueMember = "AccountName"
        };

        var btnConfirm = new Button
        {
            Text = "تأكيد الإقفال",
            Width = 130,
            Height = 34,
            Location = new Point(160, 14),
            BackColor = Color.FromArgb(0, 120, 215),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnConfirm.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(_cmbAccounts.Text))
            {
                MessageBox.Show(this, "يرجى اختيار حساب الإقفال أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SelectedAccountName = _cmbAccounts.Text;
            DialogResult = DialogResult.OK;
            Close();
        };

        var btnCancel = new Button
        {
            Text = "إلغاء",
            Width = 100,
            Height = 34,
            Location = new Point(45, 14),
            DialogResult = DialogResult.Cancel
        };

        bottomPanel.Controls.AddRange(new Control[] { lblAcc, _cmbAccounts, btnConfirm, btnCancel });
        Controls.Add(grid);
        Controls.Add(lblInfo);
        Controls.Add(bottomPanel);
    }
}
