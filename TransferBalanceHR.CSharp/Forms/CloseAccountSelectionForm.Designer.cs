namespace TransferBalanceHR.Forms;

partial class CloseAccountSelectionForm
{
    private System.ComponentModel.IContainer components = null!;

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
        _bottomPanel = new System.Windows.Forms.FlowLayoutPanel();
        _lblAcc = new System.Windows.Forms.Label();
        _cmbAccounts = new System.Windows.Forms.ComboBox();
        _btnConfirm = new System.Windows.Forms.Button();
        _btnCancel = new System.Windows.Forms.Button();

        ((System.ComponentModel.ISupportInitialize)_grid).BeginInit();
        _bottomPanel.SuspendLayout();
        SuspendLayout();

        // _lblInfo
        _lblInfo.Dock = System.Windows.Forms.DockStyle.Top;
        _lblInfo.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
        _lblInfo.Height = 38;
        _lblInfo.Location = new System.Drawing.Point(0, 0);
        _lblInfo.Name = "_lblInfo";
        _lblInfo.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
        _lblInfo.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _lblInfo.Text = "يرجى مراجعة أرصدة المصروفات والإيرادات واختيار حساب الإقفال (مثل حساب الأرباح والخسائر):";
        _lblInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // _grid
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        _grid.BackgroundColor = System.Drawing.Color.White;
        _grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        _grid.Dock = System.Windows.Forms.DockStyle.Fill;
        _grid.Location = new System.Drawing.Point(0, 38);
        _grid.Name = "_grid";
        _grid.ReadOnly = true;
        _grid.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _grid.RowHeadersVisible = false;
        _grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        _grid.Size = new System.Drawing.Size(820, 402);
        _grid.TabIndex = 0;

        // _bottomPanel
        _bottomPanel.BackColor = System.Drawing.Color.FromArgb(240, 242, 246);
        _bottomPanel.Controls.Add(_lblAcc);
        _bottomPanel.Controls.Add(_cmbAccounts);
        _bottomPanel.Controls.Add(_btnConfirm);
        _bottomPanel.Controls.Add(_btnCancel);
        _bottomPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
        _bottomPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        _bottomPanel.Height = 60;
        _bottomPanel.Location = new System.Drawing.Point(0, 440);
        _bottomPanel.Name = "_bottomPanel";
        _bottomPanel.Padding = new System.Windows.Forms.Padding(12, 12, 12, 8);
        _bottomPanel.RightToLeft = System.Windows.Forms.RightToLeft.No;
        _bottomPanel.WrapContents = false;

        // _lblAcc
        _lblAcc.AutoSize = true;
        _lblAcc.Font = new System.Drawing.Font("Tahoma", 8.5F, System.Drawing.FontStyle.Bold);
        _lblAcc.Margin = new System.Windows.Forms.Padding(8, 8, 6, 0);
        _lblAcc.Name = "_lblAcc";
        _lblAcc.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _lblAcc.Text = "حساب الإقفال:";

        // _cmbAccounts
        _cmbAccounts.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
        _cmbAccounts.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
        _cmbAccounts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
        _cmbAccounts.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular);
        _cmbAccounts.Margin = new System.Windows.Forms.Padding(10, 4, 6, 0);
        _cmbAccounts.Name = "_cmbAccounts";
        _cmbAccounts.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _cmbAccounts.Size = new System.Drawing.Size(340, 24);
        _cmbAccounts.TabIndex = 1;

        // _btnConfirm
        _btnConfirm.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
        _btnConfirm.Cursor = System.Windows.Forms.Cursors.Hand;
        _btnConfirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        _btnConfirm.Font = new System.Drawing.Font("Tahoma", 8.5F, System.Drawing.FontStyle.Bold);
        _btnConfirm.ForeColor = System.Drawing.Color.White;
        _btnConfirm.Margin = new System.Windows.Forms.Padding(8, 2, 8, 0);
        _btnConfirm.Name = "_btnConfirm";
        _btnConfirm.Size = new System.Drawing.Size(130, 32);
        _btnConfirm.TabIndex = 2;
        _btnConfirm.Text = "تأكيد الإقفال";
        _btnConfirm.UseVisualStyleBackColor = false;
        _btnConfirm.Click += _btnConfirm_Click;

        // _btnCancel
        _btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
        _btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        _btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.System;
        _btnCancel.Font = new System.Drawing.Font("Tahoma", 8.5F, System.Drawing.FontStyle.Regular);
        _btnCancel.Margin = new System.Windows.Forms.Padding(6, 2, 6, 0);
        _btnCancel.Name = "_btnCancel";
        _btnCancel.Size = new System.Drawing.Size(100, 32);
        _btnCancel.TabIndex = 3;
        _btnCancel.Text = "إلغاء";

        // CloseAccountSelectionForm
        AcceptButton = _btnConfirm;
        AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        CancelButton = _btnCancel;
        ClientSize = new System.Drawing.Size(820, 500);
        Controls.Add(_grid);
        Controls.Add(_lblInfo);
        Controls.Add(_bottomPanel);
        Font = new System.Drawing.Font("Tahoma", 8.25F);
        Name = "CloseAccountSelectionForm";
        RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "تأكيد إقفال المصروفات والإيرادات";

        ((System.ComponentModel.ISupportInitialize)_grid).EndInit();
        _bottomPanel.ResumeLayout(false);
        _bottomPanel.PerformLayout();
        ResumeLayout(false);
    }

    private System.Windows.Forms.Label _lblInfo = null!;
    private System.Windows.Forms.DataGridView _grid = null!;
    private System.Windows.Forms.FlowLayoutPanel _bottomPanel = null!;
    private System.Windows.Forms.Label _lblAcc = null!;
    private System.Windows.Forms.ComboBox _cmbAccounts = null!;
    private System.Windows.Forms.Button _btnConfirm = null!;
    private System.Windows.Forms.Button _btnCancel = null!;
}
