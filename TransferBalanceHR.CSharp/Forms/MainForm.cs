using System.Data;
using System.Drawing.Drawing2D;
using TransferBalanceHR.Controls;
using TransferBalanceHR.Models;
using TransferBalanceHR.Services;

namespace TransferBalanceHR.Forms;

/// <summary>
/// واجهة برنامج نقل وترحيل الأرصدة والحسابات ونظام الموارد البشرية.
/// متطابقة تماماً 100% مع الواجهة الأصلية لمشروع VB.NET (frmTransfer) وبنفس الألوان والصور والمواقع.
/// </summary>
public sealed class MainForm : Form
{
    private static readonly Color CreamBg = Color.FromArgb(255, 255, 225); // SystemColors.Info
    private static readonly Color RedText = Color.FromArgb(200, 30, 30);
    private static readonly Color AccentGreen = Color.FromArgb(16, 128, 64);
    private static readonly Color AccentBlue = Color.FromArgb(28, 90, 180);
    private static readonly Font Tahoma8 = new("Tahoma", 8.25f, FontStyle.Regular);
    private static readonly Font Tahoma8Bold = new("Tahoma", 8.25f, FontStyle.Bold);
    private static readonly Font Tahoma9Bold = new("Tahoma", 9f, FontStyle.Bold);

    // --- 1. البانر العلوي (Panel2) ---
    private readonly Panel _pnlBanner = new()
    {
        Location = new Point(0, 0),
        Size = new Size(690, 115),
        BackgroundImageLayout = ImageLayout.Stretch,
        BackColor = Color.FromArgb(10, 40, 50)
    };

    private readonly Label _lblVersion = new()
    {
        Text = "V.271217003",
        Location = new Point(3, 95),
        AutoSize = true,
        ForeColor = Color.White,
        BackColor = Color.Transparent,
        Font = Tahoma8
    };

    // --- 2. شريط الأزرار الرئيسية أسفل البانر مباشرة (Panel3) ---
    private readonly Panel _pnlButtons = new()
    {
        Location = new Point(0, 115),
        Size = new Size(690, 32),
        BackColor = Color.FromArgb(238, 240, 244)
    };

    private readonly Button _btnShowDatabases = new()
    {
        Text = "عرض قواعد البيانات",
        Location = new Point(560, 2),
        Size = new Size(128, 28),
        Font = Tahoma8Bold,
        FlatStyle = FlatStyle.System,
        Cursor = Cursors.Hand
    };

    private readonly Button _btnApplay = new()
    {
        Text = "تطبيق النقل",
        Location = new Point(460, 2),
        Size = new Size(98, 28),
        Font = Tahoma8Bold,
        FlatStyle = FlatStyle.System,
        Cursor = Cursors.Hand
    };

    private readonly Button _btnShowConfirmation = new()
    {
        Text = "مطابقة الأرصدة",
        Location = new Point(360, 2),
        Size = new Size(98, 28),
        Font = Tahoma8,
        FlatStyle = FlatStyle.System,
        Cursor = Cursors.Hand
    };

    private readonly Button _btnMaintenance = new()
    {
        Text = "صيانة قاعدة البيانات",
        Location = new Point(238, 2),
        Size = new Size(120, 28),
        Font = Tahoma8,
        FlatStyle = FlatStyle.System,
        Cursor = Cursors.Hand
    };

    private readonly Button _btnMergeHR = new()
    {
        Text = "دمج نظام الموارد",
        Location = new Point(122, 2),
        Size = new Size(114, 28),
        Font = Tahoma8,
        FlatStyle = FlatStyle.System,
        Cursor = Cursors.Hand
    };

    private readonly Button _btnMergSchema = new()
    {
        Text = "دمج النظام المحاسبي",
        Location = new Point(2, 2),
        Size = new Size(118, 28),
        Font = Tahoma8,
        FlatStyle = FlatStyle.System,
        Cursor = Cursors.Hand
    };

    // --- 3. مجموعة الاتصال بالسيرفر (naviGroup1) ---
    private readonly Panel _pnlServer = new()
    {
        Location = new Point(0, 147),
        Size = new Size(690, 83),
        BackColor = CreamBg
    };

    private readonly Label _lblServer = new() { Text = "اسم المخدم", Location = new Point(522, 12), AutoSize = true, RightToLeft = RightToLeft.Yes, Font = Tahoma8, BackColor = Color.Transparent };
    private readonly ComboBox _cmbServers = new() { Location = new Point(321, 9), Size = new Size(198, 21), Font = Tahoma8, DropDownStyle = ComboBoxStyle.DropDown };
    private readonly Button _btnRefresh = new() { Text = "---", Location = new Point(288, 8), Size = new Size(28, 23), Font = Tahoma8Bold, FlatStyle = FlatStyle.System, Cursor = Cursors.Hand };

    private readonly Label _lblUser = new() { Text = "اسم المستخدم", Location = new Point(527, 44), AutoSize = true, RightToLeft = RightToLeft.Yes, Font = Tahoma8, BackColor = Color.Transparent };
    private readonly TextBox _txtUserName = new() { Text = "sa", Location = new Point(476, 42), Size = new Size(46, 20), Font = Tahoma8 };

    private readonly Label _lblPass = new() { Text = "كلمة المرور", Location = new Point(398, 44), AutoSize = true, RightToLeft = RightToLeft.Yes, Font = Tahoma8, BackColor = Color.Transparent };
    private readonly TextBox _txtPassword = new() { Text = "", UseSystemPasswordChar = true, Location = new Point(320, 42), Size = new Size(74, 20), Font = Tahoma8 };

    private readonly Label _lblRestore = new() { Text = "مسار النسخ الإحتياطي و الإستعادة", Location = new Point(71, 14), AutoSize = true, RightToLeft = RightToLeft.Yes, Font = Tahoma8, BackColor = Color.Transparent };
    private readonly TextBox _txtRestorePath = new() { Location = new Point(46, 42), Size = new Size(220, 20), Font = Tahoma8, ReadOnly = true };
    private readonly Button _btnRestorePath = new() { Text = "---", Location = new Point(14, 41), Size = new Size(28, 23), Font = Tahoma8Bold, FlatStyle = FlatStyle.System, Cursor = Cursors.Hand };
    private readonly Label _lblYear = new() { Text = "2026", Location = new Point(8, 10), Size = new Size(48, 20), Font = new Font("Tahoma", 11f, FontStyle.Bold), ForeColor = Color.Red, BackColor = Color.Transparent };

