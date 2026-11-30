namespace TransferBalanceHR.Forms;

partial class CloseAccountSelectionForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        _lblInfo = new System.Windows.Forms.Label();
        _grid = new System.Windows.Forms.DataGridView();
        _bottomPanel = new System.Windows.Forms.Panel();
        _lblAcc = new System.Windows.Forms.Label();
        _cmbAccounts = new System.Windows.Forms.ComboBox();
        _btnConfirm = new System.Windows.Forms.Button();
        _btnCancel = new System.Windows.Forms.Button();

        ((System.ComponentModel.ISupportInitialize)_grid).BeginInit();
        _bottomPanel.SuspendLayout();
        SuspendLayout();

        // _lblInfo
        _lblInfo.Text = "يرجى مراجعة أرصدة المصروفات والإيرادات واختيار حساب الإقفال (مثل الأرباح والخسائر):";
        _lblInfo.Dock = System.Windows.Forms.DockStyle.Top;
        _lblInfo.Height = 38;
        _lblInfo.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
        _lblInfo.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);

        // _grid
        _grid.Dock = System.Windows.Forms.DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.AllowUserToAddRows = false;
        _grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        _grid.BackgroundColor = System.Drawing.Color.White;

        // _bottomPanel
        _bottomPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
        _bottomPanel.Height = 64;
        _bottomPanel.Padding = new System.Windows.Forms.Padding(10);
        _bottomPanel.Controls.AddRange(new System.Windows.Forms.Control[] { _lblAcc, _cmbAccounts, _btnConfirm, _btnCancel });

        // _lblAcc
        _lblAcc.Text = "حساب الإقفال:";
        _lblAcc.AutoSize = true;
        _lblAcc.Location = new System.Drawing.Point(740, 20);

        // _cmbAccounts
        _cmbAccounts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        _cmbAccounts.Width = 340;
        _cmbAccounts.Location = new System.Drawing.Point(390, 16);

        // _btnConfirm
        _btnConfirm.Text = "تأكيد الإقفال";
        _btnConfirm.Width = 130;
        _btnConfirm.Height = 34;
        _btnConfirm.Location = new System.Drawing.Point(160, 14);
        _btnConfirm.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
        _btnConfirm.ForeColor = System.Drawing.Color.White;
        _btnConfirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;

        // _btnCancel
        _btnCancel.Text = "إلغاء";
        _btnCancel.Width = 100;
        _btnCancel.Height = 34;
        _btnCancel.Location = new System.Drawing.Point(45, 14);
        _btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;

        // Form
        Text = "تأكيد إقفال المصروفات والإيرادات";
        RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        RightToLeftLayout = true;
        ClientSize = new System.Drawing.Size(880, 540);
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Font = new System.Drawing.Font("Segoe UI", 9.5f);

        Controls.Add(_grid);
        Controls.Add(_lblInfo);
        Controls.Add(_bottomPanel);

        ((System.ComponentModel.ISupportInitialize)_grid).EndInit();
        _bottomPanel.ResumeLayout(false);
        _bottomPanel.PerformLayout();
        ResumeLayout(false);
    }

    private System.Windows.Forms.Label _lblInfo;
    private System.Windows.Forms.DataGridView _grid;
    private System.Windows.Forms.Panel _bottomPanel;
    private System.Windows.Forms.Label _lblAcc;
    private System.Windows.Forms.ComboBox _cmbAccounts;
    private System.Windows.Forms.Button _btnConfirm;
    private System.Windows.Forms.Button _btnCancel;
}
