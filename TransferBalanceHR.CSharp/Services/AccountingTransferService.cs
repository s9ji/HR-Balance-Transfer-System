using System.Data;
using Microsoft.Data.SqlClient;
using TransferBalanceHR.Models;

namespace TransferBalanceHR.Services;

public sealed class PreCheckResult
{
    public bool IsValid { get; init; }
    public string? ErrorMessage { get; init; }
    public bool HasUnpostedAccounting { get; init; }
    public bool HasUnpostedInventory { get; init; }
    public DataTable? UnpostedEntriesTable { get; init; }
}

public sealed class AccountingTransferService
{
    public async Task<PreCheckResult> ValidatePreConditionsAsync(
        ConnectionSettings source,
        DateTime copyBalanceDate,
        Action<string, LogLevel> log,
        CancellationToken ct = default)
    {
        log("جاري فحص القيود المحاسبية غير المرحلة...", LogLevel.Info);

        var unpostedAcc = await SqlConnectionFactory.ExecuteDataTableAsync(source, @"
SELECT DISTINCT D.DocumentName AS [المستند], E.RecordNumber AS [الرقم], E.TheDate AS [التاريخ], E.EnterTime AS [وقت الادخال], B.BranchName AS [الفرع]
FROM tblEntries E
INNER JOIN tblDocuments D ON D.ID = E.DocumentID
INNER JOIN tblBranches B ON E.BranchID = B.ID
INNER JOIN tblEntriesDetails ED ON ED.ParentID = E.ID
WHERE ISNULL(E.Debited, 0) = 0 AND E.TheDate < @dt", source.DatabaseName, ct,
            new SqlParameter("@dt", copyBalanceDate.Date));

        if (unpostedAcc.Rows.Count > 0)
        {
            return new PreCheckResult
            {
                IsValid = false,
                HasUnpostedAccounting = true,
                UnpostedEntriesTable = unpostedAcc,
                ErrorMessage = $"يوجد ({unpostedAcc.Rows.Count}) قيود محاسبية لم يتم ترحيلها حتى الآن. يجب ترحيل كافة القيود المحاسبية قبل نقل الأرصدة."
            };
        }

        log("جاري فحص القيود المخزنية غير المرحلة...", LogLevel.Info);
        var hasInvView = await SqlConnectionFactory.ExecuteScalarAsync(
            source, "SELECT OBJECT_ID('dbo.vewInv_DocumentsUnDebited', 'V')", source.DatabaseName, ct);

        if (hasInvView != null && hasInvView != DBNull.Value)
        {
            var unpostedInv = await SqlConnectionFactory.ExecuteDataTableAsync(source, @"
SELECT DISTINCT vew.DocumentName AS [المستند], vew.TheNumber AS [الرقم], vew.TheDate AS [التاريخ], vew.Total AS [الإجمالي], vew.EnterTime AS [وقت الادخال], B.BranchName AS [الفرع]
FROM vewInv_DocumentsUnDebited vew
INNER JOIN tblBranches B ON vew.BranchID = B.ID
WHERE vew.TheDate < @dt", source.DatabaseName, ct,
                new SqlParameter("@dt", copyBalanceDate.Date));

            if (unpostedInv.Rows.Count > 0)
            {
                return new PreCheckResult
                {
                    IsValid = false,
                    HasUnpostedInventory = true,
                    UnpostedEntriesTable = unpostedInv,
                    ErrorMessage = $"يوجد ({unpostedInv.Rows.Count}) قيود مخزنية لم يتم ترحيلها حتى الآن. يجب ترحيل كافة القيود المخزنية قبل نقل الأرصدة."
                };
            }
        }

        log("جاري فحص تواريخ القيود المحاسبية والمخزنية...", LogLevel.Info);
        var maxEntryDateObj = await SqlConnectionFactory.ExecuteScalarAsync(
            source, "SELECT MAX(TheDate) FROM tblEntries", source.DatabaseName, ct);

        if (maxEntryDateObj != null && maxEntryDateObj != DBNull.Value)
        {
            DateTime maxEntryDate = Convert.ToDateTime(maxEntryDateObj).Date;
            if (maxEntryDate > copyBalanceDate.Date.AddDays(1))
            {
                return new PreCheckResult
                {
                    IsValid = false,
                    ErrorMessage = $"لا يمكن تنفيذ نقل الأرصدة: يوجد قيد محاسبي بتاريخ ({maxEntryDate:yyyy-MM-dd}) بعد تاريخ بداية السنة المالية الجديدة ({copyBalanceDate.AddDays(1):yyyy-MM-dd})."
                };
            }
        }

        var hasInvTable = await SqlConnectionFactory.ExecuteScalarAsync(
            source, "SELECT OBJECT_ID('dbo.tblInv_ItemsEntries', 'U')", source.DatabaseName, ct);
        if (hasInvTable != null && hasInvTable != DBNull.Value)
        {
            var maxInvDateObj = await SqlConnectionFactory.ExecuteScalarAsync(
                source, "SELECT MAX(TheDate) FROM tblInv_ItemsEntries", source.DatabaseName, ct);

            if (maxInvDateObj != null && maxInvDateObj != DBNull.Value)
            {
                DateTime maxInvDate = Convert.ToDateTime(maxInvDateObj).Date;
                if (maxInvDate > copyBalanceDate.Date.AddDays(1))
                {
                    return new PreCheckResult
                    {
                        IsValid = false,
                        ErrorMessage = $"لا يمكن تنفيذ نقل الأرصدة: يوجد قيد مخزني بتاريخ ({maxInvDate:yyyy-MM-dd}) بعد تاريخ بداية السنة المالية الجديدة ({copyBalanceDate.AddDays(1):yyyy-MM-dd})."
                    };
                }
            }
        }

        log("اكتمل الفحص المسبق بنجاح: جميع القيود مرحلة والتواريخ سليمة.", LogLevel.Success);
        return new PreCheckResult { IsValid = true };
    }