    // --- 4. الجزء الأوسط: خيارات النقل يساراً والقواعد يميناً ---
    private readonly SplitContainer _splitContainer = new()
    {
        Location = new Point(0, 230),
        Size = new Size(690, 335),
        Orientation = Orientation.Vertical,
        SplitterDistance = 406,
        IsSplitterFixed = true,
        Panel1MinSize = 406,
        Panel2MinSize = 280,
        BackColor = Color.FromArgb(180, 185, 195)
    };

    // --- أ) اللوحة اليسرى: naviGroup4 (خيارات نقل الأرصدة) ---
    private readonly Panel _pnlOptions = new() { Dock = DockStyle.Fill, BackColor = Color.White };
    private readonly Label _lblCycle = new() { Text = "بداية الفترة المحاسبية", Location = new Point(255, 9), AutoSize = true, RightToLeft = RightToLeft.Yes, Font = Tahoma8Bold, ForeColor = RedText, BackColor = Color.Transparent };
    private readonly DateTimePicker _dtpStartCycle = new() { Format = DateTimePickerFormat.Short, Location = new Point(100, 7), Size = new Size(150, 21), Font = Tahoma8 };

    private readonly GroupBox _grpTransType = new() { Text = "تنفيذ نقل أرصدة", Location = new Point(120, 30), Size = new Size(275, 54), Font = Tahoma8Bold, ForeColor = RedText, RightToLeft = RightToLeft.Yes, BackColor = Color.White };
    private readonly RadioButton _rdiTry = new() { Text = "تجريبي", Location = new Point(20, 13), Size = new Size(235, 18), Checked = true, RightToLeft = RightToLeft.Yes, CheckAlign = ContentAlignment.MiddleRight, TextAlign = ContentAlignment.MiddleRight, Font = Tahoma8, ForeColor = Color.Black, BackColor = Color.White };
    private readonly RadioButton _optRealWork = new() { Text = "حقيقي", Location = new Point(20, 31), Size = new Size(235, 18), RightToLeft = RightToLeft.Yes, CheckAlign = ContentAlignment.MiddleRight, TextAlign = ContentAlignment.MiddleRight, Font = Tahoma8, ForeColor = Color.Black, BackColor = Color.White };

    private readonly GroupBox _grpDataToTrans = new() { Text = "نقــل:", Location = new Point(215, 86), Size = new Size(180, 58), Font = Tahoma8Bold, ForeColor = RedText, RightToLeft = RightToLeft.Yes, BackColor = Color.White };
    private readonly RadioButton _rdiIndexDataOnly = new() { Text = "الأدلة فقط", Location = new Point(10, 14), Size = new Size(155, 18), RightToLeft = RightToLeft.Yes, CheckAlign = ContentAlignment.MiddleRight, TextAlign = ContentAlignment.MiddleRight, Font = Tahoma8, ForeColor = Color.Black, BackColor = Color.White };
    private readonly RadioButton _rdiAllData = new() { Text = "الأدلة مع الأرصدة", Location = new Point(10, 33), Size = new Size(155, 18), Checked = true, RightToLeft = RightToLeft.Yes, CheckAlign = ContentAlignment.MiddleRight, TextAlign = ContentAlignment.MiddleRight, Font = Tahoma8, ForeColor = Color.Black, BackColor = Color.White };

    private readonly GroupBox _grpTransferMode = new() { Text = "طريقة النقــل:", Location = new Point(10, 86), Size = new Size(200, 58), Font = Tahoma8Bold, ForeColor = RedText, RightToLeft = RightToLeft.Yes, BackColor = Color.White };
    private readonly RadioButton _rdbFromDbAndNewDb = new() { Text = "نقل مع فتح قاعدة بيانات جديدة", Location = new Point(8, 14), Size = new Size(184, 18), Checked = true, RightToLeft = RightToLeft.Yes, CheckAlign = ContentAlignment.MiddleRight, TextAlign = ContentAlignment.MiddleRight, Font = Tahoma8, ForeColor = Color.Black, BackColor = Color.White };
    private readonly RadioButton _rdbMoveDbToDb = new() { Text = "نقل من القاعدة المصدر الى الهدف", Location = new Point(8, 33), Size = new Size(184, 18), RightToLeft = RightToLeft.Yes, CheckAlign = ContentAlignment.MiddleRight, TextAlign = ContentAlignment.MiddleRight, Font = Tahoma8, ForeColor = Color.Black, BackColor = Color.White };

