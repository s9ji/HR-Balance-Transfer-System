namespace TransferBalanceHR.Forms;

partial class MainForm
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
        _pnlBanner = new Panel();
        _lblVersion = new Label();
        _pnlButtons = new Panel();
        _btnShowDatabases = new Button();
        _btnApplay = new Button();
        _btnShowConfirmation = new Button();
        _btnMaintenance = new Button();
        _btnMergeHR = new Button();
        _btnMergSchema = new Button();
        _pnlServer = new Panel();
        _lblServer = new Label();
        _cmbServers = new ComboBox();
        _btnRefresh = new Button();
        _lblUser = new Label();
        _txtUserName = new TextBox();
        _lblPass = new Label();
        _txtPassword = new TextBox();
        _lblRestore = new Label();
        _txtRestorePath = new TextBox();
        _btnRestorePath = new Button();
        _lblYear = new Label();
        _splitContainer = new SplitContainer();
        _pnlOptions = new Panel();
        _lblCycle = new Label();
        _dtpStartCycle = new DateTimePicker();
        _grpTransType = new GroupBox();
        _rdiTry = new RadioButton();
        _optRealWork = new RadioButton();
        _grpDataToTrans = new GroupBox();
        _rdiIndexDataOnly = new RadioButton();
        _rdiAllData = new RadioButton();
        _grpTransferMode = new GroupBox();
        _rdbFromDbAndNewDb = new RadioButton();
        _rdbMoveDbToDb = new RadioButton();
        _chkLockAccounts = new CheckBox();
        _chkLockDatabase = new CheckBox();
        _chkTransferHr = new CheckBox();
        _chkShowConfirm = new CheckBox();
        _chkUseNewBackup = new CheckBox();
        _chkFastMoving = new CheckBox();
        _chkAssetTransfer = new CheckBox();
        _chkStoreTempSupplier = new CheckBox();
        _pnlHrAvatar = new Panel();
        _chkTransferAccounts = new CheckBox();
        _pnlDatabasesRight = new Panel();
        _lblSrcDbTitle = new Label();
        _lstDatabasesSource = new ListBox();
        _lblTgtDbTitle = new Label();
        _lstDatabasesTarget = new ListBox();
        _pnlTargetNewDb = new Panel();
        _lblTargetNewDbTitle = new Label();
        _txtTargetNewDb = new TextBox();
        _lblTargetNewDbHint = new Label();
        _pnlProgress = new Panel();
        _lblStatues = new Label();
        _lblValue = new Label();
        _progressBar = new ProgressBar();
        _pnlFooter = new Panel();
        _btnToggleLog = new Button();
        _btnCancel = new Button();
        _pnlLogDrawer = new Panel();
        _pnlLogHeader = new Panel();
        _lblLogTitle = new Label();
        _btnSaveLog = new Button();
        _btnClearLog = new Button();
        _rtbLog = new RichTextBox();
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
        _pnlBanner.BackColor = Color.FromArgb(10, 40, 50);
        _pnlBanner.BackgroundImageLayout = ImageLayout.Stretch;
        _pnlBanner.Controls.Add(_lblVersion);
        _pnlBanner.Location = new Point(0, 0);
        _pnlBanner.Margin = new Padding(8, 9, 8, 9);
        _pnlBanner.Name = "_pnlBanner";
        _pnlBanner.Size = new Size(1955, 363);
        _pnlBanner.TabIndex = 3;
        // 
        // _lblVersion
        // 
        _lblVersion.AutoSize = true;
        _lblVersion.BackColor = Color.Transparent;
        _lblVersion.ForeColor = Color.White;
        _lblVersion.Location = new Point(8, 300);
        _lblVersion.Margin = new Padding(8, 0, 8, 0);
        _lblVersion.Name = "_lblVersion";
        _lblVersion.Size = new Size(188, 41);
        _lblVersion.TabIndex = 0;
        _lblVersion.Text = "V.271217003";
        // 
        // _pnlButtons
        // 
        _pnlButtons.BackColor = Color.FromArgb(238, 240, 244);
        _pnlButtons.Controls.Add(_btnShowDatabases);
        _pnlButtons.Controls.Add(_btnApplay);
        _pnlButtons.Controls.Add(_btnShowConfirmation);
        _pnlButtons.Controls.Add(_btnMaintenance);
        _pnlButtons.Controls.Add(_btnMergeHR);
        _pnlButtons.Controls.Add(_btnMergSchema);
        _pnlButtons.Location = new Point(0, 363);
        _pnlButtons.Margin = new Padding(8, 9, 8, 9);
        _pnlButtons.Name = "_pnlButtons";
        _pnlButtons.Size = new Size(1955, 101);
        _pnlButtons.TabIndex = 2;
        // 
        // _btnShowDatabases
        // 
        _btnShowDatabases.Cursor = Cursors.Hand;
        _btnShowDatabases.FlatStyle = FlatStyle.System;
        _btnShowDatabases.Location = new Point(1587, 6);
        _btnShowDatabases.Margin = new Padding(8, 9, 8, 9);
        _btnShowDatabases.Name = "_btnShowDatabases";
        _btnShowDatabases.Size = new Size(363, 88);
        _btnShowDatabases.TabIndex = 0;
        _btnShowDatabases.Text = "عرض قواعد البيانات";
        _btnShowDatabases.Click += _btnShowDatabases_Click;
        // 
        // _btnApplay
        // 
        _btnApplay.Cursor = Cursors.Hand;
        _btnApplay.FlatStyle = FlatStyle.System;
        _btnApplay.Location = new Point(1303, 6);
        _btnApplay.Margin = new Padding(8, 9, 8, 9);
        _btnApplay.Name = "_btnApplay";
        _btnApplay.Size = new Size(278, 88);
        _btnApplay.TabIndex = 1;
        _btnApplay.Text = "تطبيق النقل";
        _btnApplay.Click += _btnApplay_Click;
        // 
        // _btnShowConfirmation
        // 
        _btnShowConfirmation.Cursor = Cursors.Hand;
        _btnShowConfirmation.FlatStyle = FlatStyle.System;
        _btnShowConfirmation.Location = new Point(1020, 6);
        _btnShowConfirmation.Margin = new Padding(8, 9, 8, 9);
        _btnShowConfirmation.Name = "_btnShowConfirmation";
        _btnShowConfirmation.Size = new Size(278, 88);
        _btnShowConfirmation.TabIndex = 2;
        _btnShowConfirmation.Text = "مطابقة الأرصدة";
        _btnShowConfirmation.Click += _btnShowConfirmation_Click;
        // 
        // _btnMaintenance
        // 
        _btnMaintenance.Cursor = Cursors.Hand;
        _btnMaintenance.FlatStyle = FlatStyle.System;
        _btnMaintenance.Location = new Point(674, 6);
        _btnMaintenance.Margin = new Padding(8, 9, 8, 9);
        _btnMaintenance.Name = "_btnMaintenance";
        _btnMaintenance.Size = new Size(340, 88);
        _btnMaintenance.TabIndex = 3;
        _btnMaintenance.Text = "صيانة قاعدة البيانات";
        _btnMaintenance.Click += _btnMaintenance_Click;
        // 
        // _btnMergeHR
        // 
        _btnMergeHR.Cursor = Cursors.Hand;
        _btnMergeHR.FlatStyle = FlatStyle.System;
        _btnMergeHR.Location = new Point(346, 6);
        _btnMergeHR.Margin = new Padding(8, 9, 8, 9);
        _btnMergeHR.Name = "_btnMergeHR";
        _btnMergeHR.Size = new Size(323, 88);
        _btnMergeHR.TabIndex = 4;
        _btnMergeHR.Text = "دمج نظام الموارد";
        _btnMergeHR.Click += _btnMergeHR_Click;
        // 
        // _btnMergSchema
        // 
        _btnMergSchema.Cursor = Cursors.Hand;
        _btnMergSchema.FlatStyle = FlatStyle.System;
        _btnMergSchema.Location = new Point(6, 6);
        _btnMergSchema.Margin = new Padding(8, 9, 8, 9);
        _btnMergSchema.Name = "_btnMergSchema";
        _btnMergSchema.Size = new Size(334, 88);
        _btnMergSchema.TabIndex = 5;
        _btnMergSchema.Text = "دمج النظام المحاسبي";
        _btnMergSchema.Click += _btnMergSchema_Click;
        // 
        // _pnlServer
        // 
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
        _pnlServer.Location = new Point(0, 464);
        _pnlServer.Margin = new Padding(8, 9, 8, 9);
        _pnlServer.Name = "_pnlServer";
        _pnlServer.Size = new Size(1955, 262);
        _pnlServer.TabIndex = 1;
        // 
        // _lblServer
        // 
        _lblServer.AutoSize = true;
        _lblServer.BackColor = Color.Transparent;
        _lblServer.Location = new Point(1479, 38);
        _lblServer.Margin = new Padding(8, 0, 8, 0);
        _lblServer.Name = "_lblServer";
        _lblServer.RightToLeft = RightToLeft.Yes;
        _lblServer.Size = new Size(164, 41);
        _lblServer.TabIndex = 0;
        _lblServer.Text = "اسم المخدم";
        // 
        // _cmbServers
        // 
        _cmbServers.Location = new Point(910, 28);
        _cmbServers.Margin = new Padding(8, 9, 8, 9);
        _cmbServers.Name = "_cmbServers";
        _cmbServers.Size = new Size(554, 49);
        _cmbServers.TabIndex = 1;
        // 
        // _btnRefresh
        // 
        _btnRefresh.Cursor = Cursors.Hand;
        _btnRefresh.FlatStyle = FlatStyle.System;
        _btnRefresh.Location = new Point(816, 25);
        _btnRefresh.Margin = new Padding(8, 9, 8, 9);
        _btnRefresh.Name = "_btnRefresh";
        _btnRefresh.Size = new Size(79, 73);
        _btnRefresh.TabIndex = 2;
        _btnRefresh.Text = "...";
        _btnRefresh.Click += _btnRefresh_Click;
        // 
        // _lblUser
        // 
        _lblUser.AutoSize = true;
        _lblUser.BackColor = Color.Transparent;
        _lblUser.Location = new Point(1493, 139);
        _lblUser.Margin = new Padding(8, 0, 8, 0);
        _lblUser.Name = "_lblUser";
        _lblUser.RightToLeft = RightToLeft.Yes;
        _lblUser.Size = new Size(199, 41);
        _lblUser.TabIndex = 3;
        _lblUser.Text = "اسم المستخدم";
        // 
        // _txtUserName
        // 
        _txtUserName.Location = new Point(1349, 132);
        _txtUserName.Margin = new Padding(8, 9, 8, 9);
        _txtUserName.Name = "_txtUserName";
        _txtUserName.Size = new Size(123, 47);
        _txtUserName.TabIndex = 4;
        _txtUserName.Text = "sa";
        // 
        // _lblPass
        // 
        _lblPass.AutoSize = true;
        _lblPass.BackColor = Color.Transparent;
        _lblPass.Location = new Point(1128, 139);
        _lblPass.Margin = new Padding(8, 0, 8, 0);
        _lblPass.Name = "_lblPass";
        _lblPass.RightToLeft = RightToLeft.Yes;
        _lblPass.Size = new Size(158, 41);
        _lblPass.TabIndex = 5;
        _lblPass.Text = "كلمة المرور";
        // 
        // _txtPassword
        // 
        _txtPassword.Location = new Point(907, 132);
        _txtPassword.Margin = new Padding(8, 9, 8, 9);
        _txtPassword.Name = "_txtPassword";
        _txtPassword.Size = new Size(202, 47);
        _txtPassword.TabIndex = 6;
        _txtPassword.UseSystemPasswordChar = true;
        // 
        // _lblRestore
        // 
        _lblRestore.AutoSize = true;
        _lblRestore.BackColor = Color.Transparent;
        _lblRestore.Location = new Point(201, 44);
        _lblRestore.Margin = new Padding(8, 0, 8, 0);
        _lblRestore.Name = "_lblRestore";
        _lblRestore.RightToLeft = RightToLeft.Yes;
        _lblRestore.Size = new Size(439, 41);
        _lblRestore.TabIndex = 7;
        _lblRestore.Text = "مسار النسخ الإحتياطي و الإستعادة";
        // 
        // _txtRestorePath
        // 
        _txtRestorePath.Location = new Point(130, 132);
        _txtRestorePath.Margin = new Padding(8, 9, 8, 9);
        _txtRestorePath.Name = "_txtRestorePath";
        _txtRestorePath.ReadOnly = true;
        _txtRestorePath.Size = new Size(616, 47);
        _txtRestorePath.TabIndex = 8;
        // 
        // _btnRestorePath
        // 
        _btnRestorePath.Cursor = Cursors.Hand;
        _btnRestorePath.FlatStyle = FlatStyle.System;
        _btnRestorePath.Location = new Point(40, 129);
        _btnRestorePath.Margin = new Padding(8, 9, 8, 9);
        _btnRestorePath.Name = "_btnRestorePath";
        _btnRestorePath.Size = new Size(79, 73);
        _btnRestorePath.TabIndex = 9;
        _btnRestorePath.Text = "...";
        _btnRestorePath.Click += _btnRestorePath_Click;
        // 
        // _lblYear
        // 
        _lblYear.BackColor = Color.Transparent;
        _lblYear.Font = new Font("Tahoma", 11F, FontStyle.Bold);
        _lblYear.ForeColor = Color.Red;
        _lblYear.Location = new Point(23, 32);
        _lblYear.Margin = new Padding(8, 0, 8, 0);
        _lblYear.Name = "_lblYear";
        _lblYear.Size = new Size(136, 63);
        _lblYear.TabIndex = 10;
        _lblYear.Text = "2026";
        // 
        // _splitContainer
        // 
        _splitContainer.BackColor = Color.FromArgb(180, 185, 195);
        _splitContainer.IsSplitterFixed = true;
        _splitContainer.Location = new Point(0, 725);
        _splitContainer.Margin = new Padding(8, 9, 8, 9);
        _splitContainer.Name = "_splitContainer";
        // 
        // _splitContainer.Panel1
        // 
        _splitContainer.Panel1.Controls.Add(_pnlOptions);
        _splitContainer.Panel1MinSize = 406;
        // 
        // _splitContainer.Panel2
        // 
        _splitContainer.Panel2.Controls.Add(_pnlDatabasesRight);
        _splitContainer.Panel2MinSize = 280;
        _splitContainer.Size = new Size(1955, 1057);
        _splitContainer.SplitterDistance = 1150;
        _splitContainer.SplitterWidth = 11;
        _splitContainer.TabIndex = 0;
        // 
        // _pnlOptions
        // 
        _pnlOptions.BackColor = Color.White;
        _pnlOptions.Controls.Add(_lblCycle);
        _pnlOptions.Controls.Add(_dtpStartCycle);
        _pnlOptions.Controls.Add(_grpTransType);
        _pnlOptions.Controls.Add(_grpDataToTrans);
        _pnlOptions.Controls.Add(_grpTransferMode);
        _pnlOptions.Controls.Add(_chkLockAccounts);
        _pnlOptions.Controls.Add(_chkLockDatabase);
        _pnlOptions.Controls.Add(_chkTransferHr);
        _pnlOptions.Controls.Add(_chkShowConfirm);
        _pnlOptions.Controls.Add(_chkUseNewBackup);
        _pnlOptions.Controls.Add(_chkFastMoving);
        _pnlOptions.Controls.Add(_chkAssetTransfer);
        _pnlOptions.Controls.Add(_chkStoreTempSupplier);
        _pnlOptions.Controls.Add(_pnlHrAvatar);
        _pnlOptions.Controls.Add(_chkTransferAccounts);
        _pnlOptions.Dock = DockStyle.Fill;
        _pnlOptions.Location = new Point(0, 0);
        _pnlOptions.Margin = new Padding(8, 9, 8, 9);
        _pnlOptions.Name = "_pnlOptions";
        _pnlOptions.Size = new Size(1150, 1057);
        _pnlOptions.TabIndex = 0;
        // 
        // _lblCycle
        // 
        _lblCycle.AutoSize = true;
        _lblCycle.BackColor = Color.Transparent;
        _lblCycle.Location = new Point(722, 28);
        _lblCycle.Margin = new Padding(8, 0, 8, 0);
        _lblCycle.Name = "_lblCycle";
        _lblCycle.RightToLeft = RightToLeft.Yes;
        _lblCycle.Size = new Size(282, 41);
        _lblCycle.TabIndex = 0;
        _lblCycle.Text = "بداية الفترة المحاسبية";
        // 
        // _dtpStartCycle
        // 
        _dtpStartCycle.Format = DateTimePickerFormat.Short;
        _dtpStartCycle.Location = new Point(283, 22);
        _dtpStartCycle.Margin = new Padding(8, 9, 8, 9);
        _dtpStartCycle.Name = "_dtpStartCycle";
        _dtpStartCycle.Size = new Size(418, 47);
        _dtpStartCycle.TabIndex = 1;
        // 
        // _grpTransType
        // 
        _grpTransType.BackColor = Color.White;
        _grpTransType.Controls.Add(_rdiTry);
        _grpTransType.Controls.Add(_optRealWork);
        _grpTransType.Location = new Point(269, 95);
        _grpTransType.Margin = new Padding(8, 9, 8, 9);
        _grpTransType.Name = "_grpTransType";
        _grpTransType.Padding = new Padding(8, 9, 8, 9);
        _grpTransType.RightToLeft = RightToLeft.Yes;
        _grpTransType.Size = new Size(567, 151);
        _grpTransType.TabIndex = 2;
        _grpTransType.TabStop = false;
        _grpTransType.Text = "تنفيذ نقل أرصدة";
        // 
        // _rdiTry
        // 
        _rdiTry.BackColor = Color.White;
        _rdiTry.CheckAlign = ContentAlignment.MiddleRight;
        _rdiTry.Checked = true;
        _rdiTry.ForeColor = Color.Black;
        _rdiTry.Location = new Point(283, 57);
        _rdiTry.Margin = new Padding(8, 9, 8, 9);
        _rdiTry.Name = "_rdiTry";
        _rdiTry.RightToLeft = RightToLeft.Yes;
        _rdiTry.Size = new Size(241, 63);
        _rdiTry.TabIndex = 0;
        _rdiTry.TabStop = true;
        _rdiTry.Text = "تجريبي";
        _rdiTry.TextAlign = ContentAlignment.MiddleRight;
        _rdiTry.UseVisualStyleBackColor = false;
        // 
        // _optRealWork
        // 
        _optRealWork.BackColor = Color.White;
        _optRealWork.CheckAlign = ContentAlignment.MiddleRight;
        _optRealWork.ForeColor = Color.Black;
        _optRealWork.Location = new Point(28, 57);
        _optRealWork.Margin = new Padding(8, 9, 8, 9);
        _optRealWork.Name = "_optRealWork";
        _optRealWork.RightToLeft = RightToLeft.Yes;
        _optRealWork.Size = new Size(227, 63);
        _optRealWork.TabIndex = 1;
        _optRealWork.Text = "حقيقي";
        _optRealWork.TextAlign = ContentAlignment.MiddleRight;
        _optRealWork.UseVisualStyleBackColor = false;
        // 
        // _grpDataToTrans
        // 
        _grpDataToTrans.BackColor = Color.White;
        _grpDataToTrans.Controls.Add(_rdiIndexDataOnly);
        _grpDataToTrans.Controls.Add(_rdiAllData);
        _grpDataToTrans.Location = new Point(581, 259);
        _grpDataToTrans.Margin = new Padding(8, 9, 8, 9);
        _grpDataToTrans.Name = "_grpDataToTrans";
        _grpDataToTrans.Padding = new Padding(8, 9, 8, 9);
        _grpDataToTrans.RightToLeft = RightToLeft.Yes;
        _grpDataToTrans.Size = new Size(538, 196);
        _grpDataToTrans.TabIndex = 3;
        _grpDataToTrans.TabStop = false;
        _grpDataToTrans.Text = "نقــل:";
        // 
        // _rdiIndexDataOnly
        // 
        _rdiIndexDataOnly.BackColor = Color.White;
        _rdiIndexDataOnly.CheckAlign = ContentAlignment.MiddleRight;
        _rdiIndexDataOnly.ForeColor = Color.Black;
        _rdiIndexDataOnly.Location = new Point(28, 50);
        _rdiIndexDataOnly.Margin = new Padding(8, 9, 8, 9);
        _rdiIndexDataOnly.Name = "_rdiIndexDataOnly";
        _rdiIndexDataOnly.RightToLeft = RightToLeft.Yes;
        _rdiIndexDataOnly.Size = new Size(468, 57);
        _rdiIndexDataOnly.TabIndex = 0;
        _rdiIndexDataOnly.Text = "الأدلة فقط";
        _rdiIndexDataOnly.TextAlign = ContentAlignment.MiddleRight;
        _rdiIndexDataOnly.UseVisualStyleBackColor = false;
        // 
        // _rdiAllData
        // 
        _rdiAllData.BackColor = Color.White;
        _rdiAllData.CheckAlign = ContentAlignment.MiddleRight;
        _rdiAllData.Checked = true;
        _rdiAllData.ForeColor = Color.Black;
        _rdiAllData.Location = new Point(28, 114);
        _rdiAllData.Margin = new Padding(8, 9, 8, 9);
        _rdiAllData.Name = "_rdiAllData";
        _rdiAllData.RightToLeft = RightToLeft.Yes;
        _rdiAllData.Size = new Size(468, 57);
        _rdiAllData.TabIndex = 1;
        _rdiAllData.TabStop = true;
        _rdiAllData.Text = "الأدلة مع الأرصدة";
        _rdiAllData.TextAlign = ContentAlignment.MiddleRight;
        _rdiAllData.UseVisualStyleBackColor = false;
        // 
        // _grpTransferMode
        // 
        _grpTransferMode.BackColor = Color.White;
        _grpTransferMode.Controls.Add(_rdbFromDbAndNewDb);
        _grpTransferMode.Controls.Add(_rdbMoveDbToDb);
        _grpTransferMode.Location = new Point(23, 259);
        _grpTransferMode.Margin = new Padding(8, 9, 8, 9);
        _grpTransferMode.Name = "_grpTransferMode";
        _grpTransferMode.Padding = new Padding(8, 9, 8, 9);
        _grpTransferMode.RightToLeft = RightToLeft.Yes;
        _grpTransferMode.Size = new Size(544, 196);
        _grpTransferMode.TabIndex = 4;
        _grpTransferMode.TabStop = false;
        _grpTransferMode.Text = "طريقة النقــل:";
        // 
        // _rdbFromDbAndNewDb
        // 
        _rdbFromDbAndNewDb.BackColor = Color.White;
        _rdbFromDbAndNewDb.CheckAlign = ContentAlignment.MiddleRight;
        _rdbFromDbAndNewDb.Checked = true;
        _rdbFromDbAndNewDb.ForeColor = Color.Black;
        _rdbFromDbAndNewDb.Location = new Point(17, 50);
        _rdbFromDbAndNewDb.Margin = new Padding(8, 9, 8, 9);
        _rdbFromDbAndNewDb.Name = "_rdbFromDbAndNewDb";
        _rdbFromDbAndNewDb.RightToLeft = RightToLeft.Yes;
        _rdbFromDbAndNewDb.Size = new Size(499, 57);
        _rdbFromDbAndNewDb.TabIndex = 0;
        _rdbFromDbAndNewDb.TabStop = true;
        _rdbFromDbAndNewDb.Text = "نقل مع فتح قاعدة بيانات جديدة";
        _rdbFromDbAndNewDb.TextAlign = ContentAlignment.MiddleRight;
        _rdbFromDbAndNewDb.UseVisualStyleBackColor = false;
        _rdbFromDbAndNewDb.CheckedChanged += _rdbFromDbAndNewDb_CheckedChanged;
        // 
        // _rdbMoveDbToDb
        // 
        _rdbMoveDbToDb.BackColor = Color.White;
        _rdbMoveDbToDb.CheckAlign = ContentAlignment.MiddleRight;
        _rdbMoveDbToDb.ForeColor = Color.Black;
        _rdbMoveDbToDb.Location = new Point(17, 114);
        _rdbMoveDbToDb.Margin = new Padding(8, 9, 8, 9);
        _rdbMoveDbToDb.Name = "_rdbMoveDbToDb";
        _rdbMoveDbToDb.RightToLeft = RightToLeft.Yes;
        _rdbMoveDbToDb.Size = new Size(499, 57);
        _rdbMoveDbToDb.TabIndex = 1;
        _rdbMoveDbToDb.Text = "نقل من القاعدة المصدر الى الهدف";
        _rdbMoveDbToDb.TextAlign = ContentAlignment.MiddleRight;
        _rdbMoveDbToDb.UseVisualStyleBackColor = false;
        _rdbMoveDbToDb.CheckedChanged += _rdbMoveDbToDb_CheckedChanged;
        // 
        // _chkLockAccounts
        // 
        _chkLockAccounts.BackColor = Color.Transparent;
        _chkLockAccounts.CheckAlign = ContentAlignment.MiddleRight;
        _chkLockAccounts.Checked = true;
        _chkLockAccounts.CheckState = CheckState.Checked;
        _chkLockAccounts.Location = new Point(269, 473);
        _chkLockAccounts.Margin = new Padding(8, 9, 8, 9);
        _chkLockAccounts.Name = "_chkLockAccounts";
        _chkLockAccounts.RightToLeft = RightToLeft.Yes;
        _chkLockAccounts.Size = new Size(836, 60);
        _chkLockAccounts.TabIndex = 5;
        _chkLockAccounts.Text = "إقفال المصروفات والإيرادات قبل نقل الأرصدة";
        _chkLockAccounts.TextAlign = ContentAlignment.MiddleRight;
        _chkLockAccounts.UseVisualStyleBackColor = false;
        // 
        // _chkLockDatabase
        // 
        _chkLockDatabase.BackColor = Color.Transparent;
        _chkLockDatabase.CheckAlign = ContentAlignment.MiddleRight;
        _chkLockDatabase.Location = new Point(269, 542);
        _chkLockDatabase.Margin = new Padding(8, 9, 8, 9);
        _chkLockDatabase.Name = "_chkLockDatabase";
        _chkLockDatabase.RightToLeft = RightToLeft.Yes;
        _chkLockDatabase.Size = new Size(836, 60);
        _chkLockDatabase.TabIndex = 6;
        _chkLockDatabase.Text = "للقراءة فقط (عدم السماح بتعديل الملف المصدر)";
        _chkLockDatabase.TextAlign = ContentAlignment.MiddleRight;
        _chkLockDatabase.UseVisualStyleBackColor = false;
        // 
        // _chkTransferHr
        // 
        _chkTransferHr.BackColor = Color.Transparent;
        _chkTransferHr.CheckAlign = ContentAlignment.MiddleRight;
        _chkTransferHr.Checked = true;
        _chkTransferHr.CheckState = CheckState.Checked;
        _chkTransferHr.Location = new Point(269, 820);
        _chkTransferHr.Margin = new Padding(8, 9, 8, 9);
        _chkTransferHr.Name = "_chkTransferHr";
        _chkTransferHr.RightToLeft = RightToLeft.Yes;
        _chkTransferHr.Size = new Size(836, 60);
        _chkTransferHr.TabIndex = 7;
        _chkTransferHr.Text = "نقل أرصدة إجازات الموارد البشرية";
        _chkTransferHr.TextAlign = ContentAlignment.MiddleRight;
        _chkTransferHr.UseVisualStyleBackColor = false;
        // 
        // _chkShowConfirm
        // 
        _chkShowConfirm.BackColor = Color.Transparent;
        _chkShowConfirm.CheckAlign = ContentAlignment.MiddleRight;
        _chkShowConfirm.Checked = true;
        _chkShowConfirm.CheckState = CheckState.Checked;
        _chkShowConfirm.Location = new Point(269, 612);
        _chkShowConfirm.Margin = new Padding(8, 9, 8, 9);
        _chkShowConfirm.Name = "_chkShowConfirm";
        _chkShowConfirm.RightToLeft = RightToLeft.Yes;
        _chkShowConfirm.Size = new Size(836, 60);
        _chkShowConfirm.TabIndex = 8;
        _chkShowConfirm.Text = "عرض مطابقة الأرصدة بعد النقل";
        _chkShowConfirm.TextAlign = ContentAlignment.MiddleRight;
        _chkShowConfirm.UseVisualStyleBackColor = false;
        // 
        // _chkUseNewBackup
        // 
        _chkUseNewBackup.BackColor = Color.Transparent;
        _chkUseNewBackup.CheckAlign = ContentAlignment.MiddleRight;
        _chkUseNewBackup.Location = new Point(269, 681);
        _chkUseNewBackup.Margin = new Padding(8, 9, 8, 9);
        _chkUseNewBackup.Name = "_chkUseNewBackup";
        _chkUseNewBackup.RightToLeft = RightToLeft.Yes;
        _chkUseNewBackup.Size = new Size(836, 60);
        _chkUseNewBackup.TabIndex = 9;
        _chkUseNewBackup.Text = "استخدام نسخ احتياطي بديل (Backup / Restore)";
        _chkUseNewBackup.TextAlign = ContentAlignment.MiddleRight;
        _chkUseNewBackup.UseVisualStyleBackColor = false;
        // 
        // _chkFastMoving
        // 
        _chkFastMoving.BackColor = Color.Transparent;
        _chkFastMoving.CheckAlign = ContentAlignment.MiddleRight;
        _chkFastMoving.Location = new Point(269, 751);
        _chkFastMoving.Margin = new Padding(8, 9, 8, 9);
        _chkFastMoving.Name = "_chkFastMoving";
        _chkFastMoving.RightToLeft = RightToLeft.Yes;
        _chkFastMoving.Size = new Size(836, 60);
        _chkFastMoving.TabIndex = 10;
        _chkFastMoving.Text = "تسريع عملية نقل الارصدة";
        _chkFastMoving.TextAlign = ContentAlignment.MiddleRight;
        _chkFastMoving.UseVisualStyleBackColor = false;
        // 
        // _chkAssetTransfer
        // 
        _chkAssetTransfer.BackColor = Color.Transparent;
        _chkAssetTransfer.CheckAlign = ContentAlignment.MiddleRight;
        _chkAssetTransfer.Location = new Point(23, 132);
        _chkAssetTransfer.Margin = new Padding(8, 9, 8, 9);
        _chkAssetTransfer.Name = "_chkAssetTransfer";
        _chkAssetTransfer.RightToLeft = RightToLeft.Yes;
        _chkAssetTransfer.Size = new Size(232, 63);
        _chkAssetTransfer.TabIndex = 11;
        _chkAssetTransfer.Text = "نقل الاصول";
        _chkAssetTransfer.TextAlign = ContentAlignment.MiddleRight;
        _chkAssetTransfer.UseVisualStyleBackColor = false;
        // 
        // _chkStoreTempSupplier
        // 
        _chkStoreTempSupplier.BackColor = Color.Transparent;
        _chkStoreTempSupplier.CheckAlign = ContentAlignment.MiddleRight;
        _chkStoreTempSupplier.Location = new Point(269, 889);
        _chkStoreTempSupplier.Margin = new Padding(8, 9, 8, 9);
        _chkStoreTempSupplier.Name = "_chkStoreTempSupplier";
        _chkStoreTempSupplier.RightToLeft = RightToLeft.Yes;
        _chkStoreTempSupplier.Size = new Size(836, 60);
        _chkStoreTempSupplier.TabIndex = 12;
        _chkStoreTempSupplier.Text = "الاعتماد على مورد مؤقت في حالة عدم تطابق المخزون";
        _chkStoreTempSupplier.TextAlign = ContentAlignment.MiddleRight;
        _chkStoreTempSupplier.UseVisualStyleBackColor = false;
        // 
        // _pnlHrAvatar
        // 
        _pnlHrAvatar.BackColor = Color.Transparent;
        _pnlHrAvatar.BackgroundImageLayout = ImageLayout.Stretch;
        _pnlHrAvatar.Location = new Point(28, 505);
        _pnlHrAvatar.Margin = new Padding(8, 9, 8, 9);
        _pnlHrAvatar.Name = "_pnlHrAvatar";
        _pnlHrAvatar.Size = new Size(221, 246);
        _pnlHrAvatar.TabIndex = 13;
        // 
        // _chkTransferAccounts
        // 
        _chkTransferAccounts.BackColor = Color.FromArgb(50, 205, 50);
        _chkTransferAccounts.CheckAlign = ContentAlignment.MiddleRight;
        _chkTransferAccounts.ForeColor = Color.White;
        _chkTransferAccounts.Location = new Point(269, 962);
        _chkTransferAccounts.Margin = new Padding(8, 9, 8, 9);
        _chkTransferAccounts.Name = "_chkTransferAccounts";
        _chkTransferAccounts.RightToLeft = RightToLeft.Yes;
        _chkTransferAccounts.Size = new Size(836, 76);
        _chkTransferAccounts.TabIndex = 14;
        _chkTransferAccounts.Text = "نقل الدليل المحاسبي";
        _chkTransferAccounts.TextAlign = ContentAlignment.MiddleCenter;
        _chkTransferAccounts.UseVisualStyleBackColor = false;
        // 
        // _pnlDatabasesRight
        // 
        _pnlDatabasesRight.Controls.Add(_lblSrcDbTitle);
        _pnlDatabasesRight.Controls.Add(_lstDatabasesSource);
        _pnlDatabasesRight.Controls.Add(_lblTgtDbTitle);
        _pnlDatabasesRight.Controls.Add(_lstDatabasesTarget);
        _pnlDatabasesRight.Controls.Add(_pnlTargetNewDb);
        _pnlDatabasesRight.Dock = DockStyle.Fill;
        _pnlDatabasesRight.Location = new Point(0, 0);
        _pnlDatabasesRight.Margin = new Padding(8, 9, 8, 9);
        _pnlDatabasesRight.Name = "_pnlDatabasesRight";
        _pnlDatabasesRight.Size = new Size(794, 1057);
        _pnlDatabasesRight.TabIndex = 0;
        // 
        // _lblSrcDbTitle
        // 
        _lblSrcDbTitle.AutoSize = true;
        _lblSrcDbTitle.BackColor = Color.Transparent;
        _lblSrcDbTitle.Location = new Point(23, 19);
        _lblSrcDbTitle.Margin = new Padding(8, 0, 8, 0);
        _lblSrcDbTitle.Name = "_lblSrcDbTitle";
        _lblSrcDbTitle.RightToLeft = RightToLeft.Yes;
        _lblSrcDbTitle.Size = new Size(291, 41);
        _lblSrcDbTitle.TabIndex = 0;
        _lblSrcDbTitle.Text = "قواعد البيانات المصدر";
        // 
        // _lstDatabasesSource
        // 
        _lstDatabasesSource.BorderStyle = BorderStyle.FixedSingle;
        _lstDatabasesSource.IntegralHeight = false;
        _lstDatabasesSource.ItemHeight = 41;
        _lstDatabasesSource.Location = new Point(11, 82);
        _lstDatabasesSource.Margin = new Padding(8, 9, 8, 9);
        _lstDatabasesSource.Name = "_lstDatabasesSource";
        _lstDatabasesSource.Size = new Size(767, 418);
        _lstDatabasesSource.TabIndex = 1;
        _lstDatabasesSource.SelectedIndexChanged += _lstDatabasesSource_SelectedIndexChanged;
        // 
        // _lblTgtDbTitle
        // 
        _lblTgtDbTitle.AutoSize = true;
        _lblTgtDbTitle.BackColor = Color.Transparent;
        _lblTgtDbTitle.Location = new Point(23, 524);
        _lblTgtDbTitle.Margin = new Padding(8, 0, 8, 0);
        _lblTgtDbTitle.Name = "_lblTgtDbTitle";
        _lblTgtDbTitle.RightToLeft = RightToLeft.Yes;
        _lblTgtDbTitle.Size = new Size(275, 41);
        _lblTgtDbTitle.TabIndex = 2;
        _lblTgtDbTitle.Text = "قواعد البيانات الهدف";
        // 
        // _lstDatabasesTarget
        // 
        _lstDatabasesTarget.BorderStyle = BorderStyle.FixedSingle;
        _lstDatabasesTarget.IntegralHeight = false;
        _lstDatabasesTarget.ItemHeight = 41;
        _lstDatabasesTarget.Location = new Point(11, 587);
        _lstDatabasesTarget.Margin = new Padding(8, 9, 8, 9);
        _lstDatabasesTarget.Name = "_lstDatabasesTarget";
        _lstDatabasesTarget.Size = new Size(767, 444);
        _lstDatabasesTarget.TabIndex = 3;
        _lstDatabasesTarget.Visible = false;
        // 
        // _pnlTargetNewDb
        // 
        _pnlTargetNewDb.Controls.Add(_lblTargetNewDbTitle);
        _pnlTargetNewDb.Controls.Add(_txtTargetNewDb);
        _pnlTargetNewDb.Controls.Add(_lblTargetNewDbHint);
        _pnlTargetNewDb.Location = new Point(11, 587);
        _pnlTargetNewDb.Margin = new Padding(8, 9, 8, 9);
        _pnlTargetNewDb.Name = "_pnlTargetNewDb";
        _pnlTargetNewDb.Size = new Size(771, 448);
        _pnlTargetNewDb.TabIndex = 4;
        // 
        // _lblTargetNewDbTitle
        // 
        _lblTargetNewDbTitle.AutoSize = true;
        _lblTargetNewDbTitle.BackColor = Color.Transparent;
        _lblTargetNewDbTitle.ForeColor = Color.FromArgb(20, 30, 45);
        _lblTargetNewDbTitle.Location = new Point(23, 25);
        _lblTargetNewDbTitle.Margin = new Padding(8, 0, 8, 0);
        _lblTargetNewDbTitle.Name = "_lblTargetNewDbTitle";
        _lblTargetNewDbTitle.RightToLeft = RightToLeft.Yes;
        _lblTargetNewDbTitle.Size = new Size(354, 41);
        _lblTargetNewDbTitle.TabIndex = 0;
        _lblTargetNewDbTitle.Text = "اسم قاعدة البيانات الجديدة:";
        // 
        // _txtTargetNewDb
        // 
        _txtTargetNewDb.Location = new Point(23, 95);
        _txtTargetNewDb.Margin = new Padding(8, 9, 8, 9);
        _txtTargetNewDb.Name = "_txtTargetNewDb";
        _txtTargetNewDb.Size = new Size(712, 47);
        _txtTargetNewDb.TabIndex = 1;
        // 
        // _lblTargetNewDbHint
        // 
        _lblTargetNewDbHint.BackColor = Color.Transparent;
        _lblTargetNewDbHint.ForeColor = Color.FromArgb(100, 110, 125);
        _lblTargetNewDbHint.Location = new Point(23, 183);
        _lblTargetNewDbHint.Margin = new Padding(8, 0, 8, 0);
        _lblTargetNewDbHint.Name = "_lblTargetNewDbHint";
        _lblTargetNewDbHint.RightToLeft = RightToLeft.Yes;
        _lblTargetNewDbHint.Size = new Size(720, 173);
        _lblTargetNewDbHint.TabIndex = 2;
        _lblTargetNewDbHint.Text = "سيتم إنشاء قاعدة البيانات تلقائياً ونقل الهيكل والجداول والأرصدة إليها.";
        // 
        // _pnlProgress
        // 
        _pnlProgress.BackColor = Color.FromArgb(244, 246, 250);
        _pnlProgress.Controls.Add(_lblStatues);
        _pnlProgress.Controls.Add(_lblValue);
        _pnlProgress.Controls.Add(_progressBar);
        _pnlProgress.Location = new Point(0, 1782);
        _pnlProgress.Margin = new Padding(8, 9, 8, 9);
        _pnlProgress.Name = "_pnlProgress";
        _pnlProgress.Size = new Size(1955, 208);
        _pnlProgress.TabIndex = 4;
        // 
        // _lblStatues
        // 
        _lblStatues.BackColor = Color.Transparent;
        _lblStatues.ForeColor = Color.Black;
        _lblStatues.Location = new Point(23, 19);
        _lblStatues.Margin = new Padding(8, 0, 8, 0);
        _lblStatues.Name = "_lblStatues";
        _lblStatues.RightToLeft = RightToLeft.Yes;
        _lblStatues.Size = new Size(1910, 50);
        _lblStatues.TabIndex = 0;
        _lblStatues.Text = "...";
        // 
        // _lblValue
        // 
        _lblValue.BackColor = Color.Transparent;
        _lblValue.ForeColor = Color.ForestGreen;
        _lblValue.Location = new Point(23, 76);
        _lblValue.Margin = new Padding(8, 0, 8, 0);
        _lblValue.Name = "_lblValue";
        _lblValue.RightToLeft = RightToLeft.Yes;
        _lblValue.Size = new Size(1910, 50);
        _lblValue.TabIndex = 1;
        _lblValue.Text = "...";
        // 
        // _progressBar
        // 
        _progressBar.Location = new Point(23, 139);
        _progressBar.Margin = new Padding(8, 9, 8, 9);
        _progressBar.Name = "_progressBar";
        _progressBar.Size = new Size(1910, 50);
        _progressBar.TabIndex = 2;
        // 
        // _pnlFooter
        // 
        _pnlFooter.BackColor = Color.FromArgb(228, 230, 236);
        _pnlFooter.Controls.Add(_btnToggleLog);
        _pnlFooter.Controls.Add(_btnCancel);
        _pnlFooter.Location = new Point(0, 1990);
        _pnlFooter.Margin = new Padding(8, 9, 8, 9);
        _pnlFooter.Name = "_pnlFooter";
        _pnlFooter.Size = new Size(1955, 88);
        _pnlFooter.TabIndex = 5;
        // 
        // _btnToggleLog
        // 
        _btnToggleLog.Cursor = Cursors.Hand;
        _btnToggleLog.FlatStyle = FlatStyle.System;
        _btnToggleLog.Location = new Point(1615, 6);
        _btnToggleLog.Margin = new Padding(8, 9, 8, 9);
        _btnToggleLog.Name = "_btnToggleLog";
        _btnToggleLog.Size = new Size(326, 76);
        _btnToggleLog.TabIndex = 0;
        _btnToggleLog.Text = "سجل التفاصيل ▲";
        _btnToggleLog.Click += _btnToggleLog_Click;
        // 
        // _btnCancel
        // 
        _btnCancel.Cursor = Cursors.Hand;
        _btnCancel.FlatStyle = FlatStyle.System;
        _btnCancel.Location = new Point(1303, 6);
        _btnCancel.Margin = new Padding(8, 9, 8, 9);
        _btnCancel.Name = "_btnCancel";
        _btnCancel.Size = new Size(283, 76);
        _btnCancel.TabIndex = 1;
        _btnCancel.Text = "إلغاء العملية";
        _btnCancel.Click += _btnCancel_Click;
        // 
        // _pnlLogDrawer
        // 
        _pnlLogDrawer.BackColor = Color.White;
        _pnlLogDrawer.Controls.Add(_pnlLogHeader);
        _pnlLogDrawer.Controls.Add(_rtbLog);
        _pnlLogDrawer.Location = new Point(0, 2082);
        _pnlLogDrawer.Margin = new Padding(8, 9, 8, 9);
        _pnlLogDrawer.Name = "_pnlLogDrawer";
        _pnlLogDrawer.Size = new Size(1955, 442);
        _pnlLogDrawer.TabIndex = 6;
        _pnlLogDrawer.Visible = false;
        // 
        // _pnlLogHeader
        // 
        _pnlLogHeader.BackColor = Color.FromArgb(238, 240, 244);
        _pnlLogHeader.Controls.Add(_lblLogTitle);
        _pnlLogHeader.Controls.Add(_btnSaveLog);
        _pnlLogHeader.Controls.Add(_btnClearLog);
        _pnlLogHeader.Location = new Point(0, 0);
        _pnlLogHeader.Margin = new Padding(8, 9, 8, 9);
        _pnlLogHeader.Name = "_pnlLogHeader";
        _pnlLogHeader.Size = new Size(1955, 76);
        _pnlLogHeader.TabIndex = 0;
        // 
        // _lblLogTitle
        // 
        _lblLogTitle.AutoSize = true;
        _lblLogTitle.Location = new Point(17, 13);
        _lblLogTitle.Margin = new Padding(8, 0, 8, 0);
        _lblLogTitle.Name = "_lblLogTitle";
        _lblLogTitle.Size = new Size(332, 41);
        _lblLogTitle.TabIndex = 0;
        _lblLogTitle.Text = "سجل العمليات التفصيلي:";
        // 
        // _btnSaveLog
        // 
        _btnSaveLog.Cursor = Cursors.Hand;
        _btnSaveLog.FlatStyle = FlatStyle.System;
        _btnSaveLog.Location = new Point(1417, 6);
        _btnSaveLog.Margin = new Padding(8, 9, 8, 9);
        _btnSaveLog.Name = "_btnSaveLog";
        _btnSaveLog.Size = new Size(227, 63);
        _btnSaveLog.TabIndex = 1;
        _btnSaveLog.Text = "حفظ السجل";
        _btnSaveLog.Click += _btnSaveLog_Click;
        // 
        // _btnClearLog
        // 
        _btnClearLog.Cursor = Cursors.Hand;
        _btnClearLog.FlatStyle = FlatStyle.System;
        _btnClearLog.Location = new Point(1658, 6);
        _btnClearLog.Margin = new Padding(8, 9, 8, 9);
        _btnClearLog.Name = "_btnClearLog";
        _btnClearLog.Size = new Size(142, 63);
        _btnClearLog.TabIndex = 2;
        _btnClearLog.Text = "مسح";
        _btnClearLog.Click += _btnClearLog_Click;
        // 
        // _rtbLog
        // 
        _rtbLog.BackColor = Color.FromArgb(250, 252, 255);
        _rtbLog.BorderStyle = BorderStyle.None;
        _rtbLog.Font = new Font("Consolas", 8.25F);
        _rtbLog.Location = new Point(0, 76);
        _rtbLog.Margin = new Padding(8, 9, 8, 9);
        _rtbLog.Name = "_rtbLog";
        _rtbLog.ReadOnly = true;
        _rtbLog.Size = new Size(1955, 366);
        _rtbLog.TabIndex = 1;
        _rtbLog.Text = "";
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(17F, 41F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = SystemColors.Control;
        ClientSize = new Size(1955, 2082);
        Controls.Add(_splitContainer);
        Controls.Add(_pnlServer);
        Controls.Add(_pnlButtons);
        Controls.Add(_pnlBanner);
        Controls.Add(_pnlProgress);
        Controls.Add(_pnlFooter);
        Controls.Add(_pnlLogDrawer);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        Margin = new Padding(8, 9, 8, 9);
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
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

    private System.Windows.Forms.Panel _pnlBanner;
    private System.Windows.Forms.Label _lblVersion;
    private System.Windows.Forms.Panel _pnlButtons;
    private System.Windows.Forms.Button _btnShowDatabases;
    private System.Windows.Forms.Button _btnApplay;
    private System.Windows.Forms.Button _btnShowConfirmation;
    private System.Windows.Forms.Button _btnMaintenance;
    private System.Windows.Forms.Button _btnMergeHR;
    private System.Windows.Forms.Button _btnMergSchema;
    private System.Windows.Forms.Panel _pnlServer;
    private System.Windows.Forms.Label _lblServer;
    private System.Windows.Forms.ComboBox _cmbServers;
    private System.Windows.Forms.Button _btnRefresh;
    private System.Windows.Forms.Label _lblUser;
    private System.Windows.Forms.TextBox _txtUserName;
    private System.Windows.Forms.Label _lblPass;
    private System.Windows.Forms.TextBox _txtPassword;
    private System.Windows.Forms.Label _lblRestore;
    private System.Windows.Forms.TextBox _txtRestorePath;
    private System.Windows.Forms.Button _btnRestorePath;
    private System.Windows.Forms.Label _lblYear;
    private System.Windows.Forms.SplitContainer _splitContainer;
    private System.Windows.Forms.Panel _pnlOptions;
    private System.Windows.Forms.Label _lblCycle;
    private System.Windows.Forms.DateTimePicker _dtpStartCycle;
    private System.Windows.Forms.GroupBox _grpTransType;
    private System.Windows.Forms.RadioButton _rdiTry;
    private System.Windows.Forms.RadioButton _optRealWork;
    private System.Windows.Forms.GroupBox _grpDataToTrans;
    private System.Windows.Forms.RadioButton _rdiIndexDataOnly;
    private System.Windows.Forms.RadioButton _rdiAllData;
    private System.Windows.Forms.GroupBox _grpTransferMode;
    private System.Windows.Forms.RadioButton _rdbFromDbAndNewDb;
    private System.Windows.Forms.RadioButton _rdbMoveDbToDb;
    private System.Windows.Forms.CheckBox _chkLockAccounts;
    private System.Windows.Forms.CheckBox _chkLockDatabase;
    private System.Windows.Forms.CheckBox _chkTransferHr;
    private System.Windows.Forms.CheckBox _chkShowConfirm;
    private System.Windows.Forms.CheckBox _chkUseNewBackup;
    private System.Windows.Forms.CheckBox _chkFastMoving;
    private System.Windows.Forms.CheckBox _chkAssetTransfer;
    private System.Windows.Forms.CheckBox _chkStoreTempSupplier;
    private System.Windows.Forms.Panel _pnlHrAvatar;
    private System.Windows.Forms.CheckBox _chkTransferAccounts;
    private System.Windows.Forms.Panel _pnlDatabasesRight;
    private System.Windows.Forms.Label _lblSrcDbTitle;
    private System.Windows.Forms.ListBox _lstDatabasesSource;
    private System.Windows.Forms.Label _lblTgtDbTitle;
    private System.Windows.Forms.ListBox _lstDatabasesTarget;
    private System.Windows.Forms.Panel _pnlTargetNewDb;
    private System.Windows.Forms.Label _lblTargetNewDbTitle;
    private System.Windows.Forms.TextBox _txtTargetNewDb;
    private System.Windows.Forms.Label _lblTargetNewDbHint;
    private System.Windows.Forms.Panel _pnlProgress;
    private System.Windows.Forms.Label _lblStatues;
    private System.Windows.Forms.Label _lblValue;
    private System.Windows.Forms.ProgressBar _progressBar;
    private System.Windows.Forms.Panel _pnlFooter;
    private System.Windows.Forms.Button _btnToggleLog;
    private System.Windows.Forms.Button _btnCancel;
    private System.Windows.Forms.Panel _pnlLogDrawer;
    private System.Windows.Forms.RichTextBox _rtbLog;
    private System.Windows.Forms.Panel _pnlLogHeader;
    private System.Windows.Forms.Label _lblLogTitle;
    private System.Windows.Forms.Button _btnSaveLog;
    private System.Windows.Forms.Button _btnClearLog;
}
