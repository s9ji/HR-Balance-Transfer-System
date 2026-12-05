using System.Data;
using TransferBalanceHR.Models;

namespace TransferBalanceHR.Services;

public sealed class TransferOrchestrator
{
    private readonly SchemaTransferService _schemaService = new();
    private readonly DataTransferService _dataService = new();
    private readonly AccountingTransferService _accountingService = new();
    private readonly HrVacationTransferService _hrService = new();

    public async Task ExecuteAsync(
        ConnectionSettings source,
        ConnectionSettings target,
        TransferOptions options,
        IProgress<TransferProgressEventArgs> progress,
        Func<PreCheckResult, bool> onValidationFailed,
        Func<DataTable, DataTable, string?> selectCloseAccountCallback,
        Func<string, bool>? confirmOverwriteTargetDb,
        CancellationToken ct)
    {
        void Report(int pct, string stage, string msg, LogLevel level = LogLevel.Info)
        {
            progress.Report(new TransferProgressEventArgs
            {
                Percentage = pct,
                StageTitle = stage,
                Message = msg,
                Level = level
            });
        }

        void Log(string msg, LogLevel level) => Report(-1, string.Empty, msg, level);

        if (string.IsNullOrWhiteSpace(source.DatabaseName))
            throw new TransferException("التحقق من المدخلات", "يرجى اختيار قاعدة البيانات المصدر أولاً.");

        if (string.IsNullOrWhiteSpace(target.DatabaseName))
            throw new TransferException("التحقق من المدخلات", "يرجى تحديد اسم قاعدة البيانات الهدف.");

        if (SqlConnectionFactory.IsSameServer(source, target) &&
            string.Equals(source.DatabaseName.Trim(), target.DatabaseName.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            throw new TransferException("التحقق من المدخلات", "لا يمكن أن تكون قاعدة البيانات المصدر والهدف هي نفس القاعدة على نفس السيرفر.");
        }

        bool newTargetDatabaseCreated = false;
        string? createdDatabaseName = null;

        try
        {
            Report(5, "الفحص المسبق", $"بدء العملية ({source.ServerVersionDisplay} ← {target.ServerVersionDisplay})...");

            if (options.TransferAssets && !options.IndexDataOnly)
            {
                var assetHistory = await SqlConnectionFactory.ExecuteScalarAsync(source,
                    "SELECT OBJECT_ID(N'dbo.tblFixnew_AssetHistoryProcessDetails', N'U')",
                    source.DatabaseName, ct);
                if (assetHistory is not null and not DBNull)
                {
                    throw new TransferException("نقل الأصول",
                        "ترحيل الأرصدة الافتتاحية للأصول متاح في نسخة Visual Basic. استخدمها إذا كان النقل يشمل أرصدة الأصول.");
                }
            }

            // 1. الفحص المسبق (في وضع إنشاء قاعدة جديدة أو النقل السريع وعند نقل كافة البيانات)
            ct.ThrowIfCancellationRequested();
            if (options.Mode != TransferMode.ExistingDatabase && !options.IndexDataOnly)
            {
                var check = await _accountingService.ValidatePreConditionsAsync(source, options.CopyBalanceDate, Log, ct);
                if (!check.IsValid)
                {
                    bool ignore = onValidationFailed(check);
                    if (!ignore)
                        throw new OperationCanceledException(check.ErrorMessage ?? "تم إلغاء عملية النقل لوجود قيود غير مرحلة.");
                }
            }

            // 2. نسخة احتياطية اختيارية قبل النقل
            ct.ThrowIfCancellationRequested();
            if (options.CreateBackupBeforeTransfer && options.Mode != TransferMode.FastBackupRestore)
            {
                Report(15, "النسخ الاحتياطي", "جاري أخذ نسخة احتياطية قبل البدء...");
                string tag = options.IsTrialRun ? "TRY" : "PROD";
                await _schemaService.BackupDatabaseAsync(source, options.BackupFolderPath, tag, Log, ct);
            }

            // 3. تجهيز القاعدة الهدف وبناء الهيكل
            ct.ThrowIfCancellationRequested();
            if (options.Mode == TransferMode.FastBackupRestore)
            {
                Report(30, "النقل السريع", "جاري تنفيذ النقل السريع عبر النسخ الاحتياطي والاستعادة...");
                await _schemaService.FastBackupRestoreTransferAsync(source, target, options, Log, ct);
            }
            else if (options.Mode == TransferMode.NewDatabase)
            {
                Report(25, "إنشاء القاعدة الجديدة", $"جاري إنشاء قاعدة البيانات [{target.DatabaseName}]...");
                await _schemaService.CreateTargetDatabaseAsync(
                    target,
                    target.DatabaseName,
                    options.NewDatabaseDataFolderPath,
                    confirmOverwriteTargetDb,
                    Log,
                    ct);

                newTargetDatabaseCreated = true;
                createdDatabaseName = target.DatabaseName;

                ct.ThrowIfCancellationRequested();
                Report(40, "بناء هيكل القاعدة", "جاري توليد وتطبيق الجداول والدوال والعروض والإجراءات...");
                await _schemaService.ScriptAndApplySchemaAsync(source, target, Log, ct);
            }
            else if (options.Mode == TransferMode.ExistingDatabase)
            {
                Report(25, "فحص بنية القاعدة الهدف", "جاري التحقق من وجود جداول الموارد البشرية وتوليد أي جداول غير موجودة...");
                await _schemaService.TransferTablesSchemaAsync(source, target, Log, ct);
            }

            // 4. نقل بيانات الأدلة والجداول الأساسية
            ct.ThrowIfCancellationRequested();
            if (options.Mode != TransferMode.FastBackupRestore)
            {
                Report(60, "نقل الأدلة والبيانات الأساسية", "جاري نقل جداول الأدلة والموظفين والأصول...");
                await _dataService.TransferMasterAndIndexDataAsync(source, target, options, Log, ct);
            }

            // 5. الإقفال ونقل الأرصدة
            ct.ThrowIfCancellationRequested();
            if (!options.IndexDataOnly)
            {
                if (options.Mode != TransferMode.ExistingDatabase)
                {
                    if (options.LockAccounts)
                    {
                        Report(70, "إقفال المصروفات والإيرادات", "جاري تنفيذ قيود فوارق العملة وإقفال المصروفات والإيرادات...");
                        bool closed = await _accountingService.CloseAccountsAsync(source, options.CopyBalanceDate, selectCloseAccountCallback, Log, ct);
                        if (!closed)
                            throw new TransferException("إقفال الحسابات", "توقفت العملية لعدم اختيار حساب الإقفال.");
                    }

                    ct.ThrowIfCancellationRequested();
                    Report(75, "نقل أرصدة الحسابات", "جاري نقل الأرصدة الافتتاحية للحسابات...");
                    await _accountingService.CopyAccountsBalancesAsync(source, target, options.CopyBalanceDate, Log, ct);
                }
                else if (options.TransferAccountsInExistingMode)
                {
                    ct.ThrowIfCancellationRequested();
                    Report(75, "نقل أرصدة الحسابات", "جاري نقل الأرصدة الافتتاحية للحسابات إلى القاعدة الهدف...");
                    await _accountingService.CopyAccountsBalancesAsync(source, target, options.CopyBalanceDate, Log, ct);
                }

                if (options.TransferHRVacations)
                {
                    ct.ThrowIfCancellationRequested();
                    Report(83, "نقل أرصدة الإجازات", "جاري احتساب ونقل أرصدة إجازات الموظفين...");
                    await _hrService.CopyVacationBalancesForHrAsync(source, target, options.CycleStartDate, Log, ct);
                }
            }

            // 6. القوادح والعلاقات
            ct.ThrowIfCancellationRequested();
            if (options.Mode == TransferMode.NewDatabase)
            {
                Report(90, "القوادح (Triggers)", "جاري نقل القوادح إلى القاعدة الجديدة...");
                await _schemaService.TransferTriggersAsync(source, target, Log, ct);

                ct.ThrowIfCancellationRequested();
                Report(95, "العلاقات (Foreign Keys)", "جاري بناء العلاقات بين الجداول...");
                await _schemaService.TransferForeignKeysAsync(source, target, Log, ct);
            }
            else if (options.Mode == TransferMode.ExistingDatabase)
            {
                Report(95, "العلاقات (Foreign Keys)", "جاري ربط علاقات جداول الموارد البشرية والأصول في القاعدة الهدف...");
                await _schemaService.TransferForeignKeysAsync(source, target, Log, ct);
            }

            // 7. قفل القاعدة المصدر للقراءة فقط إذا طلب المستخدم
            ct.ThrowIfCancellationRequested();
            if (options.LockSourceDatabaseReadOnly)
            {
                Report(98, "تأمين المصدر", "جاري تعيين القاعدة المصدر لوضع القراءة فقط...");
                await _schemaService.SetDatabaseReadOnlyAsync(source, source.DatabaseName, true, Log, ct);
            }

            // اكتملت العملية بنسبة 100% بنجاح
            newTargetDatabaseCreated = false;
            Report(100, "اكتمل النقل", "تمت عملية نقل الأرصدة وفتح السنة المالية الجديدة بنجاح!", LogLevel.Success);
        }
        catch (Exception)
        {
            if (newTargetDatabaseCreated && !string.IsNullOrWhiteSpace(createdDatabaseName))
            {
                try
                {
                    Log($"[تراجع تلقائي] لم تكتمل عملية النقل بنسبة 100% (بسبب خطأ أو إلغاء)، جاري حذف قاعدة البيانات الهدف غير المكتملة [{createdDatabaseName}]...", LogLevel.Warning);
                    await _schemaService.DropDatabaseIfExistsAsync(target, createdDatabaseName, CancellationToken.None);
                    Log($"تم حذف قاعدة البيانات غير المكتملة [{createdDatabaseName}] بنجاح لضمان عدم بقاء أي بيانات ناقصة.", LogLevel.Info);
                }
                catch (Exception dropEx)
                {
                    Log($"تحذير: تعذر حذف قاعدة البيانات غير المكتملة [{createdDatabaseName}]: {dropEx.Message}", LogLevel.Warning);
                }
            }
            throw;
        }
    }
}