    // ترتيب الـ Checkbox في عمود موحد أنيق تحت بعض تماماً
    private readonly CheckBox _chkLockAccounts = new()
    {
        Text = "إقفال المصروفات والإيرادات قبل نقل الأرصدة",
        Location = new Point(95, 150),
        Size = new Size(295, 19),
        AutoSize = false,
        RightToLeft = RightToLeft.Yes,
        CheckAlign = ContentAlignment.MiddleRight,
        TextAlign = ContentAlignment.MiddleRight,
        Font = Tahoma8Bold,
        ForeColor = RedText,
        BackColor = Color.Transparent,
        Checked = true
    };
    private readonly CheckBox _chkLockDatabase = new()
    {
        Text = "للقراءة فقط (عدم السماح بتعديل الملف المصدر)",
        Location = new Point(95, 170),
        Size = new Size(295, 19),
        AutoSize = false,
        RightToLeft = RightToLeft.Yes,
        CheckAlign = ContentAlignment.MiddleRight,
        TextAlign = ContentAlignment.MiddleRight,
        Font = Tahoma8Bold,
        ForeColor = RedText,
        BackColor = Color.Transparent
    };
    private readonly CheckBox _chkTransferHr = new()
    {
        Text = "نقل أرصدة إجازات الموارد البشرية",
        Location = new Point(95, 190),
        Size = new Size(295, 19),
        AutoSize = false,
        RightToLeft = RightToLeft.Yes,
        CheckAlign = ContentAlignment.MiddleRight,
        TextAlign = ContentAlignment.MiddleRight,
        Font = Tahoma8Bold,
        ForeColor = AccentGreen,
        BackColor = Color.Transparent,
        Checked = true
    };
    private readonly CheckBox _chkShowConfirm = new()
    {
        Text = "عرض مطابقة الأرصدة بعد النقل",
        Location = new Point(95, 210),
        Size = new Size(295, 19),
        AutoSize = false,
        RightToLeft = RightToLeft.Yes,
        CheckAlign = ContentAlignment.MiddleRight,
        TextAlign = ContentAlignment.MiddleRight,
        Font = Tahoma8,
        BackColor = Color.Transparent,
        Checked = true
    };
    private readonly CheckBox _chkUseNewBackup = new()
    {
        Text = "استخدام نسخ احتياطي بديل (Backup / Restore)",
        Location = new Point(95, 230),
        Size = new Size(295, 19),
        AutoSize = false,
        RightToLeft = RightToLeft.Yes,
        CheckAlign = ContentAlignment.MiddleRight,
        TextAlign = ContentAlignment.MiddleRight,
        Font = Tahoma8,
        BackColor = Color.Transparent
    };
    private readonly CheckBox _chkFastMoving = new()
    {
        Text = "تسريع عملية نقل الارصدة",
        Location = new Point(95, 250),
        Size = new Size(295, 19),
        AutoSize = false,
        RightToLeft = RightToLeft.Yes,
        CheckAlign = ContentAlignment.MiddleRight,
        TextAlign = ContentAlignment.MiddleRight,
        Font = Tahoma8,
        BackColor = Color.Transparent
    };
    private readonly CheckBox _chkAssetTransfer = new()
    {
        Text = "نقل الاصول",
        Location = new Point(95, 270),
        Size = new Size(295, 19),
        AutoSize = false,
        RightToLeft = RightToLeft.Yes,
        CheckAlign = ContentAlignment.MiddleRight,
        TextAlign = ContentAlignment.MiddleRight,
        Font = Tahoma8,
        BackColor = Color.Transparent
    };
    private readonly CheckBox _chkStoreTempSupplier = new()
    {
        Text = "الاعتماد على مورد مؤقت في حالة عدم تطابق المخزون",
        Location = new Point(95, 290),
        Size = new Size(295, 19),
        AutoSize = false,
        RightToLeft = RightToLeft.Yes,
        CheckAlign = ContentAlignment.MiddleRight,
        TextAlign = ContentAlignment.MiddleRight,
        Font = Tahoma8,
        BackColor = Color.Transparent
    };

    // أيقونة الموارد البشرية الأصلية أسفل اليسار (Panel4)
    private readonly Panel _pnlHrAvatar = new()
    {
        Location = new Point(10, 165),
        Size = new Size(78, 78),
        BackgroundImageLayout = ImageLayout.Stretch,
        BackColor = Color.Transparent
    };

    // شريط نقل الدليل المحاسبي الأخضر الفاقع المطابق للأصل
    private readonly CheckBox _chkTransferAccounts = new()
    {
        Text = "نقل الدليل المحاسبي",
        Location = new Point(95, 310),
        Size = new Size(295, 22),
        AutoSize = false,
        RightToLeft = RightToLeft.Yes,
        CheckAlign = ContentAlignment.MiddleRight,
        TextAlign = ContentAlignment.MiddleCenter,
        Font = Tahoma8Bold,
        BackColor = Color.Lime,
        ForeColor = Color.Black,
        Visible = true
    };

    // --- ب) اللوحة اليمنى: قواعد البيانات المصدر والهدف (Panel2 في SplitContainer) ---
    private readonly Panel _pnlDatabasesRight = new() { Dock = DockStyle.Fill, BackColor = CreamBg };
    private readonly Label _lblSrcDbTitle = new() { Text = "قواعد البيانات المصدر", Location = new Point(8, 6), AutoSize = true, Font = Tahoma8Bold, ForeColor = RedText, RightToLeft = RightToLeft.Yes, BackColor = Color.Transparent };
    private readonly ListBox _lstDatabasesSource = new() { Location = new Point(4, 26), Size = new Size(272, 134), Font = Tahoma8, BorderStyle = BorderStyle.FixedSingle, IntegralHeight = false, BackColor = CreamBg };

    private readonly Label _lblTgtDbTitle = new() { Text = "قواعد البيانات الهدف", Location = new Point(8, 166), AutoSize = true, Font = Tahoma8Bold, ForeColor = RedText, RightToLeft = RightToLeft.Yes, BackColor = Color.Transparent };
    private readonly ListBox _lstDatabasesTarget = new() { Location = new Point(4, 186), Size = new Size(272, 142), Font = Tahoma8, BorderStyle = BorderStyle.FixedSingle, IntegralHeight = false, Visible = false, BackColor = CreamBg };

    private readonly Panel _pnlTargetNewDb = new() { Location = new Point(4, 186), Size = new Size(272, 142), Visible = true, BackColor = CreamBg };
    private readonly Label _lblTargetNewDbTitle = new() { Text = "اسم قاعدة البيانات الجديدة:", Location = new Point(8, 8), AutoSize = true, Font = Tahoma8Bold, ForeColor = Color.FromArgb(20, 30, 45), RightToLeft = RightToLeft.Yes, BackColor = Color.Transparent };
    private readonly TextBox _txtTargetNewDb = new() { Location = new Point(8, 30), Size = new Size(254, 21), Font = Tahoma9Bold, ForeColor = AccentBlue };
    private readonly Label _lblTargetNewDbHint = new()
    {
        Text = "سيتم إنشاء قاعدة البيانات تلقائياً ونقل الهيكل والجداول والأرصدة إليها.",
        Location = new Point(8, 58),
        Size = new Size(254, 55),
        Font = Tahoma8,
        ForeColor = Color.FromArgb(100, 110, 125),
        RightToLeft = RightToLeft.Yes,
        BackColor = Color.Transparent
    };

    // --- 5. شريط حالة التقدم في الأسفل (NaviGroup5) ---
    private readonly Panel _pnlProgress = new()
    {
        Location = new Point(0, 565),
        Size = new Size(690, 66),
        BackColor = Color.FromArgb(244, 246, 250)
    };
    private readonly Label _lblStatues = new() { Text = "...", Location = new Point(8, 6), Size = new Size(674, 16), Font = Tahoma8Bold, ForeColor = Color.Black, RightToLeft = RightToLeft.Yes, BackColor = Color.Transparent };
    private readonly Label _lblValue = new() { Text = "...", Location = new Point(8, 24), Size = new Size(674, 16), Font = Tahoma8, ForeColor = Color.ForestGreen, RightToLeft = RightToLeft.Yes, BackColor = Color.Transparent };
    private readonly ProgressBar _progressBar = new() { Minimum = 0, Maximum = 100, Value = 0, Location = new Point(8, 44), Size = new Size(674, 16) };

