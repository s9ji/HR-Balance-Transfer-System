using System.Data;

namespace TransferBalanceHR.Forms;

public partial class CloseAccountSelectionForm : Form
{
    public string? SelectedAccountName { get; private set; }

    public CloseAccountSelectionForm(DataTable summaryDt, DataTable accountsDt)
    {
        InitializeComponent();

        _grid.DataSource = summaryDt;
        _cmbAccounts.DataSource = accountsDt;
        _cmbAccounts.DisplayMember = "AccountName";
        _cmbAccounts.ValueMember = "AccountName";

        _btnConfirm.Click += (_, _) =>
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
    }
}
