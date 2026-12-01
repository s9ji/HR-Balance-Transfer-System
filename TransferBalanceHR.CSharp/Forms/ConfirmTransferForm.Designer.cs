namespace TransferBalanceHR.Forms;

partial class ConfirmTransferForm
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
        _grpOptions = new System.Windows.Forms.GroupBox();
        _btnAllTablesCounts = new System.Windows.Forms.Button();
        _btnShowHrStats = new System.Windows.Forms.Button();
        _btnShowAccounts = new System.Windows.Forms.Button();
        _btnDBStructure = new System.Windows.Forms.Button();
        _pnlSummary = new System.Windows.Forms.Panel();
        _lblSummary = new System.Windows.Forms.Label();
        _grpMain = new System.Windows.Forms.GroupBox();
        _dgvMain = new System.Windows.Forms.DataGridView();

        _grpOptions.SuspendLayout();
        _pnlSummary.SuspendLayout();
        _grpMain.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_dgvMain).BeginInit();
        SuspendLayout();

        //
        // _grpOptions
        //
        _grpOptions.Controls.Add(_btnAllTablesCounts);
        _grpOptions.Controls.Add(_btnShowHrStats);
        _grpOptions.Controls.Add(_btnShowAccounts);
        _grpOptions.Controls.Add(_btnDBStructure);
        _grpOptions.Dock = System.Windows.Forms.DockStyle.Top;
        _grpOptions.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
        _grpOptions.Location = new System.Drawing.Point(0, 0);
        _grpOptions.Name = "_grpOptions";
        _grpOptions.Size = new System.Drawing.Size(960, 50);
        _grpOptions.TabIndex = 0;
        _grpOptions.TabStop = false;
        _grpOptions.Text = "خيارات العرض والمطابقة";

        //
        // _btnDBStructure
        //
        _btnDBStructure.Cursor = System.Windows.Forms.Cursors.Hand;
        _btnDBStructure.Dock = System.Windows.Forms.DockStyle.Right;
        _btnDBStructure.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
        _btnDBStructure.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
        _btnDBStructure.Location = new System.Drawing.Point(747, 17);
        _btnDBStructure.Name = "_btnDBStructure";
        _btnDBStructure.Size = new System.Drawing.Size(210, 30);
        _btnDBStructure.TabIndex = 0;
        _btnDBStructure.Text = "مطابقة بنية قاعدة البيانات";
        _btnDBStructure.UseVisualStyleBackColor = true;
        _btnDBStructure.Click += _btnDBStructure_Click;

        //
        // _btnShowHrStats
        //
        _btnShowHrStats.Cursor = System.Windows.Forms.Cursors.Hand;
        _btnShowHrStats.Dock = System.Windows.Forms.DockStyle.Right;
        _btnShowHrStats.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
        _btnShowHrStats.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
        _btnShowHrStats.Location = new System.Drawing.Point(527, 17);
        _btnShowHrStats.Name = "_btnShowHrStats";
        _btnShowHrStats.Size = new System.Drawing.Size(220, 30);
        _btnShowHrStats.TabIndex = 1;
        _btnShowHrStats.Text = "إحصائيات الموارد البشرية المنقولة";
        _btnShowHrStats.UseVisualStyleBackColor = true;
        _btnShowHrStats.Click += _btnShowHrStats_Click;

        //
        // _btnShowAccounts
        //
        _btnShowAccounts.Cursor = System.Windows.Forms.Cursors.Hand;
        _btnShowAccounts.Dock = System.Windows.Forms.DockStyle.Right;
        _btnShowAccounts.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
        _btnShowAccounts.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
        _btnShowAccounts.Location = new System.Drawing.Point(347, 17);
        _btnShowAccounts.Name = "_btnShowAccounts";
        _btnShowAccounts.Size = new System.Drawing.Size(180, 30);
        _btnShowAccounts.TabIndex = 2;
        _btnShowAccounts.Text = "مطابقة الحسابات";
        _btnShowAccounts.UseVisualStyleBackColor = true;
        _btnShowAccounts.Click += _btnShowAccounts_Click;

        //
        // _btnAllTablesCounts
        //
        _btnAllTablesCounts.Cursor = System.Windows.Forms.Cursors.Hand;
        _btnAllTablesCounts.Dock = System.Windows.Forms.DockStyle.Right;
        _btnAllTablesCounts.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
        _btnAllTablesCounts.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
        _btnAllTablesCounts.Location = new System.Drawing.Point(157, 17);
        _btnAllTablesCounts.Name = "_btnAllTablesCounts";
        _btnAllTablesCounts.Size = new System.Drawing.Size(190, 30);
        _btnAllTablesCounts.TabIndex = 3;
        _btnAllTablesCounts.Text = "عدد البيانات بجميع الجداول";
        _btnAllTablesCounts.UseVisualStyleBackColor = true;
        _btnAllTablesCounts.Click += _btnAllTablesCounts_Click;

        //
        // _pnlSummary
        //
        _pnlSummary.BackColor = System.Drawing.Color.FromArgb(240, 246, 252);
        _pnlSummary.Controls.Add(_lblSummary);
        _pnlSummary.Dock = System.Windows.Forms.DockStyle.Top;
        _pnlSummary.Location = new System.Drawing.Point(0, 50);
        _pnlSummary.Name = "_pnlSummary";
        _pnlSummary.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
        _pnlSummary.Size = new System.Drawing.Size(960, 34);
        _pnlSummary.TabIndex = 1;

        //
        // _lblSummary
        //
        _lblSummary.Dock = System.Windows.Forms.DockStyle.Fill;
        _lblSummary.Font = new System.Drawing.Font("Tahoma", 8.5F, System.Drawing.FontStyle.Bold);
        _lblSummary.ForeColor = System.Drawing.Color.FromArgb(20, 60, 120);
        _lblSummary.Location = new System.Drawing.Point(10, 6);
        _lblSummary.Name = "_lblSummary";
        _lblSummary.Size = new System.Drawing.Size(940, 22);
        _lblSummary.TabIndex = 0;
        _lblSummary.Text = "جاري تحميل إحصائيات المطابقة...";
        _lblSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        //
        // _grpMain
        //
        _grpMain.Controls.Add(_dgvMain);
        _grpMain.Dock = System.Windows.Forms.DockStyle.Fill;
        _grpMain.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
        _grpMain.Location = new System.Drawing.Point(0, 84);
        _grpMain.Name = "_grpMain";
        _grpMain.Size = new System.Drawing.Size(960, 466);
        _grpMain.TabIndex = 2;
        _grpMain.TabStop = false;
        _grpMain.Text = "استعراض البيانات";

        //
        // _dgvMain
        //
        _dgvMain.AllowUserToAddRows = false;
        _dgvMain.AllowUserToDeleteRows = false;
        _dgvMain.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        _dgvMain.BackgroundColor = System.Drawing.Color.White;
        _dgvMain.BorderStyle = System.Windows.Forms.BorderStyle.None;
        _dgvMain.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        _dgvMain.Dock = System.Windows.Forms.DockStyle.Fill;
        _dgvMain.Location = new System.Drawing.Point(3, 17);
        _dgvMain.Name = "_dgvMain";
        _dgvMain.ReadOnly = true;
        _dgvMain.RowHeadersVisible = false;
        _dgvMain.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        _dgvMain.Size = new System.Drawing.Size(954, 446);
        _dgvMain.TabIndex = 0;

        //
        // ConfirmTransferForm
        //
        AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(960, 550);
        Controls.Add(_grpMain);
        Controls.Add(_pnlSummary);
        Controls.Add(_grpOptions);
        Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
        MaximizeBox = true;
        MinimizeBox = false;
        Name = "ConfirmTransferForm";
        RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        RightToLeftLayout = true;
        ShowIcon = false;
        ShowInTaskbar = false;
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "مطابقة نقل الأرصدة";
        Load += ConfirmTransferForm_Load;

        _grpOptions.ResumeLayout(false);
        _pnlSummary.ResumeLayout(false);
        _grpMain.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_dgvMain).EndInit();
        ResumeLayout(false);
    }

    private System.Windows.Forms.GroupBox _grpOptions = null!;
    private System.Windows.Forms.Button _btnAllTablesCounts = null!;
    private System.Windows.Forms.Button _btnShowHrStats = null!;
    private System.Windows.Forms.Button _btnShowAccounts = null!;
    private System.Windows.Forms.Button _btnDBStructure = null!;
    private System.Windows.Forms.Panel _pnlSummary = null!;
    private System.Windows.Forms.Label _lblSummary = null!;
    private System.Windows.Forms.GroupBox _grpMain = null!;
    private System.Windows.Forms.DataGridView _dgvMain = null!;
}