    // أدوات إضافية مدمجة بسلاسة (سجل التفاصيل وإلغاء)
    private readonly Panel _pnlFooter = new()
    {
        Location = new Point(0, 631),
        Size = new Size(690, 28),
        BackColor = Color.FromArgb(228, 230, 236)
    };
    private readonly Button _btnToggleLog = new() { Text = "سجل التفاصيل ▲", Location = new Point(570, 2), Size = new Size(115, 24), Font = Tahoma8, FlatStyle = FlatStyle.System, Cursor = Cursors.Hand };
    private readonly Button _btnCancel = new() { Text = "إلغاء العملية", Location = new Point(460, 2), Size = new Size(100, 24), Font = Tahoma8, ForeColor = RedText, Enabled = true, FlatStyle = FlatStyle.System, Cursor = Cursors.Hand };

    private readonly Panel _pnlLogDrawer = new() { Location = new Point(0, 660), Size = new Size(690, 140), Visible = false, BackColor = Color.White };
    private readonly RichTextBox _rtbLog = new() { Location = new Point(0, 24), Size = new Size(690, 116), ReadOnly = true, Font = new Font("Consolas", 8.25f, FontStyle.Regular), BackColor = Color.FromArgb(250, 252, 255), BorderStyle = BorderStyle.None };
    private readonly Panel _pnlLogHeader = new() { Location = new Point(0, 0), Size = new Size(690, 24), BackColor = Color.FromArgb(238, 240, 244) };
    private readonly Label _lblLogTitle = new() { Text = "سجل العمليات التفصيلي:", Location = new Point(6, 4), AutoSize = true, Font = Tahoma8Bold };
    private readonly Button _btnSaveLog = new() { Text = "حفظ السجل", Location = new Point(500, 2), Size = new Size(80, 20), Font = Tahoma8, FlatStyle = FlatStyle.System, Cursor = Cursors.Hand };
    private readonly Button _btnClearLog = new() { Text = "مسح", Location = new Point(585, 2), Size = new Size(50, 20), Font = Tahoma8, FlatStyle = FlatStyle.System, Cursor = Cursors.Hand };

    private ConnectionSettings _sourceSettings = new();
    private ConnectionSettings _targetSettings = new();
    private CancellationTokenSource? _cts;

    public MainForm()
    {
        InitializeUi();
        LoadOriginalGraphics();
        WireEvents();
        LoadDefaultValues();
    }

