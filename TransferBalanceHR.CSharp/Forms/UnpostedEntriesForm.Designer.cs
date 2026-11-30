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
        _lbl = new System.Windows.Forms.Label();
        _grid = new System.Windows.Forms.DataGridView();
        _pnlBottom = new System.Windows.Forms.Panel();
        _btnCancel = new System.Windows.Forms.Button();
        _btnClose = new System.Windows.Forms.Button();

        ((System.ComponentModel.ISupportInitialize)_grid).BeginInit();
        _pnlBottom.SuspendLayout();
        SuspendLayout();

        // _lbl
        _lbl.Dock = System.Windows.Forms.DockStyle.Top;
        _lbl.Height = 55;
        _lbl.Padding = new System.Windows.Forms.Padding(12);
        _lbl.ForeColor = System.Drawing.Color.DarkRed;
        _lbl.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Bold);

        // _grid
        _grid.Dock = System.Windows.Forms.DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        _grid.BackgroundColor = System.Drawing.Color.White;
        _grid.RowHeadersVisible = false;
        _grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

        // _pnlBottom
        _pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
        _pnlBottom.Height = 46;
        _pnlBottom.BackColor = System.Drawing.Color.FromArgb(240, 242, 245);
        _pnlBottom.Controls.AddRange(new System.Windows.Forms.Control[] { _btnCancel, _btnClose });

        // _btnCancel
        _btnCancel.Text = "إلغاء العملية";
        _btnCancel.Location = new System.Drawing.Point(15, 8);
        _btnCancel.Size = new System.Drawing.Size(130, 30);
        _btnCancel.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold);
        _btnCancel.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
        _btnCancel.ForeColor = System.Drawing.Color.White;
        _btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        _btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
        _btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;

        // _btnClose
        _btnClose.Text = "إغلاق النافذة";
        _btnClose.Location = new System.Drawing.Point(155, 8);
        _btnClose.Size = new System.Drawing.Size(110, 30);
        _btnClose.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular);
        _btnClose.FlatStyle = System.Windows.Forms.FlatStyle.System;
        _btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
        _btnClose.DialogResult = System.Windows.Forms.DialogResult.OK;

        // Form
        RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        RightToLeftLayout = true;
        ClientSize = new System.Drawing.Size(860, 520);
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        Controls.Add(_grid);
        Controls.Add(_lbl);
        Controls.Add(_pnlBottom);

        CancelButton = _btnCancel;
        AcceptButton = _btnCancel;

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
