namespace TransferBalanceHR.Forms;

partial class MainForm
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
        _pnlBanner = new System.Windows.Forms.Panel();
        _lblVersion = new System.Windows.Forms.Label();
        _pnlButtons = new System.Windows.Forms.Panel();
        _btnShowDatabases = new System.Windows.Forms.Button();
        _btnApplay = new System.Windows.Forms.Button();
        _btnShowConfirmation = new System.Windows.Forms.Button();
        _btnMaintenance = new System.Windows.Forms.Button();
        _btnMergeHR = new System.Windows.Forms.Button();
        _btnMergSchema = new System.Windows.Forms.Button();
        _pnlServer = new System.Windows.Forms.Panel();
        _lblServer = new System.Windows.Forms.Label();
        _cmbServers = new System.Windows.Forms.ComboBox();
        _btnRefresh = new System.Windows.Forms.Button();
        _lblUser = new System.Windows.Forms.Label();
        _txtUserName = new System.Windows.Forms.TextBox();
        _lblPass = new System.Windows.Forms.Label();
        _txtPassword = new System.Windows.Forms.TextBox();
        _lblRestore = new System.Windows.Forms.Label();
        _txtRestorePath = new System.Windows.Forms.TextBox();
        _btnRestorePath = new System.Windows.Forms.Button();
        _lblYear = new System.Windows.Forms.Label();
        _splitContainer = new System.Windows.Forms.SplitContainer();
        _pnlOptions = new System.Windows.Forms.Panel();
        _lblCycle = new System.Windows.Forms.Label();
        _dtpStartCycle = new System.Windows.Forms.DateTimePicker();
        _grpTransType = new System.Windows.Forms.GroupBox();
        _rdiTry = new System.Windows.Forms.RadioButton();
        _optRealWork = new System.Windows.Forms.RadioButton();
        _grpDataToTrans = new System.Windows.Forms.GroupBox();
        _rdiIndexDataOnly = new System.Windows.Forms.RadioButton();
        _rdiAllData = new System.Windows.Forms.RadioButton();
        _grpTransferMode = new System.Windows.Forms.GroupBox();
        _rdbFromDbAndNewDb = new System.Windows.Forms.RadioButton();
        _rdbMoveDbToDb = new System.Windows.Forms.RadioButton();
        _chkLockAccounts = new System.Windows.Forms.CheckBox();
        _chkLockDatabase = new System.Windows.Forms.CheckBox();
        _chkTransferHr = new System.Windows.Forms.CheckBox();
        _chkShowConfirm = new System.Windows.Forms.CheckBox();
        _chkUseNewBackup = new System.Windows.Forms.CheckBox();
        _chkFastMoving = new System.Windows.Forms.CheckBox();
        _chkAssetTransfer = new System.Windows.Forms.CheckBox();
        _chkStoreTempSupplier = new System.Windows.Forms.CheckBox();
        _pnlHrAvatar = new System.Windows.Forms.Panel();
        _chkTransferAccounts = new System.Windows.Forms.CheckBox();
        _pnlDatabasesRight = new System.Windows.Forms.Panel();
        _lblSrcDbTitle = new System.Windows.Forms.Label();
        _lstDatabasesSource = new System.Windows.Forms.ListBox();
        _lblTgtDbTitle = new System.Windows.Forms.Label();
        _lstDatabasesTarget = new System.Windows.Forms.ListBox();
        _pnlTargetNewDb = new System.Windows.Forms.Panel();
        _lblTargetNewDbTitle = new System.Windows.Forms.Label();
        _txtTargetNewDb = new System.Windows.Forms.TextBox();
        _lblTargetNewDbHint = new System.Windows.Forms.Label();
        _pnlProgress = new System.Windows.Forms.Panel();
        _lblStatues = new System.Windows.Forms.Label();
        _lblValue = new System.Windows.Forms.Label();
        _progressBar = new System.Windows.Forms.ProgressBar();
        _pnlFooter = new System.Windows.Forms.Panel();
        _btnToggleLog = new System.Windows.Forms.Button();
        _btnCancel = new System.Windows.Forms.Button();
        _pnlLogDrawer = new System.Windows.Forms.Panel();
        _pnlLogHeader = new System.Windows.Forms.Panel();
        _lblLogTitle = new System.Windows.Forms.Label();
        _btnSaveLog = new System.Windows.Forms.Button();
        _btnClearLog = new System.Windows.Forms.Button();
        _rtbLog = new System.Windows.Forms.RichTextBox();

        _pnlBanner.SuspendLayout();
        _pnlButtons.SuspendLayout();
        _pnlServer.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_splitContainer).BeginInit();
        _splitContainer.Panel1.SuspendLayout();
        _splitContainer.Panel2.SuspendLayout();
        _splitContainer.SuspendLayout();
        _pnlOptions.SuspendLayout();
        _grpTransType.SuspendLayout();
        _grpDataToTrans.SuspendLayout();
        _grpTransferMode.SuspendLayout();
        _pnlDatabasesRight.SuspendLayout();
        _pnlTargetNewDb.SuspendLayout();
        _pnlProgress.SuspendLayout();
        _pnlFooter.SuspendLayout();
        _pnlLogDrawer.SuspendLayout();
        _pnlLogHeader.SuspendLayout();
        SuspendLayout();

        //
        // _pnlBanner
        //
        _pnlBanner.BackColor = System.Drawing.Color.FromArgb(10, 40, 50);
        _pnlBanner.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
        _pnlBanner.Controls.Add(_lblVersion);
        _pnlBanner.Location = new System.Drawing.Point(0, 0);
        _pnlBanner.Name = "_pnlBanner";
        _pnlBanner.Size = new System.Drawing.Size(700, 115);
        _pnlBanner.TabIndex = 0;

        //
        // _lblVersion
        //
        _lblVersion.AutoSize = true;
        _lblVersion.BackColor = System.Drawing.Color.Transparent;
        _lblVersion.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular);
        _lblVersion.ForeColor = System.Drawing.Color.White;
        _lblVersion.Location = new System.Drawing.Point(6, 95);
        _lblVersion.Name = "_lblVersion";
        _lblVersion.Size = new System.Drawing.Size(73, 13);
        _lblVersion.TabIndex = 0;
        _lblVersion.Text = "V.271217003";

        //
        // _pnlButtons
        //
        _pnlButtons.BackColor = System.Drawing.Color.FromArgb(238, 240, 244);
        _pnlButtons.Controls.Add(_btnShowDatabases);
        _pnlButtons.Controls.Add(_btnApplay);
        _pnlButtons.Controls.Add(_btnShowConfirmation);
        _pnlButtons.Controls.Add(_btnMaintenance);
        _pnlButtons.Controls.Add(_btnMergeHR);
        _pnlButtons.Controls.Add(_btnMergSchema);
        _pnlButtons.Location = new System.Drawing.Point(0, 115);
        _pnlButtons.Name = "_pnlButtons";
        _pnlButtons.Size = new System.Drawing.Size(700, 32);
        _pnlButtons.TabIndex = 1;

        //
        // _btnShowDatabases
        //
        _btnShowDatabases.Cursor = System.Windows.Forms.Cursors.Hand;
        _btnShowDatabases.FlatStyle = System.Windows.Forms.FlatStyle.System;
        _btnShowDatabases.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
        _btnShowDatabases.Location = new System.Drawing.Point(568, 2);
        _btnShowDatabases.Name = "_btnShowDatabases";
        _btnShowDatabases.Size = new System.Drawing.Size(128, 28);
        _btnShowDatabases.TabIndex = 0;
        _btnShowDatabases.Text = "عرض قواعد البيانات";
        _btnShowDatabases.Click += _btnShowDatabases_Click;

        //
        // _btnApplay
        //
        _btnApplay.Cursor = System.Windows.Forms.Cursors.Hand;
        _btnApplay.FlatStyle = System.Windows.Forms.FlatStyle.System;
        _btnApplay.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
        _btnApplay.Location = new System.Drawing.Point(468, 2);
        _btnApplay.Name = "_btnApplay";
        _btnApplay.Size = new System.Drawing.Size(98, 28);
        _btnApplay.TabIndex = 1;
        _btnApplay.Text = "تطبيق النقل";
        _btnApplay.Click += _btnApplay_Click;

        //
        // _btnShowConfirmation
        //
        _btnShowConfirmation.Cursor = System.Windows.Forms.Cursors.Hand;
        _btnShowConfirmation.FlatStyle = System.Windows.Forms.FlatStyle.System;
        _btnShowConfirmation.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular);
        _btnShowConfirmation.Location = new System.Drawing.Point(368, 2);
        _btnShowConfirmation.Name = "_btnShowConfirmation";
        _btnShowConfirmation.Size = new System.Drawing.Size(98, 28);
        _btnShowConfirmation.TabIndex = 2;
        _btnShowConfirmation.Text = "مطابقة الأرصدة";
        _btnShowConfirmation.Click += _btnShowConfirmation_Click;

        //
        // _btnMaintenance
        //
        _btnMaintenance.Cursor = System.Windows.Forms.Cursors.Hand;
        _btnMaintenance.FlatStyle = System.Windows.Forms.FlatStyle.System;
        _btnMaintenance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular);
        _btnMaintenance.Location = new System.Drawing.Point(246, 2);
        _btnMaintenance.Name = "_btnMaintenance";
        _btnMaintenance.Size = new System.Drawing.Size(120, 28);
        _btnMaintenance.TabIndex = 3;
        _btnMaintenance.Text = "صيانة قاعدة البيانات";
        _btnMaintenance.Click += _btnMaintenance_Click;

        //
        // _btnMergeHR
        //
        _btnMergeHR.Cursor = System.Windows.Forms.Cursors.Hand;
        _btnMergeHR.FlatStyle = System.Windows.Forms.FlatStyle.System;
        _btnMergeHR.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular);
        _btnMergeHR.Location = new System.Drawing.Point(128, 2);
        _btnMergeHR.Name = "_btnMergeHR";
        _btnMergeHR.Size = new System.Drawing.Size(116, 28);
        _btnMergeHR.TabIndex = 4;
        _btnMergeHR.Text = "دمج نظام الموارد";
        _btnMergeHR.Click += _btnMergeHR_Click;

        //
        // _btnMergSchema
        //
        _btnMergSchema.Cursor = System.Windows.Forms.Cursors.Hand;
        _btnMergSchema.FlatStyle = System.Windows.Forms.FlatStyle.System;
        _btnMergSchema.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular);
        _btnMergSchema.Location = new System.Drawing.Point(4, 2);
        _btnMergSchema.Name = "_btnMergSchema";
        _btnMergSchema.Size = new System.Drawing.Size(122, 28);
        _btnMergSchema.TabIndex = 5;
        _btnMergSchema.Text = "دمج النظام المحاسبي";
        _btnMergSchema.Click += _btnMergSchema_Click;

        //
        // _pnlServer
        //
        _pnlServer.BackColor = System.Drawing.Color.FromArgb(255, 255, 225);
        _pnlServer.Controls.Add(_lblServer);
        _pnlServer.Controls.Add(_cmbServers);
        _pnlServer.Controls.Add(_btnRefresh);
        _pnlServer.Controls.Add(_lblUser);
        _pnlServer.Controls.Add(_txtUserName);
        _pnlServer.Controls.Add(_lblPass);
        _pnlServer.Controls.Add(_txtPassword);
        _pnlServer.Controls.Add(_lblRestore);
        _pnlServer.Controls.Add(_txtRestorePath);
        _pnlServer.Controls.Add(_btnRestorePath);
        _pnlServer.Controls.Add(_lblYear);
        _pnlServer.Location = new System.Drawing.Point(0, 147);
        _pnlServer.Name = "_pnlServer";
        _pnlServer.Size = new System.Drawing.Size(700, 83);
        _pnlServer.TabIndex = 2;

        //
        // _lblServer
        //
        _lblServer.AutoSize = true;
        _lblServer.BackColor = System.Drawing.Color.Transparent;
        _lblServer.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular);
        _lblServer.Location = new System.Drawing.Point(532, 12);
        _lblServer.Name = "_lblServer";
        _lblServer.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _lblServer.Size = new System.Drawing.Size(61, 13);
        _lblServer.TabIndex = 0;
        _lblServer.Text = "اسم المخدم";

        //
        // _cmbServers
        //
        _cmbServers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
        _cmbServers.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular);
        _cmbServers.Location = new System.Drawing.Point(326, 9);
        _cmbServers.Name = "_cmbServers";
        _cmbServers.Size = new System.Drawing.Size(200, 21);
        _cmbServers.TabIndex = 1;

        //
        // _btnRefresh
        //
        _btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
        _btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.System;
        _btnRefresh.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
        _btnRefresh.Location = new System.Drawing.Point(293, 8);
        _btnRefresh.Name = "_btnRefresh";
        _btnRefresh.Size = new System.Drawing.Size(28, 23);
        _btnRefresh.TabIndex = 2;
        _btnRefresh.Text = "...";
        _btnRefresh.Click += _btnRefresh_Click;

        //
        // _lblUser
        //
        _lblUser.AutoSize = true;
        _lblUser.BackColor = System.Drawing.Color.Transparent;
        _lblUser.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular);
        _lblUser.Location = new System.Drawing.Point(532, 44);
        _lblUser.Name = "_lblUser";
        _lblUser.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _lblUser.Size = new System.Drawing.Size(74, 13);
        _lblUser.TabIndex = 3;
        _lblUser.Text = "اسم المستخدم";

        //
        // _txtUserName
        //
        _txtUserName.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular);
        _txtUserName.Location = new System.Drawing.Point(476, 42);
        _txtUserName.Name = "_txtUserName";
        _txtUserName.Size = new System.Drawing.Size(50, 21);
        _txtUserName.TabIndex = 4;
        _txtUserName.Text = "sa";

        //
        // _lblPass
        //
        _lblPass.AutoSize = true;
        _lblPass.BackColor = System.Drawing.Color.Transparent;
        _lblPass.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular);
        _lblPass.Location = new System.Drawing.Point(404, 44);
        _lblPass.Name = "_lblPass";
        _lblPass.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _lblPass.Size = new System.Drawing.Size(59, 13);
        _lblPass.TabIndex = 5;
        _lblPass.Text = "كلمة المرور";

        //
        // _txtPassword
        //
        _txtPassword.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular);
        _txtPassword.Location = new System.Drawing.Point(324, 42);
        _txtPassword.Name = "_txtPassword";
        _txtPassword.Size = new System.Drawing.Size(76, 21);
        _txtPassword.TabIndex = 6;
        _txtPassword.UseSystemPasswordChar = true;

        //
        // _lblRestore
        //
        _lblRestore.AutoSize = true;
        _lblRestore.BackColor = System.Drawing.Color.Transparent;
        _lblRestore.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular);
        _lblRestore.Location = new System.Drawing.Point(75, 14);
        _lblRestore.Name = "_lblRestore";
        _lblRestore.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _lblRestore.Size = new System.Drawing.Size(162, 13);
        _lblRestore.TabIndex = 7;
        _lblRestore.Text = "مسار النسخ الإحتياطي و الإستعادة";

        //
        // _txtRestorePath
        //
        _txtRestorePath.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular);
        _txtRestorePath.Location = new System.Drawing.Point(48, 42);
        _txtRestorePath.Name = "_txtRestorePath";
        _txtRestorePath.ReadOnly = true;
        _txtRestorePath.Size = new System.Drawing.Size(226, 21);
        _txtRestorePath.TabIndex = 8;

        //
        // _btnRestorePath
        //
        _btnRestorePath.Cursor = System.Windows.Forms.Cursors.Hand;
        _btnRestorePath.FlatStyle = System.Windows.Forms.FlatStyle.System;
        _btnRestorePath.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
        _btnRestorePath.Location = new System.Drawing.Point(14, 41);
        _btnRestorePath.Name = "_btnRestorePath";
        _btnRestorePath.Size = new System.Drawing.Size(28, 23);
        _btnRestorePath.TabIndex = 9;
        _btnRestorePath.Text = "...";
        _btnRestorePath.Click += _btnRestorePath_Click;

        //
        // _lblYear
        //
        _lblYear.BackColor = System.Drawing.Color.Transparent;
        _lblYear.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
        _lblYear.ForeColor = System.Drawing.Color.Red;
        _lblYear.Location = new System.Drawing.Point(10, 10);
        _lblYear.Name = "_lblYear";
        _lblYear.Size = new System.Drawing.Size(50, 22);
        _lblYear.TabIndex = 10;
        _lblYear.Text = "2026";

        //
        // _splitContainer
        //
        _splitContainer.BackColor = System.Drawing.Color.FromArgb(180, 185, 195);
        _splitContainer.IsSplitterFixed = true;
        _splitContainer.Location = new System.Drawing.Point(0, 230);
        _splitContainer.Name = "_splitContainer";
        _splitContainer.Orientation = System.Windows.Forms.Orientation.Vertical;
        _splitContainer.Panel1.Controls.Add(_pnlOptions);
        _splitContainer.Panel1MinSize = 400;
        _splitContainer.Panel2.Controls.Add(_pnlDatabasesRight);
        _splitContainer.Panel2MinSize = 270;
        _splitContainer.Size = new System.Drawing.Size(700, 340);
        _splitContainer.SplitterDistance = 410;
        _splitContainer.TabIndex = 3;

        //
        // _pnlOptions
        //
        _pnlOptions.BackColor = System.Drawing.Color.White;
        _pnlOptions.Controls.Add(_lblCycle);
        _pnlOptions.Controls.Add(_dtpStartCycle);
        _pnlOptions.Controls.Add(_grpTransType);
        _pnlOptions.Controls.Add(_chkAssetTransfer);
        _pnlOptions.Controls.Add(_grpDataToTrans);
        _pnlOptions.Controls.Add(_grpTransferMode);
        _pnlOptions.Controls.Add(_chkLockAccounts);
        _pnlOptions.Controls.Add(_chkLockDatabase);
        _pnlOptions.Controls.Add(_chkShowConfirm);
        _pnlOptions.Controls.Add(_chkUseNewBackup);
        _pnlOptions.Controls.Add(_chkFastMoving);
        _pnlOptions.Controls.Add(_chkTransferHr);
        _pnlOptions.Controls.Add(_chkStoreTempSupplier);
        _pnlOptions.Controls.Add(_pnlHrAvatar);
        _pnlOptions.Controls.Add(_chkTransferAccounts);
        _pnlOptions.Dock = System.Windows.Forms.DockStyle.Fill;
        _pnlOptions.Location = new System.Drawing.Point(0, 0);
        _pnlOptions.Name = "_pnlOptions";
        _pnlOptions.Size = new System.Drawing.Size(410, 340);
        _pnlOptions.TabIndex = 0;

        //
        // _lblCycle
        //
        _lblCycle.AutoSize = true;
        _lblCycle.BackColor = System.Drawing.Color.Transparent;
        _lblCycle.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
        _lblCycle.ForeColor = System.Drawing.Color.FromArgb(200, 30, 30);
        _lblCycle.Location = new System.Drawing.Point(258, 9);
        _lblCycle.Name = "_lblCycle";
        _lblCycle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _lblCycle.Size = new System.Drawing.Size(124, 13);
        _lblCycle.TabIndex = 0;
        _lblCycle.Text = "بداية الفترة المحاسبية";

        //
        // _dtpStartCycle
        //
        _dtpStartCycle.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular);
        _dtpStartCycle.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        _dtpStartCycle.Location = new System.Drawing.Point(102, 7);
        _dtpStartCycle.Name = "_dtpStartCycle";
        _dtpStartCycle.Size = new System.Drawing.Size(150, 21);
        _dtpStartCycle.TabIndex = 1;

        //
        // _grpTransType
        //
        _grpTransType.BackColor = System.Drawing.Color.White;
        _grpTransType.Controls.Add(_rdiTry);
        _grpTransType.Controls.Add(_optRealWork);
        _grpTransType.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
        _grpTransType.ForeColor = System.Drawing.Color.FromArgb(200, 30, 30);
        _grpTransType.Location = new System.Drawing.Point(96, 30);
        _grpTransType.Name = "_grpTransType";
        _grpTransType.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _grpTransType.Size = new System.Drawing.Size(204, 48);
        _grpTransType.TabIndex = 2;
        _grpTransType.TabStop = false;
        _grpTransType.Text = "تنفيذ نقل أرصدة";

        //
        // _rdiTry
        //
        _rdiTry.BackColor = System.Drawing.Color.White;
        _rdiTry.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
        _rdiTry.Checked = true;
        _rdiTry.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular);
        _rdiTry.ForeColor = System.Drawing.Color.Black;
        _rdiTry.Location = new System.Drawing.Point(104, 18);
        _rdiTry.Name = "_rdiTry";
        _rdiTry.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _rdiTry.Size = new System.Drawing.Size(86, 20);
        _rdiTry.TabIndex = 0;
        _rdiTry.TabStop = true;
        _rdiTry.Text = "تجريبي";
        _rdiTry.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        _rdiTry.UseVisualStyleBackColor = false;

        //
        // _optRealWork
        //
        _optRealWork.BackColor = System.Drawing.Color.White;
        _optRealWork.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
        _optRealWork.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular);
        _optRealWork.ForeColor = System.Drawing.Color.Black;
        _optRealWork.Location = new System.Drawing.Point(12, 18);
        _optRealWork.Name = "_optRealWork";
        _optRealWork.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _optRealWork.Size = new System.Drawing.Size(80, 20);
        _optRealWork.TabIndex = 1;
        _optRealWork.Text = "حقيقي";
        _optRealWork.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        _optRealWork.UseVisualStyleBackColor = false;

        //
        // _chkAssetTransfer
        //
        _chkAssetTransfer.BackColor = System.Drawing.Color.Transparent;
        _chkAssetTransfer.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
        _chkAssetTransfer.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular);
        _chkAssetTransfer.Location = new System.Drawing.Point(8, 42);
        _chkAssetTransfer.Name = "_chkAssetTransfer";
        _chkAssetTransfer.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _chkAssetTransfer.Size = new System.Drawing.Size(84, 20);
        _chkAssetTransfer.TabIndex = 3;
        _chkAssetTransfer.Text = "نقل الاصول";
        _chkAssetTransfer.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        _chkAssetTransfer.UseVisualStyleBackColor = false;

        //
        // _grpDataToTrans
        //
        _grpDataToTrans.BackColor = System.Drawing.Color.White;
        _grpDataToTrans.Controls.Add(_rdiIndexDataOnly);
        _grpDataToTrans.Controls.Add(_rdiAllData);
        _grpDataToTrans.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
        _grpDataToTrans.ForeColor = System.Drawing.Color.FromArgb(200, 30, 30);
        _grpDataToTrans.Location = new System.Drawing.Point(208, 82);
        _grpDataToTrans.Name = "_grpDataToTrans";
        _grpDataToTrans.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _grpDataToTrans.Size = new System.Drawing.Size(192, 62);
        _grpDataToTrans.TabIndex = 4;
        _grpDataToTrans.TabStop = false;
        _grpDataToTrans.Text = "نقــل:";

        //
        // _rdiIndexDataOnly
        //
        _rdiIndexDataOnly.BackColor = System.Drawing.Color.White;
        _rdiIndexDataOnly.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
        _rdiIndexDataOnly.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular);
        _rdiIndexDataOnly.ForeColor = System.Drawing.Color.Black;
        _rdiIndexDataOnly.Location = new System.Drawing.Point(10, 16);
        _rdiIndexDataOnly.Name = "_rdiIndexDataOnly";
        _rdiIndexDataOnly.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _rdiIndexDataOnly.Size = new System.Drawing.Size(170, 19);
        _rdiIndexDataOnly.TabIndex = 0;
        _rdiIndexDataOnly.Text = "الأدلة فقط";
        _rdiIndexDataOnly.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        _rdiIndexDataOnly.UseVisualStyleBackColor = false;

        //
        // _rdiAllData
        //
        _rdiAllData.BackColor = System.Drawing.Color.White;
        _rdiAllData.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
        _rdiAllData.Checked = true;
        _rdiAllData.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular);
        _rdiAllData.ForeColor = System.Drawing.Color.Black;
        _rdiAllData.Location = new System.Drawing.Point(10, 37);
        _rdiAllData.Name = "_rdiAllData";
        _rdiAllData.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _rdiAllData.Size = new System.Drawing.Size(170, 19);
        _rdiAllData.TabIndex = 1;
        _rdiAllData.TabStop = true;
        _rdiAllData.Text = "الأدلة مع الأرصدة";
        _rdiAllData.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        _rdiAllData.UseVisualStyleBackColor = false;

        //
        // _grpTransferMode
        //
        _grpTransferMode.BackColor = System.Drawing.Color.White;
        _grpTransferMode.Controls.Add(_rdbFromDbAndNewDb);
        _grpTransferMode.Controls.Add(_rdbMoveDbToDb);
        _grpTransferMode.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
        _grpTransferMode.ForeColor = System.Drawing.Color.FromArgb(200, 30, 30);
        _grpTransferMode.Location = new System.Drawing.Point(8, 82);
        _grpTransferMode.Name = "_grpTransferMode";
        _grpTransferMode.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _grpTransferMode.Size = new System.Drawing.Size(194, 62);
        _grpTransferMode.TabIndex = 5;
        _grpTransferMode.TabStop = false;
        _grpTransferMode.Text = "طريقة النقــل:";

        //
        // _rdbFromDbAndNewDb
        //
        _rdbFromDbAndNewDb.BackColor = System.Drawing.Color.White;
        _rdbFromDbAndNewDb.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
        _rdbFromDbAndNewDb.Checked = true;
        _rdbFromDbAndNewDb.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular);
        _rdbFromDbAndNewDb.ForeColor = System.Drawing.Color.Black;
        _rdbFromDbAndNewDb.Location = new System.Drawing.Point(6, 16);
        _rdbFromDbAndNewDb.Name = "_rdbFromDbAndNewDb";
        _rdbFromDbAndNewDb.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _rdbFromDbAndNewDb.Size = new System.Drawing.Size(180, 19);
        _rdbFromDbAndNewDb.TabIndex = 0;
        _rdbFromDbAndNewDb.TabStop = true;
        _rdbFromDbAndNewDb.Text = "نقل مع فتح قاعدة بيانات جديدة";
        _rdbFromDbAndNewDb.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        _rdbFromDbAndNewDb.UseVisualStyleBackColor = false;
        _rdbFromDbAndNewDb.CheckedChanged += _rdbFromDbAndNewDb_CheckedChanged;

        //
        // _rdbMoveDbToDb
        //
        _rdbMoveDbToDb.BackColor = System.Drawing.Color.White;
        _rdbMoveDbToDb.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
        _rdbMoveDbToDb.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular);
        _rdbMoveDbToDb.ForeColor = System.Drawing.Color.Black;
        _rdbMoveDbToDb.Location = new System.Drawing.Point(6, 37);
        _rdbMoveDbToDb.Name = "_rdbMoveDbToDb";
        _rdbMoveDbToDb.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _rdbMoveDbToDb.Size = new System.Drawing.Size(180, 19);
        _rdbMoveDbToDb.TabIndex = 1;
        _rdbMoveDbToDb.Text = "نقل من القاعدة المصدر الى الهدف";
        _rdbMoveDbToDb.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        _rdbMoveDbToDb.UseVisualStyleBackColor = false;
        _rdbMoveDbToDb.CheckedChanged += _rdbMoveDbToDb_CheckedChanged;

        //
        // _chkLockAccounts
        //
        _chkLockAccounts.BackColor = System.Drawing.Color.Transparent;
        _chkLockAccounts.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
        _chkLockAccounts.Checked = true;
        _chkLockAccounts.CheckState = System.Windows.Forms.CheckState.Checked;
        _chkLockAccounts.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
        _chkLockAccounts.ForeColor = System.Drawing.Color.FromArgb(200, 30, 30);
        _chkLockAccounts.Location = new System.Drawing.Point(96, 150);
        _chkLockAccounts.Name = "_chkLockAccounts";
        _chkLockAccounts.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _chkLockAccounts.Size = new System.Drawing.Size(302, 20);
        _chkLockAccounts.TabIndex = 6;
        _chkLockAccounts.Text = "إقفال المصروفات والإيرادات قبل نقل الأرصدة";
        _chkLockAccounts.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        _chkLockAccounts.UseVisualStyleBackColor = false;

        //
        // _chkLockDatabase
        //
        _chkLockDatabase.BackColor = System.Drawing.Color.Transparent;
        _chkLockDatabase.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
        _chkLockDatabase.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
        _chkLockDatabase.ForeColor = System.Drawing.Color.FromArgb(200, 30, 30);
        _chkLockDatabase.Location = new System.Drawing.Point(96, 172);
        _chkLockDatabase.Name = "_chkLockDatabase";
        _chkLockDatabase.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _chkLockDatabase.Size = new System.Drawing.Size(302, 20);
        _chkLockDatabase.TabIndex = 7;
        _chkLockDatabase.Text = "للقراءة فقط (عدم السماح بتعديل الملف المصدر)";
        _chkLockDatabase.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        _chkLockDatabase.UseVisualStyleBackColor = false;

        //
        // _chkShowConfirm
        //
        _chkShowConfirm.BackColor = System.Drawing.Color.Transparent;
        _chkShowConfirm.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
        _chkShowConfirm.Checked = true;
        _chkShowConfirm.CheckState = System.Windows.Forms.CheckState.Checked;
        _chkShowConfirm.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular);
        _chkShowConfirm.Location = new System.Drawing.Point(96, 194);
        _chkShowConfirm.Name = "_chkShowConfirm";
        _chkShowConfirm.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _chkShowConfirm.Size = new System.Drawing.Size(302, 20);
        _chkShowConfirm.TabIndex = 8;
        _chkShowConfirm.Text = "عرض مطابقة الأرصدة بعد النقل";
        _chkShowConfirm.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        _chkShowConfirm.UseVisualStyleBackColor = false;

        //
        // _chkUseNewBackup
        //
        _chkUseNewBackup.BackColor = System.Drawing.Color.Transparent;
        _chkUseNewBackup.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
        _chkUseNewBackup.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular);
        _chkUseNewBackup.Location = new System.Drawing.Point(96, 216);
        _chkUseNewBackup.Name = "_chkUseNewBackup";
        _chkUseNewBackup.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _chkUseNewBackup.Size = new System.Drawing.Size(302, 20);
        _chkUseNewBackup.TabIndex = 9;
        _chkUseNewBackup.Text = "استخدام نسخ احتياطي بديل (Backup / Restore)";
        _chkUseNewBackup.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        _chkUseNewBackup.UseVisualStyleBackColor = false;

        //
        // _chkFastMoving
        //
        _chkFastMoving.BackColor = System.Drawing.Color.Transparent;
        _chkFastMoving.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
        _chkFastMoving.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular);
        _chkFastMoving.Location = new System.Drawing.Point(96, 238);
        _chkFastMoving.Name = "_chkFastMoving";
        _chkFastMoving.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _chkFastMoving.Size = new System.Drawing.Size(302, 20);
        _chkFastMoving.TabIndex = 10;
        _chkFastMoving.Text = "تسريع عملية نقل الارصدة";
        _chkFastMoving.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        _chkFastMoving.UseVisualStyleBackColor = false;

        //
        // _chkTransferHr
        //
        _chkTransferHr.BackColor = System.Drawing.Color.Transparent;
        _chkTransferHr.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
        _chkTransferHr.Checked = true;
        _chkTransferHr.CheckState = System.Windows.Forms.CheckState.Checked;
        _chkTransferHr.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
        _chkTransferHr.ForeColor = System.Drawing.Color.FromArgb(16, 128, 64);
        _chkTransferHr.Location = new System.Drawing.Point(96, 260);
        _chkTransferHr.Name = "_chkTransferHr";
        _chkTransferHr.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _chkTransferHr.Size = new System.Drawing.Size(302, 20);
        _chkTransferHr.TabIndex = 11;
        _chkTransferHr.Text = "نقل أرصدة إجازات الموارد البشرية";
        _chkTransferHr.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        _chkTransferHr.UseVisualStyleBackColor = false;

        //
        // _chkStoreTempSupplier
        //
        _chkStoreTempSupplier.BackColor = System.Drawing.Color.Transparent;
        _chkStoreTempSupplier.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
        _chkStoreTempSupplier.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular);
        _chkStoreTempSupplier.Location = new System.Drawing.Point(96, 282);
        _chkStoreTempSupplier.Name = "_chkStoreTempSupplier";
        _chkStoreTempSupplier.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _chkStoreTempSupplier.Size = new System.Drawing.Size(302, 20);
        _chkStoreTempSupplier.TabIndex = 12;
        _chkStoreTempSupplier.Text = "الاعتماد على مورد مؤقت في حالة عدم تطابق المخزون";
        _chkStoreTempSupplier.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        _chkStoreTempSupplier.UseVisualStyleBackColor = false;

        //
        // _pnlHrAvatar
        //
        _pnlHrAvatar.BackColor = System.Drawing.Color.Transparent;
        _pnlHrAvatar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
        _pnlHrAvatar.Location = new System.Drawing.Point(10, 160);
        _pnlHrAvatar.Name = "_pnlHrAvatar";
        _pnlHrAvatar.Size = new System.Drawing.Size(78, 78);
        _pnlHrAvatar.TabIndex = 13;

        //
        // _chkTransferAccounts
        //
        _chkTransferAccounts.BackColor = System.Drawing.Color.FromArgb(50, 205, 50);
        _chkTransferAccounts.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
        _chkTransferAccounts.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
        _chkTransferAccounts.ForeColor = System.Drawing.Color.White;
        _chkTransferAccounts.Location = new System.Drawing.Point(96, 306);
        _chkTransferAccounts.Name = "_chkTransferAccounts";
        _chkTransferAccounts.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _chkTransferAccounts.Size = new System.Drawing.Size(302, 24);
        _chkTransferAccounts.TabIndex = 14;
        _chkTransferAccounts.Text = "نقل الدليل المحاسبي";
        _chkTransferAccounts.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        _chkTransferAccounts.UseVisualStyleBackColor = false;

        //
        // _pnlDatabasesRight
        //
        _pnlDatabasesRight.BackColor = System.Drawing.Color.FromArgb(255, 255, 225);
        _pnlDatabasesRight.Controls.Add(_lblSrcDbTitle);
        _pnlDatabasesRight.Controls.Add(_lstDatabasesSource);
        _pnlDatabasesRight.Controls.Add(_lblTgtDbTitle);
        _pnlDatabasesRight.Controls.Add(_lstDatabasesTarget);
        _pnlDatabasesRight.Controls.Add(_pnlTargetNewDb);
        _pnlDatabasesRight.Dock = System.Windows.Forms.DockStyle.Fill;
        _pnlDatabasesRight.Location = new System.Drawing.Point(0, 0);
        _pnlDatabasesRight.Name = "_pnlDatabasesRight";
        _pnlDatabasesRight.Size = new System.Drawing.Size(286, 340);
        _pnlDatabasesRight.TabIndex = 0;

        //
        // _lblSrcDbTitle
        //
        _lblSrcDbTitle.AutoSize = true;
        _lblSrcDbTitle.BackColor = System.Drawing.Color.Transparent;
        _lblSrcDbTitle.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
        _lblSrcDbTitle.ForeColor = System.Drawing.Color.FromArgb(200, 30, 30);
        _lblSrcDbTitle.Location = new System.Drawing.Point(10, 6);
        _lblSrcDbTitle.Name = "_lblSrcDbTitle";
        _lblSrcDbTitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _lblSrcDbTitle.Size = new System.Drawing.Size(124, 13);
        _lblSrcDbTitle.TabIndex = 0;
        _lblSrcDbTitle.Text = "قواعد البيانات المصدر";

        //
        // _lstDatabasesSource
        //
        _lstDatabasesSource.BackColor = System.Drawing.Color.FromArgb(255, 255, 225);
        _lstDatabasesSource.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        _lstDatabasesSource.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular);
        _lstDatabasesSource.IntegralHeight = false;
        _lstDatabasesSource.Location = new System.Drawing.Point(6, 26);
        _lstDatabasesSource.Name = "_lstDatabasesSource";
        _lstDatabasesSource.Size = new System.Drawing.Size(274, 136);
        _lstDatabasesSource.TabIndex = 1;
        _lstDatabasesSource.SelectedIndexChanged += _lstDatabasesSource_SelectedIndexChanged;

        //
        // _lblTgtDbTitle
        //
        _lblTgtDbTitle.AutoSize = true;
        _lblTgtDbTitle.BackColor = System.Drawing.Color.Transparent;
        _lblTgtDbTitle.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
        _lblTgtDbTitle.ForeColor = System.Drawing.Color.FromArgb(200, 30, 30);
        _lblTgtDbTitle.Location = new System.Drawing.Point(10, 168);
        _lblTgtDbTitle.Name = "_lblTgtDbTitle";
        _lblTgtDbTitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _lblTgtDbTitle.Size = new System.Drawing.Size(121, 13);
        _lblTgtDbTitle.TabIndex = 2;
        _lblTgtDbTitle.Text = "قواعد البيانات الهدف";

        //
        // _lstDatabasesTarget
        //
        _lstDatabasesTarget.BackColor = System.Drawing.Color.FromArgb(255, 255, 225);
        _lstDatabasesTarget.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        _lstDatabasesTarget.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular);
        _lstDatabasesTarget.IntegralHeight = false;
        _lstDatabasesTarget.Location = new System.Drawing.Point(6, 188);
        _lstDatabasesTarget.Name = "_lstDatabasesTarget";
        _lstDatabasesTarget.Size = new System.Drawing.Size(274, 144);
        _lstDatabasesTarget.TabIndex = 3;
        _lstDatabasesTarget.Visible = false;

        //
        // _pnlTargetNewDb
        //
        _pnlTargetNewDb.BackColor = System.Drawing.Color.FromArgb(255, 255, 225);
        _pnlTargetNewDb.Controls.Add(_lblTargetNewDbTitle);
        _pnlTargetNewDb.Controls.Add(_txtTargetNewDb);
        _pnlTargetNewDb.Controls.Add(_lblTargetNewDbHint);
        _pnlTargetNewDb.Location = new System.Drawing.Point(6, 188);
        _pnlTargetNewDb.Name = "_pnlTargetNewDb";
        _pnlTargetNewDb.Size = new System.Drawing.Size(274, 144);
        _pnlTargetNewDb.TabIndex = 4;

        //
        // _lblTargetNewDbTitle
        //
        _lblTargetNewDbTitle.AutoSize = true;
        _lblTargetNewDbTitle.BackColor = System.Drawing.Color.Transparent;
        _lblTargetNewDbTitle.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
        _lblTargetNewDbTitle.ForeColor = System.Drawing.Color.FromArgb(20, 30, 45);
        _lblTargetNewDbTitle.Location = new System.Drawing.Point(8, 8);
        _lblTargetNewDbTitle.Name = "_lblTargetNewDbTitle";
        _lblTargetNewDbTitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _lblTargetNewDbTitle.Size = new System.Drawing.Size(156, 13);
        _lblTargetNewDbTitle.TabIndex = 0;
        _lblTargetNewDbTitle.Text = "اسم قاعدة البيانات الجديدة:";

        //
        // _txtTargetNewDb
        //
        _txtTargetNewDb.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
        _txtTargetNewDb.ForeColor = System.Drawing.Color.FromArgb(28, 90, 180);
        _txtTargetNewDb.Location = new System.Drawing.Point(8, 30);
        _txtTargetNewDb.Name = "_txtTargetNewDb";
        _txtTargetNewDb.Size = new System.Drawing.Size(256, 22);
        _txtTargetNewDb.TabIndex = 1;

        //
        // _lblTargetNewDbHint
        //
        _lblTargetNewDbHint.BackColor = System.Drawing.Color.Transparent;
        _lblTargetNewDbHint.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular);
        _lblTargetNewDbHint.ForeColor = System.Drawing.Color.FromArgb(100, 110, 125);
        _lblTargetNewDbHint.Location = new System.Drawing.Point(8, 60);
        _lblTargetNewDbHint.Name = "_lblTargetNewDbHint";
        _lblTargetNewDbHint.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _lblTargetNewDbHint.Size = new System.Drawing.Size(256, 55);
        _lblTargetNewDbHint.TabIndex = 2;
        _lblTargetNewDbHint.Text = "سيتم إنشاء قاعدة البيانات تلقائياً ونقل الهيكل والجداول والأرصدة إليها.";

        //
        // _pnlProgress
        //
        _pnlProgress.BackColor = System.Drawing.Color.FromArgb(244, 246, 250);
        _pnlProgress.Controls.Add(_lblStatues);
        _pnlProgress.Controls.Add(_lblValue);
        _pnlProgress.Controls.Add(_progressBar);
        _pnlProgress.Location = new System.Drawing.Point(0, 570);
        _pnlProgress.Name = "_pnlProgress";
        _pnlProgress.Size = new System.Drawing.Size(700, 66);
        _pnlProgress.TabIndex = 4;

        //
        // _lblStatues
        //
        _lblStatues.BackColor = System.Drawing.Color.Transparent;
        _lblStatues.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
        _lblStatues.ForeColor = System.Drawing.Color.Black;
        _lblStatues.Location = new System.Drawing.Point(8, 6);
        _lblStatues.Name = "_lblStatues";
        _lblStatues.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _lblStatues.Size = new System.Drawing.Size(684, 16);
        _lblStatues.TabIndex = 0;
        _lblStatues.Text = "...";

        //
        // _lblValue
        //
        _lblValue.BackColor = System.Drawing.Color.Transparent;
        _lblValue.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular);
        _lblValue.ForeColor = System.Drawing.Color.ForestGreen;
        _lblValue.Location = new System.Drawing.Point(8, 24);
        _lblValue.Name = "_lblValue";
        _lblValue.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _lblValue.Size = new System.Drawing.Size(684, 16);
        _lblValue.TabIndex = 1;
        _lblValue.Text = "...";

        //
        // _progressBar
        //
        _progressBar.Location = new System.Drawing.Point(8, 44);
        _progressBar.Name = "_progressBar";
        _progressBar.Size = new System.Drawing.Size(684, 16);
        _progressBar.TabIndex = 2;

        //
        // _pnlFooter
        //
        _pnlFooter.BackColor = System.Drawing.Color.FromArgb(228, 230, 236);
        _pnlFooter.Controls.Add(_btnToggleLog);
        _pnlFooter.Controls.Add(_btnCancel);
        _pnlFooter.Location = new System.Drawing.Point(0, 636);
        _pnlFooter.Name = "_pnlFooter";
        _pnlFooter.Size = new System.Drawing.Size(700, 30);
        _pnlFooter.TabIndex = 5;

        //
        // _btnToggleLog
        //
        _btnToggleLog.Cursor = System.Windows.Forms.Cursors.Hand;
        _btnToggleLog.FlatStyle = System.Windows.Forms.FlatStyle.System;
        _btnToggleLog.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular);
        _btnToggleLog.Location = new System.Drawing.Point(578, 3);
        _btnToggleLog.Name = "_btnToggleLog";
        _btnToggleLog.Size = new System.Drawing.Size(115, 24);
        _btnToggleLog.TabIndex = 0;
        _btnToggleLog.Text = "سجل التفاصيل ▲";
        _btnToggleLog.Click += _btnToggleLog_Click;

        //
        // _btnCancel
        //
        _btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
        _btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.System;
        _btnCancel.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular);
        _btnCancel.ForeColor = System.Drawing.Color.FromArgb(200, 30, 30);
        _btnCancel.Location = new System.Drawing.Point(468, 3);
        _btnCancel.Name = "_btnCancel";
        _btnCancel.Size = new System.Drawing.Size(100, 24);
        _btnCancel.TabIndex = 1;
        _btnCancel.Text = "إلغاء العملية";
        _btnCancel.Click += _btnCancel_Click;

        //
        // _pnlLogDrawer
        //
        _pnlLogDrawer.BackColor = System.Drawing.Color.White;
        _pnlLogDrawer.Controls.Add(_pnlLogHeader);
        _pnlLogDrawer.Controls.Add(_rtbLog);
        _pnlLogDrawer.Location = new System.Drawing.Point(0, 666);
        _pnlLogDrawer.Name = "_pnlLogDrawer";
        _pnlLogDrawer.Size = new System.Drawing.Size(700, 140);
        _pnlLogDrawer.TabIndex = 6;
        _pnlLogDrawer.Visible = false;

        //
        // _pnlLogHeader
        //
        _pnlLogHeader.BackColor = System.Drawing.Color.FromArgb(238, 240, 244);
        _pnlLogHeader.Controls.Add(_lblLogTitle);
        _pnlLogHeader.Controls.Add(_btnSaveLog);
        _pnlLogHeader.Controls.Add(_btnClearLog);
        _pnlLogHeader.Location = new System.Drawing.Point(0, 0);
        _pnlLogHeader.Name = "_pnlLogHeader";
        _pnlLogHeader.Size = new System.Drawing.Size(700, 24);
        _pnlLogHeader.TabIndex = 0;

        //
        // _lblLogTitle
        //
        _lblLogTitle.AutoSize = true;
        _lblLogTitle.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
        _lblLogTitle.Location = new System.Drawing.Point(8, 5);
        _lblLogTitle.Name = "_lblLogTitle";
        _lblLogTitle.Size = new System.Drawing.Size(134, 13);
        _lblLogTitle.TabIndex = 0;
        _lblLogTitle.Text = "سجل العمليات التفصيلي:";

        //
        // _btnSaveLog
        //
        _btnSaveLog.Cursor = System.Windows.Forms.Cursors.Hand;
        _btnSaveLog.FlatStyle = System.Windows.Forms.FlatStyle.System;
        _btnSaveLog.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular);
        _btnSaveLog.Location = new System.Drawing.Point(550, 2);
        _btnSaveLog.Name = "_btnSaveLog";
        _btnSaveLog.Size = new System.Drawing.Size(80, 20);
        _btnSaveLog.TabIndex = 1;
        _btnSaveLog.Text = "حفظ السجل";
        _btnSaveLog.Click += _btnSaveLog_Click;

        //
        // _btnClearLog
        //
        _btnClearLog.Cursor = System.Windows.Forms.Cursors.Hand;
        _btnClearLog.FlatStyle = System.Windows.Forms.FlatStyle.System;
        _btnClearLog.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular);
        _btnClearLog.Location = new System.Drawing.Point(638, 2);
        _btnClearLog.Name = "_btnClearLog";
        _btnClearLog.Size = new System.Drawing.Size(55, 20);
        _btnClearLog.TabIndex = 2;
        _btnClearLog.Text = "مسح";
        _btnClearLog.Click += _btnClearLog_Click;

        //
        // _rtbLog
        //
        _rtbLog.BackColor = System.Drawing.Color.FromArgb(250, 252, 255);
        _rtbLog.BorderStyle = System.Windows.Forms.BorderStyle.None;
        _rtbLog.Font = new System.Drawing.Font("Consolas", 8.25F, System.Drawing.FontStyle.Regular);
        _rtbLog.Location = new System.Drawing.Point(0, 24);
        _rtbLog.Name = "_rtbLog";
        _rtbLog.ReadOnly = true;
        _rtbLog.Size = new System.Drawing.Size(700, 116);
        _rtbLog.TabIndex = 1;
        _rtbLog.Text = "";

        //
        // MainForm
        //
        AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.SystemColors.Control;
        ClientSize = new System.Drawing.Size(700, 666);
        ControlBox = true;
        Controls.Add(_pnlBanner);
        Controls.Add(_pnlButtons);
        Controls.Add(_pnlServer);
        Controls.Add(_splitContainer);
        Controls.Add(_pnlProgress);
        Controls.Add(_pnlFooter);
        Controls.Add(_pnlLogDrawer);
        Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimizeBox = true;
        Name = "MainForm";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "برنامج نقل الأرصدة نظام الموارد البشرية";

        _pnlBanner.ResumeLayout(false);
        _pnlBanner.PerformLayout();
        _pnlButtons.ResumeLayout(false);
        _pnlServer.ResumeLayout(false);
        _pnlServer.PerformLayout();
        _splitContainer.Panel1.ResumeLayout(false);
        _splitContainer.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_splitContainer).EndInit();
        _splitContainer.ResumeLayout(false);
        _pnlOptions.ResumeLayout(false);
        _pnlOptions.PerformLayout();
        _grpTransType.ResumeLayout(false);
        _grpDataToTrans.ResumeLayout(false);
        _grpTransferMode.ResumeLayout(false);
        _pnlDatabasesRight.ResumeLayout(false);
        _pnlDatabasesRight.PerformLayout();
        _pnlTargetNewDb.ResumeLayout(false);
        _pnlTargetNewDb.PerformLayout();
        _pnlProgress.ResumeLayout(false);
        _pnlFooter.ResumeLayout(false);
        _pnlLogDrawer.ResumeLayout(false);
        _pnlLogHeader.ResumeLayout(false);
        _pnlLogHeader.PerformLayout();
        ResumeLayout(false);
    }

    private System.Windows.Forms.Panel _pnlBanner = null!;
    private System.Windows.Forms.Label _lblVersion = null!;
    private System.Windows.Forms.Panel _pnlButtons = null!;
    private System.Windows.Forms.Button _btnShowDatabases = null!;
    private System.Windows.Forms.Button _btnApplay = null!;
    private System.Windows.Forms.Button _btnShowConfirmation = null!;
    private System.Windows.Forms.Button _btnMaintenance = null!;
    private System.Windows.Forms.Button _btnMergeHR = null!;
    private System.Windows.Forms.Button _btnMergSchema = null!;
    private System.Windows.Forms.Panel _pnlServer = null!;
    private System.Windows.Forms.Label _lblServer = null!;
    private System.Windows.Forms.ComboBox _cmbServers = null!;
    private System.Windows.Forms.Button _btnRefresh = null!;
    private System.Windows.Forms.Label _lblUser = null!;
    private System.Windows.Forms.TextBox _txtUserName = null!;
    private System.Windows.Forms.Label _lblPass = null!;
    private System.Windows.Forms.TextBox _txtPassword = null!;
    private System.Windows.Forms.Label _lblRestore = null!;
    private System.Windows.Forms.TextBox _txtRestorePath = null!;
    private System.Windows.Forms.Button _btnRestorePath = null!;
    private System.Windows.Forms.Label _lblYear = null!;
    private System.Windows.Forms.SplitContainer _splitContainer = null!;
    private System.Windows.Forms.Panel _pnlOptions = null!;
    private System.Windows.Forms.Label _lblCycle = null!;
    private System.Windows.Forms.DateTimePicker _dtpStartCycle = null!;
    private System.Windows.Forms.GroupBox _grpTransType = null!;
    private System.Windows.Forms.RadioButton _rdiTry = null!;
    private System.Windows.Forms.RadioButton _optRealWork = null!;
    private System.Windows.Forms.GroupBox _grpDataToTrans = null!;
    private System.Windows.Forms.RadioButton _rdiIndexDataOnly = null!;
    private System.Windows.Forms.RadioButton _rdiAllData = null!;
    private System.Windows.Forms.GroupBox _grpTransferMode = null!;
    private System.Windows.Forms.RadioButton _rdbFromDbAndNewDb = null!;
    private System.Windows.Forms.RadioButton _rdbMoveDbToDb = null!;
    private System.Windows.Forms.CheckBox _chkLockAccounts = null!;
    private System.Windows.Forms.CheckBox _chkLockDatabase = null!;
    private System.Windows.Forms.CheckBox _chkTransferHr = null!;
    private System.Windows.Forms.CheckBox _chkShowConfirm = null!;
    private System.Windows.Forms.CheckBox _chkUseNewBackup = null!;
    private System.Windows.Forms.CheckBox _chkFastMoving = null!;
    private System.Windows.Forms.CheckBox _chkAssetTransfer = null!;
    private System.Windows.Forms.CheckBox _chkStoreTempSupplier = null!;
    private System.Windows.Forms.Panel _pnlHrAvatar = null!;
    private System.Windows.Forms.CheckBox _chkTransferAccounts = null!;
    private System.Windows.Forms.Panel _pnlDatabasesRight = null!;
    private System.Windows.Forms.Label _lblSrcDbTitle = null!;
    private System.Windows.Forms.ListBox _lstDatabasesSource = null!;
    private System.Windows.Forms.Label _lblTgtDbTitle = null!;
    private System.Windows.Forms.ListBox _lstDatabasesTarget = null!;
    private System.Windows.Forms.Panel _pnlTargetNewDb = null!;
    private System.Windows.Forms.Label _lblTargetNewDbTitle = null!;
    private System.Windows.Forms.TextBox _txtTargetNewDb = null!;
    private System.Windows.Forms.Label _lblTargetNewDbHint = null!;
    private System.Windows.Forms.Panel _pnlProgress = null!;
    private System.Windows.Forms.Label _lblStatues = null!;
    private System.Windows.Forms.Label _lblValue = null!;
    private System.Windows.Forms.ProgressBar _progressBar = null!;
    private System.Windows.Forms.Panel _pnlFooter = null!;
    private System.Windows.Forms.Button _btnToggleLog = null!;
    private System.Windows.Forms.Button _btnCancel = null!;
    private System.Windows.Forms.Panel _pnlLogDrawer = null!;
    private System.Windows.Forms.RichTextBox _rtbLog = null!;
    private System.Windows.Forms.Panel _pnlLogHeader = null!;
    private System.Windows.Forms.Label _lblLogTitle = null!;
    private System.Windows.Forms.Button _btnSaveLog = null!;
    private System.Windows.Forms.Button _btnClearLog = null!;
}