    public async Task<bool> CloseAccountsAsync(
        ConnectionSettings source,
        DateTime copyBalanceDate,
        Func<DataTable, DataTable, string?> selectCloseAccountCallback,
        Action<string, LogLevel> log,
        CancellationToken ct = default)
    {
        log("جاري ترحيل قيود فوارق إعادة تقييم العملات الأجنبية...", LogLevel.Info);
        await RunCurrencyDiffEntriesAsync(source, copyBalanceDate, log, ct);

        log("جاري تحديث بيانات الفروع والمستخدمين في تفاصيل القيود...", LogLevel.Info);
        await SqlConnectionFactory.ExecuteNonQueryAsync(source, @"
UPDATE tblEntriesDetails
SET PrevRowVersion = RowVersion,
    BranchID = (SELECT BranchID FROM tblEntries WHERE tblEntries.ID = tblEntriesDetails.ParentID),
    UserID = (SELECT UserID FROM tblEntries WHERE tblEntries.ID = tblEntriesDetails.ParentID)
WHERE BranchID IS NULL;", source.DatabaseName, ct);

        var summaryDt = await SqlConnectionFactory.ExecuteDataTableAsync(source, @"
SELECT [اسم الحساب], SUM(دائن) AS دائن, SUM(مدين) AS مدين, العملة, SUM([دائن محلي]) AS [دائن بالمحلي], SUM([مدين محلي]) AS [مدين بالمحلي], الفرع
FROM (
    SELECT
        CASE WHEN Amount > 0 THEN Amount END AS دائن,
        CASE WHEN Amount < 0 THEN ABS(Amount) END AS مدين,
        CurrencyName AS العملة,
        CASE WHEN MCAmount > 0 THEN MCAmount END AS [دائن محلي],
        CASE WHEN MCAmount < 0 THEN ABS(MCAmount) END AS [مدين محلي],
        AccountName AS [اسم الحساب],
        BranchName AS الفرع
    FROM vewMain
    WHERE TheDate <= @dt
      AND AccountID IN (SELECT ID FROM tblAccounts WHERE FatherNumber LIKE '3%' OR (FatherNumber LIKE '4%' AND AccountType = N'فرعي'))
) q
GROUP BY الفرع, [اسم الحساب], العملة
HAVING SUM(دائن) <> 0 OR SUM(مدين) <> 0
ORDER BY الفرع, [اسم الحساب], العملة", source.DatabaseName, ct,
            new SqlParameter("@dt", copyBalanceDate.Date));

        var accountsDt = await SqlConnectionFactory.ExecuteDataTableAsync(source, @"
SELECT ID, AccountName
FROM tblAccounts
WHERE FatherNumber LIKE '2%' AND AccountType = N'فرعي'
ORDER BY AccountName", source.DatabaseName, ct);

        if (accountsDt.Rows.Count == 0)
        {
            accountsDt = await SqlConnectionFactory.ExecuteDataTableAsync(source,
                "SELECT ID, AccountName FROM tblAccounts WHERE AccountType = N'فرعي' ORDER BY AccountName",
                source.DatabaseName, ct);
        }

        string? closeAccountName = selectCloseAccountCallback(summaryDt, accountsDt);
        if (string.IsNullOrWhiteSpace(closeAccountName))
        {
            log("تم إلغاء عملية إقفال المصروفات والإيرادات من قبل المستخدم.", LogLevel.Warning);
            return false;
        }

        log($"جاري إقفال المصروفات والإيرادات في حساب ({closeAccountName})...", LogLevel.Info);

        var branches = await SqlConnectionFactory.ExecuteDataTableAsync(
            source, "SELECT ID FROM tblBranches WHERE ID > 1", source.DatabaseName, ct);

        foreach (DataRow branch in branches.Rows)
        {
            ct.ThrowIfCancellationRequested();
            long branchId = Convert.ToInt64(branch["ID"]);

            const string closeSql = @"
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
BEGIN TRY
    BEGIN TRAN Close_Entries;
    DECLARE @AccountID BIGINT, @CurrencyID BIGINT, @Amount NUMERIC(18,4), @MCAmount NUMERIC(18,4);
    DECLARE @ParentID BIGINT = 0, @TotalAmount NUMERIC(18,4) = 0, @MCTotalAmount NUMERIC(18,4) = 0;
    DECLARE @CurBranchID BIGINT;

    DECLARE cur CURSOR LOCAL FAST_FORWARD FOR
        SELECT SUM(Amount) AS Balance, CurrencyID, SUM(MCAmount) AS McBalance, AccountID, BranchID
        FROM vewMain
        WHERE BranchID = @BranchIDParam AND TheDate <= @TheDate
          AND AccountID IN (SELECT ID FROM tblAccounts WHERE FatherNumber LIKE '3%' OR (FatherNumber LIKE '4%' AND AccountType = N'فرعي'))
        GROUP BY AccountID, CurrencyID, BranchID
        HAVING SUM(Amount) <> 0
        ORDER BY BranchID, AccountID, CurrencyID;

    OPEN cur;
    FETCH NEXT FROM cur INTO @Amount, @CurrencyID, @MCAmount, @AccountID, @CurBranchID;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM tblEntries WHERE BranchID = @CurBranchID AND TheDate = @TheDate AND Notes = N'قيد إقفال')
        BEGIN
            INSERT INTO tblEntries (EntryNumber, DocumentID, RecordNumber, RecordID, TheDate, Notes, UserID, BranchID, Debited)
            VALUES (
                (SELECT ISNULL(MAX(EntryNumber), 0) + 1 FROM tblEntries),
                6,
                (SELECT ISNULL(MAX(RecordNumber), 0) + 1 FROM tblEntries WHERE DocumentID IN (6)),
                (SELECT ISNULL(MAX(RecordID), 0) + 1 FROM tblEntries),
                @TheDate, N'قيد إقفال', 1, @CurBranchID, 1
            );
            SET @ParentID = SCOPE_IDENTITY();
        END
        ELSE IF @ParentID = 0
        BEGIN
            SELECT TOP 1 @ParentID = ID FROM tblEntries WHERE BranchID = @CurBranchID AND TheDate = @TheDate AND Notes = N'قيد إقفال';
        END

        IF @Amount > 0
            INSERT INTO tblEntriesDetails (ParentID, Amount, CurrencyID, MCAmount, AccountID, Notes, BranchID, UserID)
            VALUES (@ParentID, -@Amount, @CurrencyID, -@MCAmount, @AccountID, N'قيد إقفال ' + (SELECT AccountName FROM tblAccounts WHERE ID = @AccountID), @CurBranchID, 1);
        ELSE IF @Amount < 0
            INSERT INTO tblEntriesDetails (ParentID, Amount, CurrencyID, MCAmount, AccountID, Notes, BranchID, UserID)
            VALUES (@ParentID, ABS(@Amount), @CurrencyID, ABS(@MCAmount), @AccountID, N'قيد إقفال ' + (SELECT AccountName FROM tblAccounts WHERE ID = @AccountID), @CurBranchID, 1);

        SET @TotalAmount += @Amount;
        SET @MCTotalAmount += @MCAmount;
        FETCH NEXT FROM cur INTO @Amount, @CurrencyID, @MCAmount, @AccountID, @CurBranchID;
    END
    CLOSE cur;
    DEALLOCATE cur;

    IF @ParentID > 0
    BEGIN
        DECLARE @CloseAccId BIGINT = (SELECT TOP 1 ID FROM tblAccounts WHERE LTRIM(RTRIM(AccountName)) = LTRIM(RTRIM(@CloseAccountName)));
        IF @CloseAccId IS NULL
            RAISERROR(N'تعذر العثور على حساب الإقفال المحدد في دليل الحسابات.', 16, 1);

        INSERT INTO tblEntriesDetails (ParentID, Amount, CurrencyID, MCAmount, AccountID, Notes, BranchID, UserID)
        VALUES (@ParentID, @MCTotalAmount, 1, @MCTotalAmount, @CloseAccId, N'قيد إقفال ' + LTRIM(RTRIM(@CloseAccountName)), @BranchIDParam, 1);
    END

    COMMIT TRAN Close_Entries;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRAN Close_Entries;
    DECLARE @ErrorMessage NVARCHAR(2048) = ERROR_MESSAGE();
    RAISERROR(N'%s', 16, 1, @ErrorMessage);
END CATCH;";

            await SqlConnectionFactory.ExecuteNonQueryAsync(
                source,
                closeSql,
                source.DatabaseName,
                ct,
                new SqlParameter("@BranchIDParam", branchId),
                new SqlParameter("@TheDate", copyBalanceDate.Date),
                new SqlParameter("@CloseAccountName", closeAccountName));
        }

        log("تم إقفال المصروفات والإيرادات بنجاح.", LogLevel.Success);
        return true;
    }

    public async Task CopyAccountsBalancesAsync(
        ConnectionSettings source,
        ConnectionSettings target,
        DateTime copyBalanceDate,
        Action<string, LogLevel> log,
        CancellationToken ct = default)
    {
        log("جاري فتح السنة المالية الجديدة ونقل الأرصدة الافتتاحية للحسابات...", LogLevel.Info);

        int newYear = copyBalanceDate.Date.Year + 1;
        DateTime startDate = copyBalanceDate.Date.AddDays(1);
        DateTime endDate = new DateTime(newYear, 12, 31);

        // 1. فتح سنة مالية جديدة في tblYears بالهدف
        await SqlConnectionFactory.ExecuteNonQueryAsync(target, @"
IF EXISTS (SELECT 1 FROM sys.objects WHERE name = 'tblYears' AND type = 'U')
BEGIN
    IF NOT EXISTS (SELECT 1 FROM [tblYears] WHERE [TheYear] = @TheYear)
    BEGIN
        INSERT INTO [tblYears] ([TheNumber], [TheYear], [StartDate], [EndDate], [Locked], [Notes], [UserID], [BranchID])
        VALUES ((SELECT ISNULL(MAX([TheNumber]), 0) + 1 FROM [tblYears]), @TheYear, @StartDate, @EndDate, 0, @Notes, 2, 1);
    END
END", target.DatabaseName, ct,
            new SqlParameter("@TheYear", newYear.ToString()),
            new SqlParameter("@StartDate", startDate),
            new SqlParameter("@EndDate", endDate),
            new SqlParameter("@Notes", $"فتح سنة جديدة {newYear}"));

        // 2. التأكد من وجود مستند رصيد افتتاحي
        const string ensureDocSql = @"
IF NOT EXISTS (SELECT 1 FROM [tblDocuments] WHERE DocumentName = N'رصيد افتتاحي')
BEGIN
    INSERT [tblDocuments] ([DocumentName], [TableName], [ViewName], [Notes], [IsHasFund], [IsHasEntry], [UserID], [BranchID], [EnterTime], [IsHasStore], [IsHaveArchive], [ProjectName], [IsIncoming])
    VALUES (N'رصيد افتتاحي', N'tblEntriesDetails', N'vewJournalEntries', NULL, 0, 1, 1, 1, GETDATE(), NULL, NULL, N'EBS.Accounts', NULL);
END";

        await SqlConnectionFactory.ExecuteNonQueryAsync(source, ensureDocSql, source.DatabaseName, ct);
        await SqlConnectionFactory.ExecuteNonQueryAsync(target, ensureDocSql, target.DatabaseName, ct);

        var docIdObj = await SqlConnectionFactory.ExecuteScalarAsync(
            target, "SELECT TOP 1 ID FROM tblDocuments WHERE DocumentName = N'رصيد افتتاحي'", target.DatabaseName, ct);
        long documentId = docIdObj != null && docIdObj != DBNull.Value && Convert.ToInt64(docIdObj) > 0
            ? Convert.ToInt64(docIdObj)
            : 6;

        // 3. قراءة الأرصدة الختامية من المصدر (يعمل حتى لو كانا على سيرفرين مختلفين)
        var balancesDt = await SqlConnectionFactory.ExecuteDataTableAsync(source, @"
SELECT ROUND(SUM(Amount), 8) AS Balance, CurrencyID, ROUND(SUM(MCAmount), 8) AS MCBalance, AccountID, BranchID,
       MAX(AccountName) AS AccountName
FROM dbo.vewMain
WHERE TheDate <= @dt
GROUP BY CurrencyID, AccountID, BranchID
HAVING SUM(Amount) <> 0 OR SUM(MCAmount) <> 0
ORDER BY BranchID, AccountID", source.DatabaseName, ct,
            new SqlParameter("@dt", copyBalanceDate.Date));

        if (balancesDt.Rows.Count == 0)
        {
            log("لا توجد أرصدة حسابات غير صفرية لنقلها.", LogLevel.Warning);
            return;
        }

        await using var targetConn = await SqlConnectionFactory.OpenConnectionAsync(target, target.DatabaseName, ct);
        await using var tran = (SqlTransaction)await targetConn.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct);

        try
        {
            var entryIdByBranch = new Dictionary<long, long>();

            foreach (DataRow row in balancesDt.Rows)
            {
                ct.ThrowIfCancellationRequested();
                decimal amount = Convert.ToDecimal(row["Balance"]);
                decimal mcAmount = Convert.ToDecimal(row["MCBalance"]);
                long currencyId = Convert.ToInt64(row["CurrencyID"]);
                long accountId = Convert.ToInt64(row["AccountID"]);
                long branchId = Convert.ToInt64(row["BranchID"]);
                string accName = row["AccountName"]?.ToString() ?? "";

                if (!entryIdByBranch.TryGetValue(branchId, out long parentId))
                {
                    await using var findCmd = new SqlCommand(
                        "SELECT TOP 1 ID FROM tblEntries WHERE BranchID = @BranchID AND DocumentID = @DocID AND TheDate = @TheDate",
                        targetConn, tran);
                    findCmd.Parameters.AddWithValue("@BranchID", branchId);
                    findCmd.Parameters.AddWithValue("@DocID", documentId);
                    findCmd.Parameters.AddWithValue("@TheDate", copyBalanceDate.Date);
                    var existing = await findCmd.ExecuteScalarAsync(ct);

                    if (existing != null && existing != DBNull.Value)
                    {
                        parentId = Convert.ToInt64(existing);
                    }
                    else
                    {
                        await using var insHead = new SqlCommand(@"
INSERT INTO tblEntries (EntryNumber, DocumentID, RecordNumber, RecordID, TheDate, Notes, UserID, BranchID, Debited)
VALUES (
    (SELECT ISNULL(MAX(EntryNumber), 0) + 1 FROM tblEntries),
    @DocID,
    (SELECT ISNULL(MAX(RecordNumber), 0) + 1 FROM tblEntries WHERE DocumentID = @DocID),
    (SELECT ISNULL(MAX(EntryNumber), 0) + 1 FROM tblEntries),
    @TheDate, N'الأرصدة الإفتتاحية للحسابات', 2, @BranchID, 1
);
SELECT CAST(SCOPE_IDENTITY() AS BIGINT);", targetConn, tran);
                        insHead.Parameters.AddWithValue("@DocID", documentId);
                        insHead.Parameters.AddWithValue("@TheDate", copyBalanceDate.Date);
                        insHead.Parameters.AddWithValue("@BranchID", branchId);
                        parentId = Convert.ToInt64(await insHead.ExecuteScalarAsync(ct));
                    }

                    entryIdByBranch[branchId] = parentId;
                }

                await using var insDet = new SqlCommand(@"
INSERT INTO tblEntriesDetails (ParentID, Amount, CurrencyID, MCAmount, AccountID, Notes, UserID, BranchID)
VALUES (@ParentID, @Amount, @CurrencyID, @MCAmount, @AccountID, @Notes, 2, @BranchID);", targetConn, tran);
                insDet.Parameters.AddWithValue("@ParentID", parentId);
                insDet.Parameters.AddWithValue("@Amount", amount);
                insDet.Parameters.AddWithValue("@CurrencyID", currencyId);
                insDet.Parameters.AddWithValue("@MCAmount", mcAmount);
                insDet.Parameters.AddWithValue("@AccountID", accountId);
                insDet.Parameters.AddWithValue("@Notes", $"الأرصدة الإفتتاحية للحساب  {accName}");
                insDet.Parameters.AddWithValue("@BranchID", branchId);
                await insDet.ExecuteNonQueryAsync(ct);
            }

            await using (var updCmd = new SqlCommand(
                "UPDATE tblEntriesDetails SET PrevRowVersion = RowVersion, McAmount = Amount WHERE CurrencyID = 1 AND Amount <> McAmount;",
                targetConn, tran))
            {
                await updCmd.ExecuteNonQueryAsync(ct);
            }

            await tran.CommitAsync(ct);
            log($"تم ترحيل ({balancesDt.Rows.Count}) سطر رصيد افتتاحي للحسابات بنجاح.", LogLevel.Success);
        }
        catch (Exception ex)
        {
            await tran.RollbackAsync(ct);
            throw new TransferException("نقل أرصدة الحسابات", $"فشل نقل الأرصدة الافتتاحية للحسابات: {ex.Message}", ex);
        }
    }

    private static async Task RunCurrencyDiffEntriesAsync(
        ConnectionSettings source,
        DateTime copyBalanceDate,
        Action<string, LogLevel> log,
        CancellationToken ct)
    {
        var branches = await SqlConnectionFactory.ExecuteDataTableAsync(
            source, "SELECT ID, BranchName FROM tblBranches WHERE ID > 1", source.DatabaseName, ct);

        foreach (DataRow branch in branches.Rows)
        {
            ct.ThrowIfCancellationRequested();
            long branchId = Convert.ToInt64(branch["ID"]);
            string branchName = branch["BranchName"]?.ToString() ?? "";

            const string diffSql = @"
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
BEGIN TRY
    BEGIN TRAN;
    DECLARE @HMCAmount NUMERIC(18,4), @CMCAmount NUMERIC(18,4), @Diff NUMERIC(18,4);
    DECLARE @CurrencyID BIGINT, @AccountID BIGINT, @CurBranchID BIGINT, @ParentID BIGINT, @TotalAmount NUMERIC(18,4);

    INSERT INTO tblEntries (EntryNumber, DocumentID, RecordNumber, RecordID, TheDate, Notes, UserID, BranchID, Debited)
    VALUES (
        (SELECT ISNULL(MAX(EntryNumber), 0) + 1 FROM tblEntries),
        6,
        (SELECT ISNULL(MAX(RecordNumber), 0) + 1 FROM tblEntries WHERE DocumentID IN (6)),
        (SELECT ISNULL(MAX(EntryNumber), 0) + 1 FROM tblEntries),
        @TheDate, @Notes, 1, @BranchIDParam, 1
    );
    SET @ParentID = SCOPE_IDENTITY();

    IF @ParentID > 0
    BEGIN
        SET @TotalAmount = 0.0;
        DECLARE cur CURSOR LOCAL FAST_FORWARD FOR
            SELECT SUM(MCAmount) AS HMCAmount,
                   SUM(Amount * ExchangePrice) AS CMCAmount,
                   ROUND(SUM(Amount * ExchangePrice) - SUM(MCAmount), 6) AS Diff,
                   CurrencyID, AccountID, vewMain.BranchID
            FROM vewMain
            INNER JOIN (
                SELECT SourceCurrencyID, ExchangePrice
                FROM tblCurrenciesPrices
                WHERE TargetCurrencyID = 1
                  AND (BranchID = @BranchIDParam OR (BranchID = 1 AND SourceCurrencyID NOT IN (
                        SELECT SourceCurrencyID FROM tblCurrenciesPrices WHERE TargetCurrencyID = 1 AND BranchID = @BranchIDParam)))
                UNION ALL
                SELECT 1 AS SourceCurrencyID, 1 AS ExchangePrice
            ) tblBranchCurrenciesPrice ON tblBranchCurrenciesPrice.SourceCurrencyID = vewMain.CurrencyID
            WHERE CurrencyID <> 1 AND vewMain.BranchID = @BranchIDParam AND TheDate <= @TheDate
            GROUP BY CurrencyID, AccountID, AccountNumber, vewMain.BranchID
            HAVING ROUND(SUM(Amount * ExchangePrice) - SUM(MCAmount), 3) <> 0
            ORDER BY AccountNumber, CurrencyID;

        OPEN cur;
        FETCH NEXT FROM cur INTO @HMCAmount, @CMCAmount, @Diff, @CurrencyID, @AccountID, @CurBranchID;
        WHILE @@FETCH_STATUS = 0
        BEGIN
            IF @Diff > 0
                INSERT INTO tblEntriesDetails (ParentID, Amount, CurrencyID, MCAmount, AccountID, Notes, BranchID, UserID)
                VALUES (@ParentID, 0, @CurrencyID, @Diff, @AccountID, N'قيد فوارق', @BranchIDParam, 1);
            ELSE IF @Diff < 0
                INSERT INTO tblEntriesDetails (ParentID, Amount, CurrencyID, MCAmount, AccountID, Notes, BranchID, UserID)
                VALUES (@ParentID, 0, @CurrencyID, -ABS(@Diff), @AccountID, N'قيد فوارق', @BranchIDParam, 1);

            SET @TotalAmount += @Diff;
            FETCH NEXT FROM cur INTO @HMCAmount, @CMCAmount, @Diff, @CurrencyID, @AccountID, @CurBranchID;
        END
        CLOSE cur;
        DEALLOCATE cur;

        IF @TotalAmount > 0
            INSERT INTO tblEntriesDetails (ParentID, Amount, CurrencyID, MCAmount, AccountID, Notes, BranchID, UserID)
            VALUES (@ParentID, -@TotalAmount, 1, -@TotalAmount, (SELECT TOP 1 ID FROM tblAccounts WHERE AccountName = N'فوارق صرف عملة'), N'قيد فوارق ', @BranchIDParam, 1);
        ELSE IF @TotalAmount < 0
            INSERT INTO tblEntriesDetails (ParentID, Amount, CurrencyID, MCAmount, AccountID, Notes, BranchID, UserID)
            VALUES (@ParentID, ABS(@TotalAmount), 1, ABS(@TotalAmount), (SELECT TOP 1 ID FROM tblAccounts WHERE AccountName = N'فوارق صرف عملة'), N'قيد فوارق ', @BranchIDParam, 1);
    END
    COMMIT TRAN;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRAN;
    DECLARE @ErrorMessage NVARCHAR(2048) = ERROR_MESSAGE();
    RAISERROR(N'%s', 16, 1, @ErrorMessage);
END CATCH;";

            try
            {
                await SqlConnectionFactory.ExecuteNonQueryAsync(
                    source,
                    diffSql,
                    source.DatabaseName,
                    ct,
                    new SqlParameter("@TheDate", copyBalanceDate.Date),
                    new SqlParameter("@BranchIDParam", branchId),
                    new SqlParameter("@Notes", $"قيد فوارق لإعادة تقييم العملات الأجنبية لفرع {branchName}"));
            }
            catch (SqlException ex)
            {
                log($"تحذير في قيد فوارق العملة للفرع ({branchName}): {ex.Message}", LogLevel.Warning);
            }
        }
    }
}
