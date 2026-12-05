using System.Data;
using Microsoft.Data.SqlClient;
using TransferBalanceHR.Models;

namespace TransferBalanceHR.Services;

public sealed class HrVacationTransferService
{
    public async Task CopyVacationBalancesForHrAsync(
        ConnectionSettings source,
        ConnectionSettings target,
        DateTime cycleStartDate,
        Action<string, LogLevel> log,
        CancellationToken ct = default)
    {
        log("جاري تهيئة جداول وعروض أرصدة الإجازات في قاعدة البيانات الهدف...", LogLevel.Info);

        var hasSpeEmployees = await SqlConnectionFactory.ExecuteScalarAsync(
            source, "SELECT OBJECT_ID('dbo.tblSPE_Employees', 'U')", source.DatabaseName, ct);
        if (hasSpeEmployees == null || hasSpeEmployees == DBNull.Value)
        {
            log("تنبيه: لا توجد جداول الموارد البشرية (tblSPE_Employees) في القاعدة المصدر، تم تخطي نقل أرصدة الإجازات.", LogLevel.Warning);
            return;
        }

        await EnsureAdditionalVacationsObjectsAsync(target, ct);

        int newYear = cycleStartDate.Year;
        int prevYear = newYear - 1;

        // تحديث السنوات في المصدر والهدف
        await SqlConnectionFactory.ExecuteNonQueryAsync(source, @"
IF OBJECT_ID('dbo.tblSPE_Years', 'U') IS NOT NULL
BEGIN
    UPDATE dbo.tblSPE_Years SET PrevRowVersion = RowVersion, CurrentYear = 1;
    UPDATE dbo.tblSPE_Years SET PrevRowVersion = RowVersion, CurrentYear = 0 WHERE TheYear = @PrevYear;
END", source.DatabaseName, ct, new SqlParameter("@PrevYear", prevYear.ToString()));

        await SqlConnectionFactory.ExecuteNonQueryAsync(target, @"
IF OBJECT_ID('dbo.tblSPE_Years', 'U') IS NOT NULL
BEGIN
    DECLARE @SafeBranchId BIGINT = ISNULL((SELECT TOP 1 ID FROM dbo.tblBranches WHERE ID = 2), ISNULL((SELECT TOP 1 ID FROM dbo.tblBranches ORDER BY ID), 1));
    DECLARE @SafeUserId BIGINT = ISNULL((SELECT TOP 1 ID FROM dbo.tblUsers WHERE ID = 2), ISNULL((SELECT TOP 1 ID FROM dbo.tblUsers ORDER BY ID), 1));
    IF NOT EXISTS (SELECT 1 FROM dbo.tblSPE_Years WHERE TheYear = @NewYear)
    BEGIN
        DECLARE @NextNum INT = CASE WHEN NOT EXISTS (SELECT 1 FROM dbo.tblSPE_Years WHERE TheNumber = 5) THEN 5
                                    ELSE (SELECT ISNULL(MAX(TheNumber), 0) + 1 FROM dbo.tblSPE_Years) END;
        INSERT INTO dbo.tblSPE_Years (TheNumber, TheYear, YearName, CurrentYear, UserID, BranchID, EnterTime)
        VALUES (@NextNum, @NewYear, @NewYear, 1, @SafeUserId, @SafeBranchId, @EnterTime);
    END
    UPDATE dbo.tblSPE_Years SET PrevRowVersion = RowVersion, CurrentYear = 0 WHERE TheYear = @NewYear;
END", target.DatabaseName, ct,
            new SqlParameter("@NewYear", newYear.ToString()),
            new SqlParameter("@EnterTime", new DateTime(newYear, 1, 1, 0, 34, 50, 250)));

        // تصفير المخالفات في المصدر
        await SqlConnectionFactory.ExecuteNonQueryAsync(source, @"
IF OBJECT_ID('dbo.tblSPE_EmployeesViolations', 'U') IS NOT NULL
    UPDATE dbo.tblSPE_EmployeesViolations SET Exempt = 1, PrevRowVersion = RowVersion, Notes = N'' WHERE Exempt = 0;",
            source.DatabaseName, ct);

        log($"جاري احتساب أرصدة الإجازات للموظفين عن سنة ({prevYear}) وترحيلها لسنة ({newYear})...", LogLevel.Info);

        var vacIdObj = await SqlConnectionFactory.ExecuteScalarAsync(source, @"
SELECT COALESCE(
    (SELECT TOP 1 ID FROM dbo.tblSPE_Vacations WHERE ID = 1),
    (SELECT TOP 1 ID FROM dbo.tblSPE_Vacations WHERE VacationName LIKE N'%سنوية%' ORDER BY ID),
    (SELECT TOP 1 ID FROM dbo.tblSPE_Vacations ORDER BY ID)
)", source.DatabaseName, ct);

        if (vacIdObj == null || vacIdObj == DBNull.Value)
        {
            log("تنبيه: جدول أنواع الإجازات (tblSPE_Vacations) فارغ في القاعدة المصدر، تم تخطي نقل أرصدة الإجازات.", LogLevel.Warning);
            return;
        }
        long annualVacId = Convert.ToInt64(vacIdObj);

        var hasAdditionalObj = await SqlConnectionFactory.ExecuteScalarAsync(
            source, "SELECT OBJECT_ID('dbo.tblSPE_AdditionalVacations', 'U')", source.DatabaseName, ct);
        bool hasAdditionalInSource = hasAdditionalObj != null && hasAdditionalObj != DBNull.Value;

        var hasAnnualFnObj = await SqlConnectionFactory.ExecuteScalarAsync(
            source, "SELECT OBJECT_ID('dbo.GetAnnualVacaBalance', 'FN')", source.DatabaseName, ct);
        bool hasAnnualFn = hasAnnualFnObj != null && hasAnnualFnObj != DBNull.Value;
        string annualBalanceExpr = hasAnnualFn
            ? "dbo.GetAnnualVacaBalance(emp.EmploymentDate, @PrevEnd, 30, @EmpWithoutSalary)"
            : "ISNULL(vac.DefaultDay, 30)";

        // احتساب الأرصدة من المصدر مباشرة (يعمل حتى مع اختلاف السيرفرات والإصدارات)
        DateTime prevYearStart = new DateTime(prevYear, 1, 1);
        DateTime prevYearEnd = new DateTime(prevYear, 12, 31);

        string additionalCte = hasAdditionalInSource
            ? @"    AdditionalVacations (empID, VacationID, Balance) AS (
        SELECT Employee.ID, Employee.VacationID, ISNULL(SUM(AddV.Balance), 0)
        FROM Employee
        INNER JOIN dbo.tblSPE_AdditionalVacations AddV ON Employee.ID = AddV.EmployeeID AND AddV.VacationID = Employee.VacationID
        WHERE YEAR(AddV.TheDate) = @PrevYearInt
        GROUP BY Employee.ID, Employee.VacationID
    )"
            : @"    AdditionalVacations (empID, VacationID, Balance) AS (
        SELECT CAST(0 AS BIGINT), CAST(0 AS BIGINT), CAST(0 AS DECIMAL(10,2)) WHERE 1 = 0
    )";

        string computeSql = @"
DECLARE @EmpID BIGINT;
DECLARE @EmpWithoutSalary BIGINT;
DECLARE @BalanceTransfer_Neg DECIMAL(10,2);
DECLARE @BalanceTransfer_Pos DECIMAL(10,2);

DECLARE @Results TABLE (
    EmployeeID BIGINT,
    Balance DECIMAL(18,2)
);

DECLARE CUR CURSOR LOCAL FAST_FORWARD FOR
    SELECT ID FROM dbo.tblSPE_Employees WHERE StateID IN (13, 60, 42, 58, 61, 59, 143);

OPEN CUR;
FETCH NEXT FROM CUR INTO @EmpID;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @EmpWithoutSalary = (
        SELECT ISNULL(SUM(DayInterval), 0)
        FROM dbo.tblSPE_EmployeesVacations
        WHERE EmployeeID = @EmpID AND VacationID = 9
          AND YEAR(TheDate) IN (SELECT TheYear FROM dbo.tblSPE_Years WHERE CurrentYear = 0)
    );

    SET @BalanceTransfer_Neg = 0.0;
    IF OBJECT_ID('dbo.tblSPE_EmployeeVacationLowringOneSelfDetails', 'U') IS NOT NULL
    BEGIN
        SET @BalanceTransfer_Neg = (
            SELECT ISNULL(SUM(CAST(Balance * -1 AS DECIMAL(10,2))), 0.0)
            FROM dbo.tblSPE_EmployeeVacationLowringOneSelfDetails
            WHERE EmployeeID = @EmpID
              AND CONVERT(DATE, EnterTime) BETWEEN @PrevStart AND @PrevEnd
        );
    END

    SET @BalanceTransfer_Pos = 0.0;
    IF OBJECT_ID('dbo.tblSPE_EmployeeVacationLowringOneSelfDetails', 'U') IS NOT NULL
       AND OBJECT_ID('dbo.tblSPE_EmployeeVacationLowringOneSelf', 'U') IS NOT NULL
    BEGIN
        SET @BalanceTransfer_Pos = (
            SELECT ISNULL(SUM(CAST(TotalBalance AS DECIMAL(10,2))), 0.0)
            FROM dbo.tblSPE_EmployeeVacationLowringOneSelfDetails
            WHERE ParentID IN (
                SELECT ID FROM dbo.tblSPE_EmployeeVacationLowringOneSelf
                WHERE EmployeeID = @EmpID AND TheDate BETWEEN @PrevStart AND @PrevEnd
            )
        );
    END

    ;WITH Employee (ID, EmployeeName, VacationID, VacationName, AnnualBalance) AS (
        SELECT emp.ID, emp.EmployeeName, vac.ID, vac.VacationName,
               " + annualBalanceExpr + @"
        FROM dbo.tblSPE_Employees emp
        CROSS JOIN dbo.tblSPE_Vacations vac
        WHERE emp.StateID IN (13, 60, 42, 58, 61, 59, 143) AND vac.ID = @AnnualVacId AND emp.ID = @EmpID
    ),
    UserBalance (empID, VacationID, Balance) AS (
        SELECT Employee.ID, Employee.VacationID, ISNULL(SUM(Times.[Day]), 0)
        FROM Employee
        INNER JOIN dbo.tblSPE_AttendanceTimes Times ON Employee.ID = Times.EmployeeID
        INNER JOIN dbo.tblSPE_AttendanceCase AttenCase ON Employee.VacationID = AttenCase.VacationID AND Times.AttendanceCaseID = AttenCase.ID
        WHERE YEAR(Times.TheDate) IN (SELECT TheYear FROM dbo.tblSPE_Years WHERE CurrentYear = 0)
        GROUP BY Employee.ID, Employee.VacationID
    ),
    OpenBalance (empID, VacationID, Balance) AS (
        SELECT Employee.ID, Employee.VacationID, ISNULL(SUM(op.Balance), 0)
        FROM Employee
        INNER JOIN dbo.tblSPE_EmployeesVacationBalances op ON Employee.ID = op.EmployeeID AND op.VacationID = Employee.VacationID
        WHERE YEAR(op.TheDate) = @PrevYearInt
        GROUP BY Employee.ID, Employee.VacationID
    ),
" + additionalCte + @"
    INSERT INTO @Results (EmployeeID, Balance)
    SELECT Employee.ID,
           (ISNULL(OpenBalance.Balance, 0)
            + ISNULL(CAST(AdditionalVacations.Balance AS DECIMAL(10,2)), 0)
            + CAST((@BalanceTransfer_Neg + @BalanceTransfer_Pos) AS DECIMAL(10,2))
            + ISNULL(Employee.AnnualBalance, 0)
            - ISNULL(UserBalance.Balance, 0))
    FROM Employee
    LEFT JOIN UserBalance ON Employee.ID = UserBalance.empID AND Employee.VacationID = UserBalance.VacationID
    LEFT JOIN OpenBalance ON OpenBalance.empID = Employee.ID AND Employee.VacationID = OpenBalance.VacationID
    LEFT JOIN AdditionalVacations ON Employee.ID = AdditionalVacations.empID AND Employee.VacationID = AdditionalVacations.VacationID;

    FETCH NEXT FROM CUR INTO @EmpID;
END
CLOSE CUR;
DEALLOCATE CUR;

SELECT EmployeeID, Balance FROM @Results ORDER BY EmployeeID;";

        var dtBalances = await SqlConnectionFactory.ExecuteDataTableAsync(
            source,
            computeSql,
            source.DatabaseName,
            ct,
            new SqlParameter("@PrevStart", prevYearStart),
            new SqlParameter("@PrevEnd", prevYearEnd),
            new SqlParameter("@PrevYearInt", prevYear),
            new SqlParameter("@AnnualVacId", annualVacId));

        if (dtBalances.Rows.Count == 0)
        {
            log("لا توجد أرصدة إجازات للموظفين لنقلها.", LogLevel.Warning);
            return;
        }

        DateTime newCycleDate = new DateTime(newYear, 1, 1);
        DateTime enterTime = new DateTime(newYear, 1, 1, 0, 34, 50, 250);
        string notes = $"رصيد الإجازات المنقول لسنة {newYear}";

        var safeIdsDt = await SqlConnectionFactory.ExecuteDataTableAsync(target, @"
SELECT
    ISNULL((SELECT TOP 1 ID FROM dbo.tblBranches WHERE ID = 2), ISNULL((SELECT TOP 1 ID FROM dbo.tblBranches ORDER BY ID), 1)) AS BranchID,
    ISNULL((SELECT TOP 1 ID FROM dbo.tblUsers WHERE ID = 2), ISNULL((SELECT TOP 1 ID FROM dbo.tblUsers ORDER BY ID), 1)) AS UserID", target.DatabaseName, ct);
        long safeBranchId = safeIdsDt.Rows.Count > 0 ? Convert.ToInt64(safeIdsDt.Rows[0]["BranchID"]) : 1;
        long safeUserId = safeIdsDt.Rows.Count > 0 ? Convert.ToInt64(safeIdsDt.Rows[0]["UserID"]) : 1;

        await using var targetConn = await SqlConnectionFactory.OpenConnectionAsync(target, target.DatabaseName, ct);
        await using var tran = (SqlTransaction)await targetConn.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct);

        try
        {
            foreach (DataRow row in dtBalances.Rows)
            {
                ct.ThrowIfCancellationRequested();
                await using var cmd = new SqlCommand(@"
INSERT INTO dbo.tblSPE_EmployeesVacationBalances (EmployeeID, TheDate, VacationID, Balance, Notes, UserID, BranchID, EnterTime)
VALUES (@EmployeeID, @TheDate, @VacationID, @Balance, @Notes, @UserID, @BranchID, @EnterTime);", targetConn, tran);
                cmd.Parameters.AddWithValue("@EmployeeID", Convert.ToInt64(row["EmployeeID"]));
                cmd.Parameters.AddWithValue("@TheDate", newCycleDate);
                cmd.Parameters.AddWithValue("@VacationID", annualVacId);
                cmd.Parameters.AddWithValue("@Balance", Convert.ToDecimal(row["Balance"]));
                cmd.Parameters.AddWithValue("@Notes", notes);
                cmd.Parameters.AddWithValue("@UserID", safeUserId);
                cmd.Parameters.AddWithValue("@BranchID", safeBranchId);
                cmd.Parameters.AddWithValue("@EnterTime", enterTime);
                await cmd.ExecuteNonQueryAsync(ct);
            }

            await tran.CommitAsync(ct);
            log($"تم نقل أرصدة الإجازات لعدد ({dtBalances.Rows.Count}) موظف بنجاح.", LogLevel.Success);
        }
        catch (Exception ex)
        {
            await tran.RollbackAsync(ct);
            throw new TransferException("نقل أرصدة الإجازات", $"فشل إدراج أرصدة الإجازات في القاعدة الهدف: {ex.Message}", ex);
        }
    }

    private static async Task EnsureAdditionalVacationsObjectsAsync(ConnectionSettings target, CancellationToken ct)
    {
        const string tableSql = @"
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tblSPE_AdditionalVacations]') AND type = N'U')
BEGIN
    CREATE TABLE [dbo].[tblSPE_AdditionalVacations](
        [Id] [bigint] IDENTITY(1, 1) NOT NULL,
        [RowVersion] [timestamp] NULL,
        [PrevRowVersion] [bigint] NULL,
        [TheDate] [datetime] NOT NULL,
        [ManagementID] [bigint] NULL,
        [DepartmentID] [bigint] NULL,
        [EmployeeID] [bigint] NOT NULL,
        [VacationID] [bigint] NOT NULL,
        [Balance] [numeric](18, 2) NOT NULL,
        [Notes] [varchar](255) NULL,
        [BranchID] [bigint] NOT NULL,
        [EnterTime] [datetime] NULL,
        [UserID] [bigint] NOT NULL,
        CONSTRAINT [PK_tblSPE_AdditionalVacations] PRIMARY KEY CLUSTERED ([Id] ASC)
    ) ON [PRIMARY];
END";

        await SqlConnectionFactory.ExecuteNonQueryAsync(target, tableSql, target.DatabaseName, ct);

        const string viewSql = @"
IF NOT EXISTS (SELECT 1 FROM sys.views WHERE object_id = OBJECT_ID(N'[dbo].[vewSPE_AdditionalVacations]'))
BEGIN
    EXEC dbo.sp_executesql @statement = N'
    CREATE VIEW [dbo].[vewSPE_AdditionalVacations] AS
    SELECT tblSPE_AdditionalVacations.Id AS [Id],
           CAST(tblSPE_AdditionalVacations.RowVersion AS BIGINT) AS [RowVersion],
           tblSPE_AdditionalVacations.TheDate AS [التاريخ],
           tblSPE_Management.ManagementName AS [الإدارة],
           tblSPE_Departments.DepartmentName AS [القسم],
           tblSPE_Employees.EmployeeName AS [اسم الموظف],
           tblSPE_Vacations.VacationName AS [الاجازة],
           tblSPE_AdditionalVacations.Balance AS [الرصيد],
           tblSPE_AdditionalVacations.Notes AS [ملاحظات],
           tblBranches.BranchName AS [الفرع],
           tblSPE_AdditionalVacations.BranchID AS [BranchID],
           tblSPE_AdditionalVacations.EnterTime AS [وقت الادخال],
           tblUsers.UserName AS [المستخدم],
           tblSPE_AdditionalVacations.UserID AS [UserID]
    FROM tblSPE_AdditionalVacations
    LEFT JOIN tblSPE_Management ON tblSPE_AdditionalVacations.ManagementID = tblSPE_Management.ID
    LEFT JOIN tblSPE_Departments ON tblSPE_AdditionalVacations.DepartmentID = tblSPE_Departments.ID
    INNER JOIN tblSPE_Employees ON tblSPE_AdditionalVacations.EmployeeID = tblSPE_Employees.ID
    INNER JOIN tblSPE_Vacations ON tblSPE_AdditionalVacations.VacationID = tblSPE_Vacations.ID
    INNER JOIN tblBranches ON tblSPE_AdditionalVacations.BranchID = tblBranches.ID
    INNER JOIN tblUsers ON tblSPE_AdditionalVacations.UserID = tblUsers.ID';
END";

        try
        {
            await SqlConnectionFactory.ExecuteNonQueryAsync(target, viewSql, target.DatabaseName, ct);
        }
        catch
        {
            // قد تكون الجداول المرجعية غير موجودة في قاعدة فرعية
        }
    }
}
