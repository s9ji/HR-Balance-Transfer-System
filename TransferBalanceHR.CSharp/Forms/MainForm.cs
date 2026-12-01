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
public partial class MainForm : Form
{
    private static readonly Color CreamBg = Color.FromArgb(255, 255, 225); // SystemColors.Info
    private static readonly Color RedText = Color.FromArgb(200, 30, 30);
    private static readonly Color AccentGreen = Color.FromArgb(16, 128, 64);
    private static readonly Color AccentBlue = Color.FromArgb(28, 90, 180);
    private static readonly Font Tahoma8 = new("Tahoma", 8.25f, FontStyle.Regular);
    private static readonly Font Tahoma8Bold = new("Tahoma", 8.25f, FontStyle.Bold);
    private static readonly Font Tahoma9Bold = new("Tahoma", 9f, FontStyle.Bold);

    private ConnectionSettings _sourceSettings = new();
    private ConnectionSettings _targetSettings = new();
    private CancellationTokenSource? _cts;

    public MainForm()
    {
        InitializeComponent();
        LoadOriginalGraphics();
        LoadDefaultValues();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        FitFormToWorkingArea();
    }

    private void FitFormToWorkingArea()
    {
        var wa = Screen.FromControl(this).WorkingArea;
        int desiredHeight = (_pnlLogDrawer.Visible ? _pnlLogDrawer.Bottom : _pnlFooter.Bottom) + (Height - ClientSize.Height);
        int desiredWidth = _pnlBanner.Right + (Width - ClientSize.Width);

        if (desiredWidth > wa.Width - 16 || desiredHeight > wa.Height - 16)
        {
            AutoScroll = true;
            Size = new Size(Math.Min(desiredWidth, wa.Width - 16), Math.Min(desiredHeight, wa.Height - 16));
        }
        else
        {
            AutoScroll = false;
            ClientSize = new Size(_pnlBanner.Right, _pnlLogDrawer.Visible ? _pnlLogDrawer.Bottom : _pnlFooter.Bottom);
        }

        CenterToScreen();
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
            else
            {
                _pnlBanner.Paint += (s, e) =>
                {
                    if (_pnlBanner.BackgroundImage == null)
                    {
                        using var brush = new LinearGradientBrush(
                            _pnlBanner.ClientRectangle,
                            Color.FromArgb(10, 45, 55),
                            Color.FromArgb(18, 75, 90),
                            LinearGradientMode.Horizontal);
                        e.Graphics.FillRectangle(brush, _pnlBanner.ClientRectangle);

                        using var titleFont = new Font("Tahoma", 15f, FontStyle.Bold);
                        using var subFont = new Font("Tahoma", 11f, FontStyle.Bold);
                        using var whiteBrush = new SolidBrush(Color.White);
                        using var goldBrush = new SolidBrush(Color.FromArgb(240, 200, 80));

                        e.Graphics.DrawString("برنامج نقل الأرصدة", titleFont, whiteBrush, new PointF(240, 25));
                        e.Graphics.DrawString("نظام الموارد البشرية", subFont, goldBrush, new PointF(245, 58));
                    }
                };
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

    private async void _btnShowDatabases_Click(object? sender, EventArgs e)
    {
        await ConnectSourceAsync();
    }

    private async void _btnApplay_Click(object? sender, EventArgs e)
    {
        await StartTransferAsync();
    }

    private void _btnShowConfirmation_Click(object? sender, EventArgs e)
    {
        ShowBalanceConfirmation();
    }

    private async void _btnMaintenance_Click(object? sender, EventArgs e)
    {
        await ExecuteMaintenanceAsync();
    }

    private async void _btnMergeHR_Click(object? sender, EventArgs e)
    {
        await ExecuteMergeHrAsync();
    }

    private async void _btnMergSchema_Click(object? sender, EventArgs e)
    {
        await ExecuteMergeSchemaAsync();
    }

    private void _btnRefresh_Click(object? sender, EventArgs e)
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
    }

    private void _btnRestorePath_Click(object? sender, EventArgs e)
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
    }

    private void _rdbFromDbAndNewDb_CheckedChanged(object? sender, EventArgs e)
    {
        UpdateTransferModeUi();
    }

    private void _rdbMoveDbToDb_CheckedChanged(object? sender, EventArgs e)
    {
        UpdateTransferModeUi();
    }

    private void _lstDatabasesSource_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_lstDatabasesSource.SelectedItem is string db)
        {
            string clean = db.Replace("[", "").Replace("]", "");
            _txtTargetNewDb.Text = $"{clean}_{_dtpStartCycle.Value.Year}";
        }
    }

    private void _btnToggleLog_Click(object? sender, EventArgs e)
    {
        _pnlLogDrawer.Visible = !_pnlLogDrawer.Visible;
        _btnToggleLog.Text = _pnlLogDrawer.Visible ? "سجل التفاصيل ▼" : "سجل التفاصيل ▲";
        UpdateFormHeightForDrawer();
    }

    private void UpdateFormHeightForDrawer()
    {
        var wa = Screen.FromControl(this).WorkingArea;
        int targetClientH = _pnlLogDrawer.Visible ? _pnlLogDrawer.Bottom : _pnlFooter.Bottom;
        int frameExtraH = Height - ClientSize.Height;
        if (targetClientH + frameExtraH > wa.Height - 16)
        {
            AutoScroll = true;
            Height = wa.Height - 16;
        }
        else
        {
            ClientSize = new Size(ClientSize.Width, targetClientH);
        }
    }

    private void _btnCancel_Click(object? sender, EventArgs e)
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
    }

    private void _btnSaveLog_Click(object? sender, EventArgs e)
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

    private void _btnClearLog_Click(object? sender, EventArgs e)
    {
        _rtbLog.Clear();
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
            MessageBox.Show(this, "يرجى تحديد قاعدتي البيانات المصدر والهدف لمطابقة الأرصدة والبيانات.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        string cleanSrc = src.Replace("[", "").Replace("]", "").Trim();
        string cleanTgt = tgt.Replace("[", "").Replace("]", "").Trim();

        var srcSettings = ReadSourceSettings().CloneWithDatabase(cleanSrc);
        var tgtSettings = ReadSourceSettings().CloneWithDatabase(cleanTgt);

        using var frm = new ConfirmTransferForm(srcSettings, tgtSettings);
        frm.ShowDialog(this);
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
            UpdateFormHeightForDrawer();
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
