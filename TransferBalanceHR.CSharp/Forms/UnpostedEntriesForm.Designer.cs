namespace TransferBalanceHR.Forms;

partial class UnpostedEntriesForm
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
        _lbl = new Label();
        _grid = new DataGridView();
        _pnlBottom = new Panel();
        _btnCancel = new Button();
        _btnClose = new Button();
        ((System.ComponentModel.ISupportInitialize)_grid).BeginInit();
        _pnlBottom.SuspendLayout();
        SuspendLayout();
        // 
        // _lbl
        // 
        _lbl.Dock = DockStyle.Top;
        _lbl.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        _lbl.ForeColor = Color.DarkRed;
        _lbl.Location = new Point(0, 0);
        _lbl.Name = "_lbl";
        _lbl.Padding = new Padding(12);
        _lbl.Size = new Size(1393, 55);
        _lbl.TabIndex = 1;
        // 
        // _grid
        // 
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.BackgroundColor = Color.White;
        _grid.ColumnHeadersHeight = 58;
        _grid.Dock = DockStyle.Fill;
        _grid.Location = new Point(0, 55);
        _grid.Name = "_grid";
        _grid.ReadOnly = true;
        _grid.RowHeadersVisible = false;
        _grid.RowHeadersWidth = 102;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.Size = new Size(1393, 729);
        _grid.TabIndex = 0;
        // 
        // _pnlBottom
        // 
        _pnlBottom.BackColor = Color.FromArgb(240, 242, 245);
        _pnlBottom.Controls.Add(_btnCancel);
        _pnlBottom.Controls.Add(_btnClose);
        _pnlBottom.Dock = DockStyle.Bottom;
        _pnlBottom.Location = new Point(0, 784);
        _pnlBottom.Name = "_pnlBottom";
        _pnlBottom.Size = new Size(1393, 46);
        _pnlBottom.TabIndex = 2;
        // 
        // _btnCancel
        // 
        _btnCancel.BackColor = Color.FromArgb(220, 53, 69);
        _btnCancel.Cursor = Cursors.Hand;
        _btnCancel.DialogResult = DialogResult.Cancel;
        _btnCancel.FlatStyle = FlatStyle.Flat;
        _btnCancel.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
        _btnCancel.ForeColor = Color.White;
        _btnCancel.Location = new Point(15, 8);
        _btnCancel.Name = "_btnCancel";
        _btnCancel.Size = new Size(130, 30);
        _btnCancel.TabIndex = 0;
        _btnCancel.Text = "إلغاء العملية";
        _btnCancel.UseVisualStyleBackColor = false;
        // 
        // _btnClose
        // 
        _btnClose.Cursor = Cursors.Hand;
        _btnClose.DialogResult = DialogResult.OK;
        _btnClose.FlatStyle = FlatStyle.System;
        _btnClose.Font = new Font("Tahoma", 8.25F);
        _btnClose.Location = new Point(155, 8);
        _btnClose.Name = "_btnClose";
        _btnClose.Size = new Size(110, 30);
        _btnClose.TabIndex = 1;
        _btnClose.Text = "إغلاق النافذة";
        // 
        // UnpostedEntriesForm
        // 
        AcceptButton = _btnCancel;
        CancelButton = _btnCancel;
        ClientSize = new Size(1393, 830);
        Controls.Add(_grid);
        Controls.Add(_lbl);
        Controls.Add(_pnlBottom);
        Font = new Font("Tahoma", 8.25F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "UnpostedEntriesForm";
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        StartPosition = FormStartPosition.CenterParent;
        ((System.ComponentModel.ISupportInitialize)_grid).EndInit();
        _pnlBottom.ResumeLayout(false);
        ResumeLayout(false);
    }

    private System.Windows.Forms.Label _lbl;
    private System.Windows.Forms.DataGridView _grid;
    private System.Windows.Forms.Panel _pnlBottom;
    private System.Windows.Forms.Button _btnCancel;
    private System.Windows.Forms.Button _btnClose;
}
