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
        _rtbLog = new System.Windows.Forms.RichTextBox();
        _pnlLogHeader = new System.Windows.Forms.Panel();
        _lblLogTitle = new System.Windows.Forms.Label();
        _btnSaveLog = new System.Windows.Forms.Button();
        _btnClearLog = new System.Windows.Forms.Button();

        ((System.ComponentModel.ISupportInitialize)_splitContainer).BeginInit();
        _splitContainer.Panel1.SuspendLayout();
        _splitContainer.Panel2.SuspendLayout();
        _splitContainer.SuspendLayout();
        _pnlBanner.SuspendLayout();
        _pnlButtons.SuspendLayout();
        _pnlServer.SuspendLayout();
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

        // _pnlBanner
        _pnlBanner.Location = new System.Drawing.Point(0, 0);
        _pnlBanner.Size = new System.Drawing.Size(690, 115);
        _pnlBanner.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
        _pnlBanner.BackColor = System.Drawing.Color.FromArgb(10, 40, 50);
        _pnlBanner.Controls.Add(_lblVersion);

        // Load banner image for runtime and designer
        try
        {
            var asm = typeof(MainForm).Assembly;
            var match = System.Linq.Enumerable.FirstOrDefault(asm.GetManifestResourceNames(), n => n.EndsWith("Panel2.BackgroundImage.png", System.StringComparison.OrdinalIgnoreCase));
            if (match != null)
            {
                using var stream = asm.GetManifestResourceStream(match);
                if (stream != null)
                {
                    _pnlBanner.BackgroundImage = new System.Drawing.Bitmap(stream);
                }
            }
            if (_pnlBanner.BackgroundImage == null)
            {
                string resPath = System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Resources", "Panel2.BackgroundImage.png");
                if (System.IO.File.Exists(resPath))
                {
                    _pnlBanner.BackgroundImage = System.Drawing.Image.FromFile(resPath);
                }
            }
        }
        catch { }

        _pnlBanner.Paint += (s, e) =>
        {
            if (_pnlBanner.BackgroundImage == null)
            {
                using var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                    _pnlBanner.ClientRectangle,
                    System.Drawing.Color.FromArgb(10, 45, 55),
                    System.Drawing.Color.FromArgb(18, 75, 90),
                    System.Drawing.Drawing2D.LinearGradientMode.Horizontal);
                e.Graphics.FillRectangle(brush, _pnlBanner.ClientRectangle);

                using var titleFont = new System.Drawing.Font("Tahoma", 15f, System.Drawing.FontStyle.Bold);
                using var subFont = new System.Drawing.Font("Tahoma", 11f, System.Drawing.FontStyle.Bold);
                using var whiteBrush = new System.Drawing.SolidBrush(System.Drawing.Color.White);
                using var goldBrush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(240, 200, 80));

                e.Graphics.DrawString("برنامج نقل الأرصدة", titleFont, whiteBrush, new System.Drawing.PointF(240, 25));
                e.Graphics.DrawString("نظام الموارد البشرية", subFont, goldBrush, new System.Drawing.PointF(245, 58));
            }
        };

        // _lblVersion
        _lblVersion.Text = "V.271217003";
        _lblVersion.Location = new System.Drawing.Point(3, 95);
        _lblVersion.AutoSize = true;
        _lblVersion.ForeColor = System.Drawing.Color.White;
        _lblVersion.BackColor = System.Drawing.Color.Transparent;
        _lblVersion.Font = Tahoma8;

        // _pnlButtons
        _pnlButtons.Location = new System.Drawing.Point(0, 115);
        _pnlButtons.Size = new System.Drawing.Size(690, 32);
        _pnlButtons.BackColor = System.Drawing.Color.FromArgb(238, 240, 244);
        _pnlButtons.Controls.AddRange(new System.Windows.Forms.Control[]
        {
            _btnShowDatabases, _btnApplay, _btnShowConfirmation, _btnMaintenance, _btnMergeHR, _btnMergSchema
        });

        // _btnShowDatabases
        _btnShowDatabases.Text = "عرض قواعد البيانات";
        _btnShowDatabases.Location = new System.Drawing.Point(560, 2);
        _btnShowDatabases.Size = new System.Drawing.Size(128, 28);
        _btnShowDatabases.Font = Tahoma8Bold;
        _btnShowDatabases.FlatStyle = System.Windows.Forms.FlatStyle.System;
        _btnShowDatabases.Cursor = System.Windows.Forms.Cursors.Hand;

        // _btnApplay
        _btnApplay.Text = "تطبيق النقل";
        _btnApplay.Location = new System.Drawing.Point(460, 2);
        _btnApplay.Size = new System.Drawing.Size(98, 28);
        _btnApplay.Font = Tahoma8Bold;
        _btnApplay.FlatStyle = System.Windows.Forms.FlatStyle.System;
        _btnApplay.Cursor = System.Windows.Forms.Cursors.Hand;

        // _btnShowConfirmation
        _btnShowConfirmation.Text = "مطابقة الأرصدة";
        _btnShowConfirmation.Location = new System.Drawing.Point(360, 2);
        _btnShowConfirmation.Size = new System.Drawing.Size(98, 28);
        _btnShowConfirmation.Font = Tahoma8;
        _btnShowConfirmation.FlatStyle = System.Windows.Forms.FlatStyle.System;
        _btnShowConfirmation.Cursor = System.Windows.Forms.Cursors.Hand;

        // _btnMaintenance
        _btnMaintenance.Text = "صيانة قاعدة البيانات";
        _btnMaintenance.Location = new System.Drawing.Point(238, 2);
        _btnMaintenance.Size = new System.Drawing.Size(120, 28);
        _btnMaintenance.Font = Tahoma8;
        _btnMaintenance.FlatStyle = System.Windows.Forms.FlatStyle.System;
        _btnMaintenance.Cursor = System.Windows.Forms.Cursors.Hand;

        // _btnMergeHR
        _btnMergeHR.Text = "دمج نظام الموارد";
        _btnMergeHR.Location = new System.Drawing.Point(122, 2);
        _btnMergeHR.Size = new System.Drawing.Size(114, 28);
        _btnMergeHR.Font = Tahoma8;
        _btnMergeHR.FlatStyle = System.Windows.Forms.FlatStyle.System;
        _btnMergeHR.Cursor = System.Windows.Forms.Cursors.Hand;

        // _btnMergSchema
        _btnMergSchema.Text = "دمج النظام المحاسبي";
        _btnMergSchema.Location = new System.Drawing.Point(2, 2);
        _btnMergSchema.Size = new System.Drawing.Size(118, 28);
        _btnMergSchema.Font = Tahoma8;
        _btnMergSchema.FlatStyle = System.Windows.Forms.FlatStyle.System;
        _btnMergSchema.Cursor = System.Windows.Forms.Cursors.Hand;

        // _pnlServer
        _pnlServer.Location = new System.Drawing.Point(0, 147);
        _pnlServer.Size = new System.Drawing.Size(690, 83);
        _pnlServer.BackColor = CreamBg;
        _pnlServer.Controls.AddRange(new System.Windows.Forms.Control[]
        {
            _lblServer, _cmbServers, _btnRefresh,
            _lblUser, _txtUserName,
            _lblPass, _txtPassword,
            _lblRestore, _txtRestorePath, _btnRestorePath,
            _lblYear
        });

        _lblServer.Text = "اسم المخدم";
        _lblServer.Location = new System.Drawing.Point(522, 12);
        _lblServer.AutoSize = true;
        _lblServer.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _lblServer.Font = Tahoma8;
        _lblServer.BackColor = System.Drawing.Color.Transparent;

        _cmbServers.Location = new System.Drawing.Point(321, 9);
        _cmbServers.Size = new System.Drawing.Size(198, 21);
        _cmbServers.Font = Tahoma8;
        _cmbServers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;

        _btnRefresh.Text = "...";
        _btnRefresh.Location = new System.Drawing.Point(288, 8);
        _btnRefresh.Size = new System.Drawing.Size(28, 23);
        _btnRefresh.Font = Tahoma8Bold;
        _btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.System;
        _btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;

        _lblUser.Text = "اسم المستخدم";
        _lblUser.Location = new System.Drawing.Point(527, 44);
        _lblUser.AutoSize = true;
        _lblUser.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _lblUser.Font = Tahoma8;
        _lblUser.BackColor = System.Drawing.Color.Transparent;

        _txtUserName.Text = "sa";
        _txtUserName.Location = new System.Drawing.Point(476, 42);
        _txtUserName.Size = new System.Drawing.Size(46, 20);
        _txtUserName.Font = Tahoma8;

        _lblPass.Text = "كلمة المرور";
        _lblPass.Location = new System.Drawing.Point(398, 44);
        _lblPass.AutoSize = true;
        _lblPass.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _lblPass.Font = Tahoma8;
        _lblPass.BackColor = System.Drawing.Color.Transparent;

        _txtPassword.Text = "";
        _txtPassword.UseSystemPasswordChar = true;
        _txtPassword.Location = new System.Drawing.Point(320, 42);
        _txtPassword.Size = new System.Drawing.Size(74, 20);
        _txtPassword.Font = Tahoma8;

        _lblRestore.Text = "مسار النسخ الإحتياطي و الإستعادة";
        _lblRestore.Location = new System.Drawing.Point(71, 14);
        _lblRestore.AutoSize = true;
        _lblRestore.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _lblRestore.Font = Tahoma8;
        _lblRestore.BackColor = System.Drawing.Color.Transparent;

        _txtRestorePath.Location = new System.Drawing.Point(46, 42);
        _txtRestorePath.Size = new System.Drawing.Size(220, 20);
        _txtRestorePath.Font = Tahoma8;
        _txtRestorePath.ReadOnly = true;

        _btnRestorePath.Text = "...";
        _btnRestorePath.Location = new System.Drawing.Point(14, 41);
        _btnRestorePath.Size = new System.Drawing.Size(28, 23);
        _btnRestorePath.Font = Tahoma8Bold;
        _btnRestorePath.FlatStyle = System.Windows.Forms.FlatStyle.System;
        _btnRestorePath.Cursor = System.Windows.Forms.Cursors.Hand;

        _lblYear.Text = "2026";
        _lblYear.Location = new System.Drawing.Point(8, 10);
        _lblYear.Size = new System.Drawing.Size(48, 20);
        _lblYear.Font = new System.Drawing.Font("Tahoma", 11f, System.Drawing.FontStyle.Bold);
        _lblYear.ForeColor = System.Drawing.Color.Red;
        _lblYear.BackColor = System.Drawing.Color.Transparent;

        // _splitContainer
        _splitContainer.Location = new System.Drawing.Point(0, 230);
        _splitContainer.Size = new System.Drawing.Size(690, 335);
        _splitContainer.Orientation = System.Windows.Forms.Orientation.Vertical;
        _splitContainer.SplitterDistance = 406;
        _splitContainer.IsSplitterFixed = true;
        _splitContainer.Panel1MinSize = 406;
        _splitContainer.Panel2MinSize = 280;
        _splitContainer.BackColor = System.Drawing.Color.FromArgb(180, 185, 195);

        // _pnlOptions
        _pnlOptions.Dock = System.Windows.Forms.DockStyle.Fill;
        _pnlOptions.BackColor = System.Drawing.Color.White;
        _pnlOptions.Controls.AddRange(new System.Windows.Forms.Control[]
        {
            _lblCycle, _dtpStartCycle,
            _grpTransType, _grpDataToTrans, _grpTransferMode,
            _chkLockAccounts, _chkLockDatabase,
            _chkTransferHr, _chkShowConfirm,
            _chkUseNewBackup, _chkFastMoving,
            _chkAssetTransfer, _chkStoreTempSupplier,
            _pnlHrAvatar, _chkTransferAccounts
        });

        _lblCycle.Text = "بداية الفترة المحاسبية";
        _lblCycle.Location = new System.Drawing.Point(255, 9);
        _lblCycle.AutoSize = true;
        _lblCycle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _lblCycle.Font = Tahoma8Bold;
        _lblCycle.ForeColor = RedText;
        _lblCycle.BackColor = System.Drawing.Color.Transparent;

        _dtpStartCycle.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        _dtpStartCycle.Location = new System.Drawing.Point(100, 7);
        _dtpStartCycle.Size = new System.Drawing.Size(150, 21);
        _dtpStartCycle.Font = Tahoma8;

        // _grpTransType
        _grpTransType.Text = "تنفيذ نقل أرصدة";
        _grpTransType.Location = new System.Drawing.Point(95, 30);
        _grpTransType.Size = new System.Drawing.Size(200, 48);
        _grpTransType.Font = Tahoma8Bold;
        _grpTransType.ForeColor = RedText;
        _grpTransType.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _grpTransType.BackColor = System.Drawing.Color.White;
        _grpTransType.Controls.AddRange(new System.Windows.Forms.Control[] { _rdiTry, _optRealWork });

        _rdiTry.Text = "تجريبي";
        _rdiTry.Location = new System.Drawing.Point(100, 18);
        _rdiTry.Size = new System.Drawing.Size(85, 20);
        _rdiTry.Checked = true;
        _rdiTry.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _rdiTry.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
        _rdiTry.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        _rdiTry.Font = Tahoma8;
        _rdiTry.ForeColor = System.Drawing.Color.Black;
        _rdiTry.BackColor = System.Drawing.Color.White;

        _optRealWork.Text = "حقيقي";
        _optRealWork.Location = new System.Drawing.Point(10, 18);
        _optRealWork.Size = new System.Drawing.Size(80, 20);
        _optRealWork.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _optRealWork.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
        _optRealWork.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        _optRealWork.Font = Tahoma8;
        _optRealWork.ForeColor = System.Drawing.Color.Black;
        _optRealWork.BackColor = System.Drawing.Color.White;

        // _chkAssetTransfer
        _chkAssetTransfer.Text = "نقل الاصول";
        _chkAssetTransfer.Location = new System.Drawing.Point(8, 42);
        _chkAssetTransfer.Size = new System.Drawing.Size(82, 20);
        _chkAssetTransfer.AutoSize = false;
        _chkAssetTransfer.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _chkAssetTransfer.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
        _chkAssetTransfer.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        _chkAssetTransfer.Font = Tahoma8;
        _chkAssetTransfer.BackColor = System.Drawing.Color.Transparent;

        // _grpDataToTrans
        _grpDataToTrans.Text = "نقــل:";
        _grpDataToTrans.Location = new System.Drawing.Point(205, 82);
        _grpDataToTrans.Size = new System.Drawing.Size(190, 62);
        _grpDataToTrans.Font = Tahoma8Bold;
        _grpDataToTrans.ForeColor = RedText;
        _grpDataToTrans.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _grpDataToTrans.BackColor = System.Drawing.Color.White;
        _grpDataToTrans.Controls.AddRange(new System.Windows.Forms.Control[] { _rdiIndexDataOnly, _rdiAllData });

        _rdiIndexDataOnly.Text = "الأدلة فقط";
        _rdiIndexDataOnly.Location = new System.Drawing.Point(10, 16);
        _rdiIndexDataOnly.Size = new System.Drawing.Size(165, 18);
        _rdiIndexDataOnly.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _rdiIndexDataOnly.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
        _rdiIndexDataOnly.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        _rdiIndexDataOnly.Font = Tahoma8;
        _rdiIndexDataOnly.ForeColor = System.Drawing.Color.Black;
        _rdiIndexDataOnly.BackColor = System.Drawing.Color.White;

        _rdiAllData.Text = "الأدلة مع الأرصدة";
        _rdiAllData.Location = new System.Drawing.Point(10, 36);
        _rdiAllData.Size = new System.Drawing.Size(165, 18);
        _rdiAllData.Checked = true;
        _rdiAllData.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _rdiAllData.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
        _rdiAllData.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        _rdiAllData.Font = Tahoma8;
        _rdiAllData.ForeColor = System.Drawing.Color.Black;
        _rdiAllData.BackColor = System.Drawing.Color.White;

        // _grpTransferMode
        _grpTransferMode.Text = "طريقة النقــل:";
        _grpTransferMode.Location = new System.Drawing.Point(8, 82);
        _grpTransferMode.Size = new System.Drawing.Size(192, 62);
        _grpTransferMode.Font = Tahoma8Bold;
        _grpTransferMode.ForeColor = RedText;
        _grpTransferMode.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _grpTransferMode.BackColor = System.Drawing.Color.White;
        _grpTransferMode.Controls.AddRange(new System.Windows.Forms.Control[] { _rdbFromDbAndNewDb, _rdbMoveDbToDb });

        _rdbFromDbAndNewDb.Text = "نقل مع فتح قاعدة بيانات جديدة";
        _rdbFromDbAndNewDb.Location = new System.Drawing.Point(6, 16);
        _rdbFromDbAndNewDb.Size = new System.Drawing.Size(176, 18);
        _rdbFromDbAndNewDb.Checked = true;
        _rdbFromDbAndNewDb.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _rdbFromDbAndNewDb.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
        _rdbFromDbAndNewDb.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        _rdbFromDbAndNewDb.Font = Tahoma8;
        _rdbFromDbAndNewDb.ForeColor = System.Drawing.Color.Black;
        _rdbFromDbAndNewDb.BackColor = System.Drawing.Color.White;

        _rdbMoveDbToDb.Text = "نقل من القاعدة المصدر الى الهدف";
        _rdbMoveDbToDb.Location = new System.Drawing.Point(6, 36);
        _rdbMoveDbToDb.Size = new System.Drawing.Size(176, 18);
        _rdbMoveDbToDb.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _rdbMoveDbToDb.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
        _rdbMoveDbToDb.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        _rdbMoveDbToDb.Font = Tahoma8;
        _rdbMoveDbToDb.ForeColor = System.Drawing.Color.Black;
        _rdbMoveDbToDb.BackColor = System.Drawing.Color.White;

        // CheckBoxes
        _chkLockAccounts.Text = "إقفال المصروفات والإيرادات قبل نقل الأرصدة";
        _chkLockAccounts.Location = new System.Drawing.Point(95, 150);
        _chkLockAccounts.Size = new System.Drawing.Size(295, 19);
        _chkLockAccounts.AutoSize = false;
        _chkLockAccounts.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _chkLockAccounts.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
        _chkLockAccounts.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        _chkLockAccounts.Font = Tahoma8Bold;
        _chkLockAccounts.ForeColor = RedText;
        _chkLockAccounts.BackColor = System.Drawing.Color.Transparent;
        _chkLockAccounts.Checked = true;

        _chkLockDatabase.Text = "للقراءة فقط (عدم السماح بتعديل الملف المصدر)";
        _chkLockDatabase.Location = new System.Drawing.Point(95, 172);
        _chkLockDatabase.Size = new System.Drawing.Size(295, 19);
        _chkLockDatabase.AutoSize = false;
        _chkLockDatabase.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _chkLockDatabase.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
        _chkLockDatabase.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        _chkLockDatabase.Font = Tahoma8Bold;
        _chkLockDatabase.ForeColor = RedText;
        _chkLockDatabase.BackColor = System.Drawing.Color.Transparent;

        _chkShowConfirm.Text = "عرض مطابقة الأرصدة بعد النقل";
        _chkShowConfirm.Location = new System.Drawing.Point(95, 194);
        _chkShowConfirm.Size = new System.Drawing.Size(295, 19);
        _chkShowConfirm.AutoSize = false;
        _chkShowConfirm.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _chkShowConfirm.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
        _chkShowConfirm.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        _chkShowConfirm.Font = Tahoma8;
        _chkShowConfirm.BackColor = System.Drawing.Color.Transparent;
        _chkShowConfirm.Checked = true;

        _chkUseNewBackup.Text = "استخدام نسخ احتياطي بديل (Backup / Restore)";
        _chkUseNewBackup.Location = new System.Drawing.Point(95, 216);
        _chkUseNewBackup.Size = new System.Drawing.Size(295, 19);
        _chkUseNewBackup.AutoSize = false;
        _chkUseNewBackup.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _chkUseNewBackup.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
        _chkUseNewBackup.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        _chkUseNewBackup.Font = Tahoma8;
        _chkUseNewBackup.BackColor = System.Drawing.Color.Transparent;

        _chkFastMoving.Text = "تسريع عملية نقل الارصدة";
        _chkFastMoving.Location = new System.Drawing.Point(95, 238);
        _chkFastMoving.Size = new System.Drawing.Size(295, 19);
        _chkFastMoving.AutoSize = false;
        _chkFastMoving.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _chkFastMoving.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
        _chkFastMoving.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        _chkFastMoving.Font = Tahoma8;
        _chkFastMoving.BackColor = System.Drawing.Color.Transparent;

        _chkTransferHr.Text = "نقل أرصدة إجازات الموارد البشرية";
        _chkTransferHr.Location = new System.Drawing.Point(95, 260);
        _chkTransferHr.Size = new System.Drawing.Size(295, 19);
        _chkTransferHr.AutoSize = false;
        _chkTransferHr.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _chkTransferHr.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
        _chkTransferHr.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        _chkTransferHr.Font = Tahoma8Bold;
        _chkTransferHr.ForeColor = AccentGreen;
        _chkTransferHr.BackColor = System.Drawing.Color.Transparent;
        _chkTransferHr.Checked = true;

        _chkStoreTempSupplier.Text = "الاعتماد على مورد مؤقت في حالة عدم تطابق المخزون";
        _chkStoreTempSupplier.Location = new System.Drawing.Point(95, 282);
        _chkStoreTempSupplier.Size = new System.Drawing.Size(295, 19);
        _chkStoreTempSupplier.AutoSize = false;
        _chkStoreTempSupplier.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _chkStoreTempSupplier.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
        _chkStoreTempSupplier.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        _chkStoreTempSupplier.Font = Tahoma8;
        _chkStoreTempSupplier.BackColor = System.Drawing.Color.Transparent;

        _pnlHrAvatar.Location = new System.Drawing.Point(10, 160);
        _pnlHrAvatar.Size = new System.Drawing.Size(78, 78);
        _pnlHrAvatar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
        _pnlHrAvatar.BackColor = System.Drawing.Color.Transparent;

        try
        {
            var asm = typeof(MainForm).Assembly;
            var match = System.Linq.Enumerable.FirstOrDefault(asm.GetManifestResourceNames(), n => n.EndsWith("Panel4.BackgroundImage.png", System.StringComparison.OrdinalIgnoreCase));
            if (match != null)
            {
                using var stream = asm.GetManifestResourceStream(match);
                if (stream != null)
                {
                    _pnlHrAvatar.BackgroundImage = new System.Drawing.Bitmap(stream);
                }
            }
            if (_pnlHrAvatar.BackgroundImage == null)
            {
                string resPath = System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Resources", "Panel4.BackgroundImage.png");
                if (System.IO.File.Exists(resPath))
                {
                    _pnlHrAvatar.BackgroundImage = System.Drawing.Image.FromFile(resPath);
                }
            }
        }
        catch { }

        _chkTransferAccounts.Text = "نقل الدليل المحاسبي";
        _chkTransferAccounts.Location = new System.Drawing.Point(95, 305);
        _chkTransferAccounts.Size = new System.Drawing.Size(295, 24);
        _chkTransferAccounts.AutoSize = false;
        _chkTransferAccounts.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _chkTransferAccounts.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
        _chkTransferAccounts.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        _chkTransferAccounts.Font = Tahoma8Bold;
        _chkTransferAccounts.BackColor = System.Drawing.Color.FromArgb(50, 205, 50);
        _chkTransferAccounts.ForeColor = System.Drawing.Color.White;
        _chkTransferAccounts.Visible = true;

        _splitContainer.Panel1.Controls.Add(_pnlOptions);

        // _pnlDatabasesRight
        _pnlDatabasesRight.Dock = System.Windows.Forms.DockStyle.Fill;
        _pnlDatabasesRight.BackColor = CreamBg;
        _pnlDatabasesRight.Controls.AddRange(new System.Windows.Forms.Control[]
        {
            _lblSrcDbTitle, _lstDatabasesSource,
            _lblTgtDbTitle, _lstDatabasesTarget, _pnlTargetNewDb
        });

        _lblSrcDbTitle.Text = "قواعد البيانات المصدر";
        _lblSrcDbTitle.Location = new System.Drawing.Point(8, 6);
        _lblSrcDbTitle.AutoSize = true;
        _lblSrcDbTitle.Font = Tahoma8Bold;
        _lblSrcDbTitle.ForeColor = RedText;
        _lblSrcDbTitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _lblSrcDbTitle.BackColor = System.Drawing.Color.Transparent;

        _lstDatabasesSource.Location = new System.Drawing.Point(4, 26);
        _lstDatabasesSource.Size = new System.Drawing.Size(272, 134);
        _lstDatabasesSource.Font = Tahoma8;
        _lstDatabasesSource.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        _lstDatabasesSource.IntegralHeight = false;
        _lstDatabasesSource.BackColor = CreamBg;

        _lblTgtDbTitle.Text = "قواعد البيانات الهدف";
        _lblTgtDbTitle.Location = new System.Drawing.Point(8, 166);
        _lblTgtDbTitle.AutoSize = true;
        _lblTgtDbTitle.Font = Tahoma8Bold;
        _lblTgtDbTitle.ForeColor = RedText;
        _lblTgtDbTitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _lblTgtDbTitle.BackColor = System.Drawing.Color.Transparent;

        _lstDatabasesTarget.Location = new System.Drawing.Point(4, 186);
        _lstDatabasesTarget.Size = new System.Drawing.Size(272, 142);
        _lstDatabasesTarget.Font = Tahoma8;
        _lstDatabasesTarget.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        _lstDatabasesTarget.IntegralHeight = false;
        _lstDatabasesTarget.Visible = false;
        _lstDatabasesTarget.BackColor = CreamBg;

        _pnlTargetNewDb.Location = new System.Drawing.Point(4, 186);
        _pnlTargetNewDb.Size = new System.Drawing.Size(272, 142);
        _pnlTargetNewDb.Visible = true;
        _pnlTargetNewDb.BackColor = CreamBg;
        _pnlTargetNewDb.Controls.AddRange(new System.Windows.Forms.Control[]
        {
            _lblTargetNewDbTitle, _txtTargetNewDb, _lblTargetNewDbHint
        });

        _lblTargetNewDbTitle.Text = "اسم قاعدة البيانات الجديدة:";
        _lblTargetNewDbTitle.Location = new System.Drawing.Point(8, 8);
        _lblTargetNewDbTitle.AutoSize = true;
        _lblTargetNewDbTitle.Font = Tahoma8Bold;
        _lblTargetNewDbTitle.ForeColor = System.Drawing.Color.FromArgb(20, 30, 45);
        _lblTargetNewDbTitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _lblTargetNewDbTitle.BackColor = System.Drawing.Color.Transparent;

        _txtTargetNewDb.Location = new System.Drawing.Point(8, 30);
        _txtTargetNewDb.Size = new System.Drawing.Size(254, 21);
        _txtTargetNewDb.Font = Tahoma9Bold;
        _txtTargetNewDb.ForeColor = AccentBlue;

        _lblTargetNewDbHint.Text = "سيتم إنشاء قاعدة البيانات تلقائياً ونقل الهيكل والجداول والأرصدة إليها.";
        _lblTargetNewDbHint.Location = new System.Drawing.Point(8, 58);
        _lblTargetNewDbHint.Size = new System.Drawing.Size(254, 55);
        _lblTargetNewDbHint.Font = Tahoma8;
        _lblTargetNewDbHint.ForeColor = System.Drawing.Color.FromArgb(100, 110, 125);
        _lblTargetNewDbHint.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _lblTargetNewDbHint.BackColor = System.Drawing.Color.Transparent;

        _splitContainer.Panel2.Controls.Add(_pnlDatabasesRight);
        Controls.Add(_splitContainer);
        Controls.Add(_pnlServer);
        Controls.Add(_pnlButtons);
        Controls.Add(_pnlBanner);

        // _pnlProgress
        _pnlProgress.Location = new System.Drawing.Point(0, 565);
        _pnlProgress.Size = new System.Drawing.Size(690, 66);
        _pnlProgress.BackColor = System.Drawing.Color.FromArgb(244, 246, 250);
        _pnlProgress.Controls.AddRange(new System.Windows.Forms.Control[] { _lblStatues, _lblValue, _progressBar });
        Controls.Add(_pnlProgress);

        _lblStatues.Text = "...";
        _lblStatues.Location = new System.Drawing.Point(8, 6);
        _lblStatues.Size = new System.Drawing.Size(674, 16);
        _lblStatues.Font = Tahoma8Bold;
        _lblStatues.ForeColor = System.Drawing.Color.Black;
        _lblStatues.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _lblStatues.BackColor = System.Drawing.Color.Transparent;

        _lblValue.Text = "...";
        _lblValue.Location = new System.Drawing.Point(8, 24);
        _lblValue.Size = new System.Drawing.Size(674, 16);
        _lblValue.Font = Tahoma8;
        _lblValue.ForeColor = System.Drawing.Color.ForestGreen;
        _lblValue.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
        _lblValue.BackColor = System.Drawing.Color.Transparent;

        _progressBar.Minimum = 0;
        _progressBar.Maximum = 100;
        _progressBar.Value = 0;
        _progressBar.Location = new System.Drawing.Point(8, 44);
        _progressBar.Size = new System.Drawing.Size(674, 16);

        // _pnlFooter
        _pnlFooter.Location = new System.Drawing.Point(0, 631);
        _pnlFooter.Size = new System.Drawing.Size(690, 28);
        _pnlFooter.BackColor = System.Drawing.Color.FromArgb(228, 230, 236);
        _pnlFooter.Controls.AddRange(new System.Windows.Forms.Control[] { _btnToggleLog, _btnCancel });
        Controls.Add(_pnlFooter);

        _btnToggleLog.Text = "سجل التفاصيل ▲";
        _btnToggleLog.Location = new System.Drawing.Point(570, 2);
        _btnToggleLog.Size = new System.Drawing.Size(115, 24);
        _btnToggleLog.Font = Tahoma8;
        _btnToggleLog.FlatStyle = System.Windows.Forms.FlatStyle.System;
        _btnToggleLog.Cursor = System.Windows.Forms.Cursors.Hand;

        _btnCancel.Text = "إلغاء العملية";
        _btnCancel.Location = new System.Drawing.Point(460, 2);
        _btnCancel.Size = new System.Drawing.Size(100, 24);
        _btnCancel.Font = Tahoma8;
        _btnCancel.ForeColor = RedText;
        _btnCancel.Enabled = true;
        _btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.System;
        _btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;

        // _pnlLogDrawer
        _pnlLogDrawer.Location = new System.Drawing.Point(0, 660);
        _pnlLogDrawer.Size = new System.Drawing.Size(690, 140);
        _pnlLogDrawer.Visible = false;
        _pnlLogDrawer.BackColor = System.Drawing.Color.White;

        _rtbLog.Location = new System.Drawing.Point(0, 24);
        _rtbLog.Size = new System.Drawing.Size(690, 116);
        _rtbLog.ReadOnly = true;
        _rtbLog.Font = new System.Drawing.Font("Consolas", 8.25f, System.Drawing.FontStyle.Regular);
        _rtbLog.BackColor = System.Drawing.Color.FromArgb(250, 252, 255);
        _rtbLog.BorderStyle = System.Windows.Forms.BorderStyle.None;

        _pnlLogHeader.Location = new System.Drawing.Point(0, 0);
        _pnlLogHeader.Size = new System.Drawing.Size(690, 24);
        _pnlLogHeader.BackColor = System.Drawing.Color.FromArgb(238, 240, 244);
        _pnlLogHeader.Controls.AddRange(new System.Windows.Forms.Control[] { _lblLogTitle, _btnSaveLog, _btnClearLog });

        _lblLogTitle.Text = "سجل العمليات التفصيلي:";
        _lblLogTitle.Location = new System.Drawing.Point(6, 4);
        _lblLogTitle.AutoSize = true;
        _lblLogTitle.Font = Tahoma8Bold;

        _btnSaveLog.Text = "حفظ السجل";
        _btnSaveLog.Location = new System.Drawing.Point(500, 2);
        _btnSaveLog.Size = new System.Drawing.Size(80, 20);
        _btnSaveLog.Font = Tahoma8;
        _btnSaveLog.FlatStyle = System.Windows.Forms.FlatStyle.System;
        _btnSaveLog.Cursor = System.Windows.Forms.Cursors.Hand;

        _btnClearLog.Text = "مسح";
        _btnClearLog.Location = new System.Drawing.Point(585, 2);
        _btnClearLog.Size = new System.Drawing.Size(50, 20);
        _btnClearLog.Font = Tahoma8;
        _btnClearLog.FlatStyle = System.Windows.Forms.FlatStyle.System;
        _btnClearLog.Cursor = System.Windows.Forms.Cursors.Hand;

        _pnlLogDrawer.Controls.AddRange(new System.Windows.Forms.Control[] { _pnlLogHeader, _rtbLog });
        Controls.Add(_pnlLogDrawer);

        // Form properties
        AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        Font = Tahoma8;
        Text = "برنامج نقل الأرصدة نظام الموارد البشرية";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimizeBox = false;
        ControlBox = true;
        ClientSize = new System.Drawing.Size(690, 660);
        BackColor = System.Drawing.SystemColors.Control;

        _pnlBanner.ResumeLayout(false);
        _pnlBanner.PerformLayout();
        _pnlButtons.ResumeLayout(false);
        _pnlServer.ResumeLayout(false);
        _pnlServer.PerformLayout();
        _grpTransType.ResumeLayout(false);
        _grpDataToTrans.ResumeLayout(false);
        _grpTransferMode.ResumeLayout(false);
        _pnlOptions.ResumeLayout(false);
        _pnlOptions.PerformLayout();
        _pnlTargetNewDb.ResumeLayout(false);
        _pnlTargetNewDb.PerformLayout();
        _pnlDatabasesRight.ResumeLayout(false);
        _pnlDatabasesRight.PerformLayout();
        _splitContainer.Panel1.ResumeLayout(false);
        _splitContainer.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_splitContainer).EndInit();
        _splitContainer.ResumeLayout(false);
        _pnlProgress.ResumeLayout(false);
        _pnlFooter.ResumeLayout(false);
        _pnlLogHeader.ResumeLayout(false);
        _pnlLogHeader.PerformLayout();
        _pnlLogDrawer.ResumeLayout(false);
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