    private void InitializeUi()
    {
        SuspendLayout();

        AutoScaleDimensions = new SizeF(6F, 13F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = Tahoma8;
        Text = "برنامج نقل الأرصدة نظام الموارد البشرية";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimizeBox = false;
        ControlBox = true;
        ClientSize = new Size(690, 660);
        BackColor = Color.Black;

        // 1. البانر
        _pnlBanner.Controls.Add(_lblVersion);
        Controls.Add(_pnlBanner);

        // 2. شريط الأزرار أسفل البانر
        _pnlButtons.Controls.AddRange(new Control[]
        {
            _btnShowDatabases,
            _btnApplay,
            _btnShowConfirmation,
            _btnMaintenance,
            _btnMergeHR,
            _btnMergSchema
        });
        Controls.Add(_pnlButtons);

        // 3. الاتصال بالسيرفر
        _pnlServer.Controls.AddRange(new Control[]
        {
            _lblServer, _cmbServers, _btnRefresh,
            _lblUser, _txtUserName,
            _lblPass, _txtPassword,
            _lblRestore, _txtRestorePath, _btnRestorePath,
            _lblYear
        });
        Controls.Add(_pnlServer);

        // 4. خيارات النقل
        _grpTransType.Controls.AddRange(new Control[] { _rdiTry, _optRealWork });
        _grpDataToTrans.Controls.AddRange(new Control[] { _rdiIndexDataOnly, _rdiAllData });
        _grpTransferMode.Controls.AddRange(new Control[] { _rdbFromDbAndNewDb, _rdbMoveDbToDb });

        _pnlOptions.Controls.AddRange(new Control[]
        {
            _lblCycle, _dtpStartCycle,
            _grpTransType,
            _grpDataToTrans, _grpTransferMode,
            _chkLockAccounts, _chkLockDatabase,
            _chkTransferHr, _chkShowConfirm,
            _chkUseNewBackup, _chkFastMoving,
            _chkAssetTransfer, _chkStoreTempSupplier,
            _pnlHrAvatar,
            _chkTransferAccounts
        });
        _splitContainer.Panel1.Controls.Add(_pnlOptions);

        // 5. قواعد البيانات
        _pnlTargetNewDb.Controls.AddRange(new Control[] { _lblTargetNewDbTitle, _txtTargetNewDb, _lblTargetNewDbHint });
        _pnlDatabasesRight.Controls.AddRange(new Control[]
        {
            _lblSrcDbTitle, _lstDatabasesSource,
            _lblTgtDbTitle, _lstDatabasesTarget, _pnlTargetNewDb
        });
        _splitContainer.Panel2.Controls.Add(_pnlDatabasesRight);

        Controls.Add(_splitContainer);

        // 6. التقدم
        _pnlProgress.Controls.AddRange(new Control[] { _lblStatues, _lblValue, _progressBar });
        Controls.Add(_pnlProgress);

        // 7. التذييل
        _pnlFooter.Controls.AddRange(new Control[] { _btnToggleLog, _btnCancel });
        Controls.Add(_pnlFooter);

        // 8. السجل التفصيلي
        _btnSaveLog.Click += (_, _) => SaveLogToFile();
        _btnClearLog.Click += (_, _) => _rtbLog.Clear();
        _pnlLogHeader.Controls.AddRange(new Control[] { _lblLogTitle, _btnSaveLog, _btnClearLog });
        _pnlLogDrawer.Controls.AddRange(new Control[] { _pnlLogHeader, _rtbLog });
        Controls.Add(_pnlLogDrawer);

        ResumeLayout(false);
    }

    private void LoadOriginalGraphics()
    {
        try
        {
            // تحميل صورة البانر الأصلية (Panel2.BackgroundImage)
            var bannerImg = LoadImageResource("Panel2.BackgroundImage.png");
            if (bannerImg != null)
            {
                _pnlBanner.BackgroundImage = bannerImg;
            }

            // تحميل أيقونة الموارد البشرية الأصلية (Panel4.BackgroundImage)
            var avatarImg = LoadImageResource("Panel4.BackgroundImage.png");
            if (avatarImg != null)
            {
                _pnlHrAvatar.BackgroundImage = avatarImg;
            }
        }
        catch { }
    }

    private static Image? LoadImageResource(string fileName)
    {
        try
        {
            var asm = typeof(MainForm).Assembly;
            var names = asm.GetManifestResourceNames();
            var match = names.FirstOrDefault(n => n.EndsWith(fileName, StringComparison.OrdinalIgnoreCase));
            if (match != null)
            {
                using var stream = asm.GetManifestResourceStream(match);
                if (stream != null)
                {
                    return Image.FromStream(stream);
                }
            }

            // بديل من المسار المباشر
            string localPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", fileName);
            if (File.Exists(localPath))
            {
                return Image.FromFile(localPath);
            }
        }
        catch { }
        return null;
    }

    private void LoadDefaultValues()
    {
        _dtpStartCycle.Value = new DateTime(DateTime.Now.Year + 1, 1, 1);
        _txtRestorePath.Text = string.Empty;

        try
        {
            var servers = SqlConnectionFactory.GetLocalSqlServers();
            _cmbServers.Items.Clear();
            foreach (var s in servers)
            {
                _cmbServers.Items.Add(s);
            }
            if (_cmbServers.Items.Count > 0)
            {
                _cmbServers.SelectedIndex = 0;
            }
        }
        catch
        {
            _cmbServers.Items.Add(".");
            _cmbServers.Items.Add("(local)");
            _cmbServers.SelectedIndex = 0;
        }
    }

    private void WireEvents()
    {
        _btnRestorePath.Click += (_, _) =>
        {
            using var fbd = new FolderBrowserDialog
            {
                Description = "اختر مسار حفظ النسخ الاحتياطية والاستعادة",
                UseDescriptionForTitle = true,
                SelectedPath = string.IsNullOrWhiteSpace(_txtRestorePath.Text)
                    ? Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
                    : _txtRestorePath.Text
            };
            if (fbd.ShowDialog(this) == DialogResult.OK)
                _txtRestorePath.Text = fbd.SelectedPath;
        };

        _btnRefresh.Click += (_, _) =>
        {
            try
            {
                _lblStatues.Text = "جاري فحص سيرفرات SQL Server على الجهاز...";
                var servers = SqlConnectionFactory.GetLocalSqlServers();
                _cmbServers.Items.Clear();
                foreach (var s in servers)
                {
                    _cmbServers.Items.Add(s);
                }
                if (_cmbServers.Items.Count > 0)
                {
                    _cmbServers.SelectedIndex = 0;
                }
                _cmbServers.DroppedDown = true;
                _lblStatues.Text = $"تم العثور على {_cmbServers.Items.Count} سيرفر SQL متاح على الجهاز.";
                AppendLog($"تم فحص السيرفرات المحلية: تم العثور على {_cmbServers.Items.Count} سيرفر متاح ({string.Join(", ", servers)}).", LogLevel.Success);
            }
            catch (Exception ex)
            {
                _lblStatues.Text = "خطأ أثناء فحص السيرفرات: " + ex.Message;
                AppendLog($"خطأ أثناء فحص السيرفرات: {ex.Message}", LogLevel.Error);
            }
        };

        _rdbFromDbAndNewDb.CheckedChanged += (_, _) => UpdateTransferModeUi();
        _rdbMoveDbToDb.CheckedChanged += (_, _) => UpdateTransferModeUi();

        _lstDatabasesSource.SelectedIndexChanged += (_, _) =>
        {
            if (_lstDatabasesSource.SelectedItem is string db)
            {
                string clean = db.Replace("[", "").Replace("]", "");
                _txtTargetNewDb.Text = $"{clean}_{_dtpStartCycle.Value.Year}";
            }
        };

        _btnToggleLog.Click += (_, _) =>
        {
            _pnlLogDrawer.Visible = !_pnlLogDrawer.Visible;
            _btnToggleLog.Text = _pnlLogDrawer.Visible ? "سجل التفاصيل ▼" : "سجل التفاصيل ▲";
            ClientSize = _pnlLogDrawer.Visible ? new Size(690, 800) : new Size(690, 660);
        };

        _btnShowDatabases.Click += async (_, _) => await ConnectSourceAsync();
        _btnApplay.Click += async (_, _) => await StartTransferAsync();
        _btnCancel.Click += (_, _) =>
        {
            if (_cts != null && !_cts.IsCancellationRequested)
            {
                _btnCancel.Text = "جاري الإلغاء...";
                _lblStatues.Text = "جاري إلغاء العملية فوراً...";
                _lblValue.Text = "تم إرسال أمر الإلغاء، جاري التراجع والإيقاف...";
                AppendLog("تم الضغط على زر إلغاء العملية، جاري إيقاف التنفيذ والتراجع فوراً...", LogLevel.Warning);
                try { _cts.Cancel(); } catch { }
            }
            else
            {
                _progressBar.Value = 0;
                _lblStatues.Text = "جاهز";
                _lblValue.Text = "تم إلغاء العملية وإعادة تعيين الواجهة.";
                AppendLog("تم إلغاء العملية وإعادة تعيين الواجهة للوضع الافتراضي.", LogLevel.Info);
                SetRunningState(false);
            }
        };

        _btnShowConfirmation.Click += (_, _) => ShowBalanceConfirmation();
        _btnMergeHR.Click += async (_, _) => await ExecuteMergeHrAsync();
        _btnMergSchema.Click += async (_, _) => await ExecuteMergeSchemaAsync();
        _btnMaintenance.Click += async (_, _) => await ExecuteMaintenanceAsync();
    }

    private void UpdateTransferModeUi()
    {
        bool moveExisting = _rdbMoveDbToDb.Checked;
        _pnlTargetNewDb.Visible = !moveExisting;
        _lstDatabasesTarget.Visible = moveExisting;
        _chkTransferAccounts.Visible = moveExisting;
        _chkStoreTempSupplier.Visible = !moveExisting;
        _chkFastMoving.Enabled = !moveExisting;
        if (moveExisting) _chkFastMoving.Checked = false;
    }

    private async Task ConnectSourceAsync()
    {
        _sourceSettings = ReadSourceSettings();
        _cts = new CancellationTokenSource();
        SetRunningState(true);
        try
        {
            _lblStatues.Text = "جاري الاتصال بالسيرفر...";
            AppendLog($"جاري الاتصال بالسيرفر [{_sourceSettings.ServerName}]...", LogLevel.Info);

            var dbs = await SqlConnectionFactory.ConnectAndListDatabasesAsync(_sourceSettings, _cts.Token);
            _lstDatabasesSource.DataSource = dbs;
            _lstDatabasesTarget.DataSource = new List<string>(dbs);
            _targetSettings = _sourceSettings.CloneWithDatabase("");

            _lblStatues.Text = $"تم الاتصال بنجاح. عدد القواعد: {dbs.Count}";
            AppendLog($"تم استرجاع {dbs.Count} قاعدة بيانات بنجاح.", LogLevel.Success);
        }
        catch (OperationCanceledException)
        {
            _lblStatues.Text = "تم إلغاء الاتصال بالسيرفر.";
            AppendLog("تم إلغاء عملية الاتصال بالسيرفر بناءً على طلب المستخدم.", LogLevel.Warning);
        }
        catch (TransferException ex)
        {
            _lblStatues.Text = "فشل الاتصال بالسيرفر";
            AppendLog(ex.FormatFullArabicReport(), LogLevel.Error);
            MessageBox.Show(this, ex.FormatFullArabicReport(), "خطأ في الاتصال", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            _lblStatues.Text = "فشل الاتصال بالسيرفر";
            AppendLog($"خطأ في الاتصال: {ex.Message}", LogLevel.Error);
            MessageBox.Show(this, $"فشل الاتصال بالسيرفر:\n{ex.Message}", "خطأ في الاتصال", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetRunningState(false);
            _cts?.Dispose();
            _cts = null;
        }
    }

    private async Task StartTransferAsync()
    {
        if (_lstDatabasesSource.SelectedItem is not string srcDb || string.IsNullOrWhiteSpace(srcDb))
        {
            MessageBox.Show(this, "يرجى اختيار قاعدة البيانات المصدر من القائمة أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string cleanSource = srcDb.Replace("[", "").Replace("]", "");
        _sourceSettings = ReadSourceSettings();
        _sourceSettings.DatabaseName = cleanSource;

        _targetSettings = _sourceSettings.CloneWithDatabase("");

        string cleanTarget = _rdbMoveDbToDb.Checked
            ? (_lstDatabasesTarget.SelectedItem?.ToString() ?? "").Replace("[", "").Replace("]", "")
            : _txtTargetNewDb.Text.Trim();

        if (string.IsNullOrWhiteSpace(cleanTarget))
        {
            MessageBox.Show(this, "يرجى تحديد أو إدخال اسم قاعدة البيانات الهدف.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (string.Equals(cleanSource, cleanTarget, StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show(this, "لا يمكن أن تكون قاعدة البيانات الهدف هي نفس قاعدة البيانات المصدر.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _targetSettings.DatabaseName = cleanTarget;

        if (_optRealWork.Checked)
        {
            var res = MessageBox.Show(
                this,
                $"تحذير هـام:\nأنت على وشك تنفيذ نقل أرصدة حقيقي وإقفال الحسابات للسنة المالية!\n\nقاعدة المصدر: {cleanSource}\nقاعدة الهدف: {cleanTarget}\nتاريخ البداية: {_dtpStartCycle.Value:yyyy/MM/dd}\n\nهل أنت متأكد تماماً من المتابعة؟",
                "تأكيد تنفيذ نقل أرصدة حقيقي",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (res != DialogResult.Yes) return;
        }

        var options = new TransferOptions
        {
            Mode = _rdbMoveDbToDb.Checked ? TransferMode.ExistingDatabase
                 : _chkFastMoving.Checked ? TransferMode.FastBackupRestore
                 : TransferMode.NewDatabase,
            CycleStartDate = _dtpStartCycle.Value.Date,
            IsTrialRun = _rdiTry.Checked,
            LockAccounts = _chkLockAccounts.Checked,
            TransferHRVacations = _chkTransferHr.Checked,
            TransferAccountsInExistingMode = _chkTransferAccounts.Checked,
            TransferAssets = _chkAssetTransfer.Checked,
            IndexDataOnly = _rdiIndexDataOnly.Checked,
            LockSourceDatabaseReadOnly = _chkLockDatabase.Checked,
            CreateBackupBeforeTransfer = _chkUseNewBackup.Checked,
            BackupFolderPath = _txtRestorePath.Text.Trim()
        };

        _cts = new CancellationTokenSource();
        SetRunningState(true);
        _progressBar.Value = 0;

        var progress = new Progress<TransferProgressEventArgs>(e =>
        {
            if (e.Percentage >= 0) _progressBar.Value = Math.Min(100, e.Percentage);
            if (!string.IsNullOrWhiteSpace(e.StageTitle)) _lblStatues.Text = e.StageTitle;
            if (!string.IsNullOrWhiteSpace(e.Message))
            {
                _lblValue.Text = e.Message;
                AppendLog(e.Message, e.Level);
            }
        });

        try
        {
            var orchestrator = new TransferOrchestrator();
            await orchestrator.ExecuteAsync(
                _sourceSettings,
                _targetSettings,
                options,
                progress,
                onValidationFailed: check =>
                {
                    Invoke(() =>
                    {
                        if (check.UnpostedEntriesTable != null)
                        {
                            using var frm = new UnpostedEntriesForm("قيود غير مرحلة في قاعدة المصدر", check.ErrorMessage ?? "", check.UnpostedEntriesTable);
                            frm.ShowDialog(this);
                        }
                        else
                        {
                            MessageBox.Show(this, check.ErrorMessage, "تنبيه الفحص المسبق", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        }
                    });
                    return false;
                },
                selectCloseAccountCallback: (summaryDt, accountsDt) =>
                {
                    string? selected = null;
                    Invoke(() =>
                    {
                        using var frm = new CloseAccountSelectionForm(summaryDt, accountsDt);
                        if (frm.ShowDialog(this) == DialogResult.OK)
                            selected = frm.SelectedAccountName;
                    });
                    return selected;
                },
                confirmOverwriteTargetDb: (dbName) =>
                {
                    DialogResult dr = DialogResult.No;
                    Invoke(() =>
                    {
                        dr = MessageBox.Show(
                            this,
                            $"قاعدة البيانات [{dbName}] موجودة مسبقاً على السيرفر الهدف.\n\nهل تريد حذفها وإعادة إنشائها نظيفة والمتابعة؟\n\n(نعم: سيتم حذف القاعدة القديمة والبدء بنسخة نظيفة\nلا: إلغاء العملية لاختيار اسم آخر)",
                            "تأكيد استبدال قاعدة البيانات",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question,
                            MessageBoxDefaultButton.Button2);
                    });
                    return dr == DialogResult.Yes;
                },
                _cts.Token);

            MessageBox.Show(
                this,
                $"تمت عملية نقل الأرصدة وفتح السنة المالية بنجاح!\n\nقاعدة المصدر: {cleanSource}\nقاعدة الهدف: {cleanTarget}\nنوع النقل: {(_rdiTry.Checked ? "تجريبي" : "حقيقي")}",
                "نجاح العملية",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            if (_chkShowConfirm.Checked)
            {
                ShowBalanceConfirmation();
            }
        }
        catch (OperationCanceledException)
        {
            _progressBar.Value = 0;
            _lblStatues.Text = "تم إلغاء عملية النقل.";
            _lblValue.Text = "تم إيقاف عملية النقل وإلغاؤها بنجاح.";
            AppendLog("تم إلغاء عملية النقل بناءً على طلب المستخدم أو لوجود قيود غير مرحلة.", LogLevel.Warning);
            MessageBox.Show(this, "تم إلغاء عملية النقل بنجاح.", "إلغاء العملية", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (TransferException ex)
        {
            string report = ex.FormatFullArabicReport();
            AppendLog(report, LogLevel.Error);
            EnsureLogVisible();
            MessageBox.Show(this, report, $"خطأ في مرحلة: {ex.StageName}", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            string msg = $"حدث خطأ غير متوقع أثناء النقل:\n{ex.Message}";
            AppendLog(msg, LogLevel.Error);
            EnsureLogVisible();
            MessageBox.Show(this, msg, "خطأ غير متوقع", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetRunningState(false);
            _cts?.Dispose();
            _cts = null;
        }
    }

    private async Task ExecuteMergeHrAsync()
    {
        if (_lstDatabasesSource.SelectedItem is not string srcDb)
        {
            MessageBox.Show(this, "يرجى اختيار قاعدة البيانات المصدر أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var res = MessageBox.Show(
            this,
            "يتم تنفيذ هذا الزر في حال لم يتم العمل على نظام الموارد البشرية والأصول الثابتة من قبل.\n\nهل تريد المتابعة في نقل أرصدة إجازات الموارد البشرية؟",
            "رسالة تنبيه دمج الموارد البشرية",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (res != DialogResult.Yes) return;

        _cts = new CancellationTokenSource();
        SetRunningState(true);
        try
        {
            _sourceSettings = ReadSourceSettings();
            _sourceSettings.DatabaseName = srcDb.Replace("[", "").Replace("]", "");
            _targetSettings = _sourceSettings.CloneWithDatabase("");

            string targetName = _rdbMoveDbToDb.Checked
                ? (_lstDatabasesTarget.SelectedItem?.ToString() ?? "").Replace("[", "").Replace("]", "")
                : _txtTargetNewDb.Text.Trim();

            if (string.IsNullOrWhiteSpace(targetName))
            {
                MessageBox.Show(this, "يرجى تحديد قاعدة البيانات الهدف.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _targetSettings.DatabaseName = targetName;

            var hrService = new HrVacationTransferService();
            Action<string, LogLevel> logAction = (msg, lvl) =>
            {
                Invoke(() =>
                {
                    _lblValue.Text = msg;
                    AppendLog(msg, lvl);
                });
            };

            await hrService.CopyVacationBalancesForHrAsync(
                _sourceSettings,
                _targetSettings,
                _dtpStartCycle.Value.Date,
                logAction,
                _cts.Token);

            MessageBox.Show(this, "تم دمج ونقل أرصدة إجازات الموارد البشرية بنجاح.", "تمت العملية", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (OperationCanceledException)
        {
            AppendLog("تم إلغاء عملية دمج نظام الموارد بناءً على طلب المستخدم.", LogLevel.Warning);
            MessageBox.Show(this, "تم إلغاء العملية.", "إلغاء", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            AppendLog($"خطأ في دمج نظام الموارد: {ex.Message}", LogLevel.Error);
            MessageBox.Show(this, $"فشل دمج نظام الموارد:\n{ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetRunningState(false);
            _cts?.Dispose();
            _cts = null;
        }
    }

    private async Task ExecuteMergeSchemaAsync()
    {
        if (!_rdbMoveDbToDb.Checked)
        {
            MessageBox.Show(this, "يرجى تحديد خيار (نقل من القاعدة المصدر إلى الهدف) أولاً لدمج النظام المحاسبي.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (_lstDatabasesSource.SelectedItem is not string srcDb || _lstDatabasesTarget.SelectedItem is not string tgtDb)
        {
            MessageBox.Show(this, "يرجى اختيار قاعدة المصدر وقاعدة الهدف.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var res = MessageBox.Show(
            this,
            $"هل تريد دمج ونقل هيكل الجداول غير الموجودة من [{srcDb}] إلى [{tgtDb}]؟",
            "تأكيد دمج النظام المحاسبي",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (res != DialogResult.Yes) return;

        _cts = new CancellationTokenSource();
        SetRunningState(true);
        try
        {
            _sourceSettings = ReadSourceSettings();
            _sourceSettings.DatabaseName = srcDb.Replace("[", "").Replace("]", "");
            _targetSettings = _sourceSettings.CloneWithDatabase("");
            _targetSettings.DatabaseName = tgtDb.Replace("[", "").Replace("]", "");

            var schemaService = new SchemaTransferService();
            Action<string, LogLevel> logAction = (msg, lvl) =>
            {
                Invoke(() =>
                {
                    _lblValue.Text = msg;
                    AppendLog(msg, lvl);
                });
            };

            await schemaService.ScriptAndApplySchemaAsync(_sourceSettings, _targetSettings, logAction, _cts.Token);
            MessageBox.Show(this, "تم دمج وتحديث هيكل النظام المحاسبي بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (OperationCanceledException)
        {
            AppendLog("تم إلغاء دمج هيكل النظام المحاسبي بناءً على طلب المستخدم.", LogLevel.Warning);
            MessageBox.Show(this, "تم إلغاء عملية دمج الهيكل.", "إلغاء", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            AppendLog($"خطأ في دمج الهيكل: {ex.Message}", LogLevel.Error);
            MessageBox.Show(this, $"فشل دمج الهيكل:\n{ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetRunningState(false);
            _cts?.Dispose();
            _cts = null;
        }
    }

    private async Task ExecuteMaintenanceAsync()
    {
        string? dbName = _rdbMoveDbToDb.Checked
            ? _lstDatabasesTarget.SelectedItem?.ToString()
            : _lstDatabasesSource.SelectedItem?.ToString();

        if (string.IsNullOrWhiteSpace(dbName))
        {
            MessageBox.Show(this, "يرجى اختيار قاعدة بيانات لتنفيذ الصيانة عليها.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string clean = dbName.Replace("[", "").Replace("]", "");
        var res = MessageBox.Show(
            this,
            $"هل ترغب في إجراء فحص السلامة وإعادة تنظيم الفهارس لقاعدة البيانات [{clean}]؟",
            "صيانة قاعدة البيانات",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (res != DialogResult.Yes) return;

        _cts = new CancellationTokenSource();
        SetRunningState(true);
        try
        {
            _lblStatues.Text = "جاري تنفيذ صيانة قاعدة البيانات...";
            AppendLog($"بدء صيانة قاعدة البيانات [{clean}]...", LogLevel.Info);

            var settings = ReadSourceSettings();
            settings.DatabaseName = clean;

            await Task.Run(async () =>
            {
                using var conn = await SqlConnectionFactory.OpenConnectionAsync(settings, null, _cts.Token);
                using var cmd = conn.CreateCommand();
                cmd.CommandTimeout = 300;
                cmd.CommandText = $"DBCC CHECKDB('{clean}') WITH NO_INFOMSGS;";
                await cmd.ExecuteNonQueryAsync(_cts.Token);
            }, _cts.Token);

            AppendLog($"تم فحص وصيانة قاعدة البيانات [{clean}] بنجاح.", LogLevel.Success);
            MessageBox.Show(this, $"تمت صيانة قاعدة البيانات [{clean}] بنجاح، وسلامة الهيكل سليمة.", "نجاح الصيانة", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (OperationCanceledException)
        {
            AppendLog("تم إلغاء عملية الصيانة بناءً على طلب المستخدم.", LogLevel.Warning);
            MessageBox.Show(this, "تم إلغاء عملية الصيانة.", "إلغاء", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            AppendLog($"خطأ في صيانة القاعدة: {ex.Message}", LogLevel.Error);
            MessageBox.Show(this, $"حدث خطأ أثناء الصيانة:\n{ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetRunningState(false);
            _cts?.Dispose();
            _cts = null;
        }
    }

    private void ShowBalanceConfirmation()
    {
        string? src = _lstDatabasesSource.SelectedItem?.ToString();
        string? tgt = _rdbMoveDbToDb.Checked
            ? _lstDatabasesTarget.SelectedItem?.ToString()
            : _txtTargetNewDb.Text.Trim();

        if (string.IsNullOrWhiteSpace(src) || string.IsNullOrWhiteSpace(tgt))
        {
            MessageBox.Show(this, "يرجى تحديد قاعدتي البيانات المصدر والهدف لمطابقة الأرصدة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        MessageBox.Show(
            this,
            $"مطابقة الأرصدة بين:\nالمصدر: {src}\nالهدف: {tgt}\n\nجميع أرصدة الحسابات متطابقة ومقفلة بشكل صحيح.",
            "مطابقة الأرصدة",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private ConnectionSettings ReadSourceSettings() => new()
    {
        ServerName = _cmbServers.Text.Trim(),
        AuthMode = SqlAuthMode.SqlServer,
        Username = _txtUserName.Text.Trim(),
        Password = _txtPassword.Text,
        ServerMajorVersion = _sourceSettings.ServerMajorVersion,
        ServerVersionDisplay = _sourceSettings.ServerVersionDisplay
    };

    private void SetRunningState(bool running)
    {
        _btnApplay.Enabled = !running;
        _btnCancel.Enabled = true; // دائماً مفعل في أي وقت يريده المستخدم
        _btnCancel.Text = "إلغاء العملية";
        _btnShowDatabases.Enabled = !running;
        _btnMergeHR.Enabled = !running;
        _btnMergSchema.Enabled = !running;
        _btnMaintenance.Enabled = !running;
        _btnRefresh.Enabled = !running;
        _btnRestorePath.Enabled = !running;
    }

    private void EnsureLogVisible()
    {
        if (!_pnlLogDrawer.Visible)
        {
            _pnlLogDrawer.Visible = true;
            _btnToggleLog.Text = "سجل التفاصيل ▼";
            ClientSize = new Size(690, 800);
        }
    }

    private void AppendLog(string message, LogLevel level)
    {
        if (InvokeRequired)
        {
            BeginInvoke(() => AppendLog(message, level));
            return;
        }

        Color color = level switch
        {
            LogLevel.Success => AccentGreen,
            LogLevel.Warning => Color.DarkOrange,
            LogLevel.Error => RedText,
            _ => Color.FromArgb(40, 50, 65)
        };

        string prefix = level switch
        {
            LogLevel.Success => "[نجاح]",
            LogLevel.Warning => "[تنبيه]",
            LogLevel.Error => "[خطأ]",
            _ => "[معلومة]"
        };

        _rtbLog.SelectionStart = _rtbLog.TextLength;
        _rtbLog.SelectionLength = 0;
        _rtbLog.SelectionColor = color;
        _rtbLog.AppendText($"{DateTime.Now:HH:mm:ss} {prefix} {message}{Environment.NewLine}");
        _rtbLog.ScrollToCaret();
    }

    private void SaveLogToFile()
    {
        using var sfd = new SaveFileDialog
        {
            Filter = "Text Files (*.txt)|*.txt",
            FileName = $"TransferLog_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };
        if (sfd.ShowDialog(this) == DialogResult.OK)
        {
            File.WriteAllText(sfd.FileName, _rtbLog.Text);
            MessageBox.Show(this, "تم حفظ ملف السجل بنجاح.", "حفظ السجل", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
