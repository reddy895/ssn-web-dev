using Microsoft.Data.Sqlite;
using SSNEmployeeRequestPortal.Models;
using System.Text;

namespace SSNEmployeeRequestPortal.Data;

public class AppDb
{
    private readonly string _connectionString;

    public AppDb(IConfiguration configuration, IWebHostEnvironment env)
    {
        var configured = configuration.GetConnectionString("DefaultConnection") ?? "Data Source=Data/employee_requests.db";
        var builder = new SqliteConnectionStringBuilder(configured);

        if (!Path.IsPathRooted(builder.DataSource))
        {
            builder.DataSource = Path.Combine(env.ContentRootPath, builder.DataSource);
        }

        string folder = Path.GetDirectoryName(builder.DataSource) ?? string.Empty;
        if (!string.IsNullOrWhiteSpace(folder))
        {
            Directory.CreateDirectory(folder);
        }

        _connectionString = builder.ToString();
    }

    public void EnsureCreated()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using (var command = connection.CreateCommand())
        {
            command.CommandText = @"
CREATE TABLE IF NOT EXISTS Requests (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    EmployeeName TEXT NOT NULL,
    EmployeeId TEXT NOT NULL,
    EmployeeMobile TEXT NULL,
    Department TEXT NOT NULL,
    RequestType TEXT NOT NULL,
    LeaveFrom TEXT NULL,
    LeaveTo TEXT NULL,
    OtDate TEXT NULL,
    OtStartTime TEXT NULL,
    OtEndTime TEXT NULL,
    MealDate TEXT NULL,
    MealType TEXT NULL,
    SalaryMonth INTEGER NULL,
    SalaryYear INTEGER NULL,
    Reason TEXT NOT NULL,
    Status TEXT NOT NULL DEFAULT 'Pending',
    AdminRemark TEXT NULL,
    CreatedAt TEXT NOT NULL,
    UpdatedAt TEXT NULL,
    NotificationStatus TEXT NULL,
    NotificationSentAt TEXT NULL,
    NotificationError TEXT NULL
);";
            command.ExecuteNonQuery();
        }

        EnsureColumn(connection, "Requests", "EmployeeMobile", "TEXT NULL");
        EnsureColumn(connection, "Requests", "SalaryMonth", "INTEGER NULL");
        EnsureColumn(connection, "Requests", "SalaryYear", "INTEGER NULL");
        EnsureColumn(connection, "Requests", "UpdatedAt", "TEXT NULL");
        EnsureColumn(connection, "Requests", "NotificationStatus", "TEXT NULL");
        EnsureColumn(connection, "Requests", "NotificationSentAt", "TEXT NULL");
        EnsureColumn(connection, "Requests", "NotificationError", "TEXT NULL");

        using (var command = connection.CreateCommand())
        {
            command.CommandText = @"
CREATE TABLE IF NOT EXISTS SalarySlips (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    EmployeeName TEXT NOT NULL,
    EmployeeId TEXT NOT NULL,
    Department TEXT NULL,
    Month INTEGER NOT NULL,
    Year INTEGER NOT NULL,
    OriginalFileName TEXT NOT NULL,
    StoredFileName TEXT NOT NULL,
    AdminRemark TEXT NULL,
    UploadedAt TEXT NOT NULL
);";
            command.ExecuteNonQuery();
        }



        using (var command = connection.CreateCommand())
        {
            command.CommandText = @"
CREATE TABLE IF NOT EXISTS Employees (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    EmployeeId TEXT NOT NULL UNIQUE,
    EmployeeName TEXT NOT NULL,
    Department TEXT NULL,
    Designation TEXT NULL,
    Mobile TEXT NULL,
    Email TEXT NULL,
    JoinDate TEXT NULL,
    EmploymentType TEXT NOT NULL DEFAULT 'Full Time',
    Location TEXT NOT NULL DEFAULT 'Karnataka',
    IsActive INTEGER NOT NULL DEFAULT 1,
    MonthlyGrossSalary REAL NOT NULL DEFAULT 0,
    BasicSalary REAL NOT NULL DEFAULT 0,
    Hra REAL NOT NULL DEFAULT 0,
    ConveyanceAllowance REAL NOT NULL DEFAULT 0,
    MedicalAllowance REAL NOT NULL DEFAULT 0,
    SpecialAllowance REAL NOT NULL DEFAULT 0,
    OtherAllowance REAL NOT NULL DEFAULT 0,
    MinimumWageMonthly REAL NOT NULL DEFAULT 0,
    ProfessionalTaxEnabled INTEGER NOT NULL DEFAULT 1,
    PfEnabled INTEGER NOT NULL DEFAULT 0,
    EsiEnabled INTEGER NOT NULL DEFAULT 0,
    TdsAmount REAL NOT NULL DEFAULT 0,
    OtherDeduction REAL NOT NULL DEFAULT 0,
    CreatedAt TEXT NOT NULL,
    UpdatedAt TEXT NULL
);";
            command.ExecuteNonQuery();
        }

        using (var command = connection.CreateCommand())
        {
            command.CommandText = @"
CREATE TABLE IF NOT EXISTS AttendanceRecords (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    EmployeeId TEXT NOT NULL,
    EmployeeName TEXT NULL,
    AttendanceDate TEXT NOT NULL,
    InTime TEXT NULL,
    OutTime TEXT NULL,
    WorkHours REAL NOT NULL DEFAULT 0,
    OtHours REAL NOT NULL DEFAULT 0,
    Status TEXT NOT NULL DEFAULT 'Present',
    Source TEXT NOT NULL DEFAULT 'Manual',
    DeviceId TEXT NULL,
    Remarks TEXT NULL,
    CreatedAt TEXT NOT NULL
);";
            command.ExecuteNonQuery();
        }

        using (var command = connection.CreateCommand())
        {
            command.CommandText = @"
CREATE TABLE IF NOT EXISTS PayrollRecords (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    EmployeeId TEXT NOT NULL,
    EmployeeName TEXT NOT NULL,
    Department TEXT NULL,
    Month INTEGER NOT NULL,
    Year INTEGER NOT NULL,
    CalendarDays INTEGER NOT NULL DEFAULT 0,
    PresentDays REAL NOT NULL DEFAULT 0,
    PaidLeaveDays REAL NOT NULL DEFAULT 0,
    WeekOffDays REAL NOT NULL DEFAULT 0,
    HolidayDays REAL NOT NULL DEFAULT 0,
    HalfDays REAL NOT NULL DEFAULT 0,
    AbsentDays REAL NOT NULL DEFAULT 0,
    PayableDays REAL NOT NULL DEFAULT 0,
    OtHours REAL NOT NULL DEFAULT 0,
    MonthlyGrossSalary REAL NOT NULL DEFAULT 0,
    EarnedBasic REAL NOT NULL DEFAULT 0,
    EarnedHra REAL NOT NULL DEFAULT 0,
    EarnedConveyance REAL NOT NULL DEFAULT 0,
    EarnedMedical REAL NOT NULL DEFAULT 0,
    EarnedSpecial REAL NOT NULL DEFAULT 0,
    EarnedOther REAL NOT NULL DEFAULT 0,
    OtAmount REAL NOT NULL DEFAULT 0,
    GrossPay REAL NOT NULL DEFAULT 0,
    ProfessionalTax REAL NOT NULL DEFAULT 0,
    PfDeduction REAL NOT NULL DEFAULT 0,
    EsiDeduction REAL NOT NULL DEFAULT 0,
    TdsAmount REAL NOT NULL DEFAULT 0,
    OtherDeduction REAL NOT NULL DEFAULT 0,
    TotalDeduction REAL NOT NULL DEFAULT 0,
    NetPay REAL NOT NULL DEFAULT 0,
    MinimumWageMonthly REAL NOT NULL DEFAULT 0,
    ComplianceStatus TEXT NOT NULL DEFAULT 'OK',
    Remarks TEXT NULL,
    GeneratedAt TEXT NOT NULL
);";
            command.ExecuteNonQuery();
        }

        EnsureColumn(connection, "Employees", "LoginPassword", "TEXT NULL DEFAULT '1234'");

        using (var command = connection.CreateCommand())
        {
            command.CommandText = @"
CREATE TABLE IF NOT EXISTS PortalSettings (
    SettingKey TEXT PRIMARY KEY,
    SettingValue TEXT NOT NULL
);";
            command.ExecuteNonQuery();
        }
        using (var command = connection.CreateCommand())
        {
            command.CommandText = @"
CREATE TABLE IF NOT EXISTS OtpTokens (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId TEXT NOT NULL,
    Code TEXT NOT NULL,
    TargetMobile TEXT NULL,
    TargetEmail TEXT NULL,
    ExpiresAt TEXT NOT NULL,
    IsUsed INTEGER NOT NULL DEFAULT 0,
    CreatedAt TEXT NOT NULL
);";
            command.ExecuteNonQuery();
        }

        using (var command = connection.CreateCommand())
        {
            command.CommandText = @"
CREATE TABLE IF NOT EXISTS AdminUsers (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    AdminUserId TEXT NOT NULL UNIQUE,
    FullName TEXT NOT NULL,
    Email TEXT NULL,
    Mobile TEXT NOT NULL,
    PasswordHash TEXT NOT NULL,
    Role TEXT NOT NULL DEFAULT 'Admin',
    IsActive INTEGER NOT NULL DEFAULT 1,
    CreatedAt TEXT NOT NULL,
    UpdatedAt TEXT NULL
);";
            command.ExecuteNonQuery();
        }

        using (var command = connection.CreateCommand())
        {
            command.CommandText = @"
CREATE TABLE IF NOT EXISTS Holidays (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Title TEXT NOT NULL,
    HolidayDate TEXT NOT NULL,
    DayOfWeek TEXT NULL,
    Type TEXT NOT NULL DEFAULT 'Public',
    Description TEXT NULL,
    IsOptional INTEGER NOT NULL DEFAULT 0,
    CreatedAt TEXT NOT NULL
);";
            command.ExecuteNonQuery();
        }

        using (var command = connection.CreateCommand())
        {
            command.CommandText = @"
CREATE TABLE IF NOT EXISTS EmployeeActivities (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    EmployeeId TEXT NOT NULL,
    EmployeeName TEXT NOT NULL,
    ActivityDate TEXT NOT NULL,
    Category TEXT NOT NULL DEFAULT 'General Work',
    Description TEXT NOT NULL,
    HoursSpent REAL NOT NULL DEFAULT 8.0,
    Status TEXT NOT NULL DEFAULT 'Completed',
    CreatedAt TEXT NOT NULL
);";
            command.ExecuteNonQuery();
        }

        ExecuteNonQuery(connection, "INSERT OR IGNORE INTO PortalSettings (SettingKey, SettingValue) VALUES ('AdminUserId', 'admin');");
        ExecuteNonQuery(connection, "INSERT OR IGNORE INTO PortalSettings (SettingKey, SettingValue) VALUES ('AdminPassword', 'admin123');");
        ExecuteNonQuery(connection, "INSERT OR IGNORE INTO PortalSettings (SettingKey, SettingValue) VALUES ('AdminEmail', 'admin@ssninfotech.com');");
        ExecuteNonQuery(connection, "INSERT OR IGNORE INTO PortalSettings (SettingKey, SettingValue) VALUES ('AdminMobile', '919888888888');");
        ExecuteNonQuery(connection, "INSERT OR IGNORE INTO PortalSettings (SettingKey, SettingValue) VALUES ('EmployeeDefaultPassword', '1234');");

        ExecuteNonQuery(connection, "INSERT OR IGNORE INTO AdminUsers (AdminUserId, FullName, Email, Mobile, PasswordHash, Role, IsActive, CreatedAt) VALUES ('admin', 'Admin / HR', 'admin@ssninfotech.com', '919888888888', 'admin123', 'Admin', 1, datetime('now'));");

        ExecuteNonQuery(connection, "CREATE INDEX IF NOT EXISTS IX_Requests_EmployeeId ON Requests(EmployeeId);");
        ExecuteNonQuery(connection, "CREATE INDEX IF NOT EXISTS IX_Requests_Status ON Requests(Status);");
        ExecuteNonQuery(connection, "CREATE INDEX IF NOT EXISTS IX_Requests_RequestType ON Requests(RequestType);");
        ExecuteNonQuery(connection, "CREATE INDEX IF NOT EXISTS IX_Requests_CreatedAt ON Requests(CreatedAt);");
        ExecuteNonQuery(connection, "CREATE INDEX IF NOT EXISTS IX_SalarySlips_Search ON SalarySlips(EmployeeId, Year, Month);");
        ExecuteNonQuery(connection, "CREATE UNIQUE INDEX IF NOT EXISTS UX_Attendance_Employee_Date ON AttendanceRecords(EmployeeId, AttendanceDate);");
        ExecuteNonQuery(connection, "CREATE INDEX IF NOT EXISTS IX_Attendance_Month ON AttendanceRecords(AttendanceDate, EmployeeId);");
        ExecuteNonQuery(connection, "CREATE UNIQUE INDEX IF NOT EXISTS UX_Payroll_Employee_Month ON PayrollRecords(EmployeeId, Year, Month);");
        ExecuteNonQuery(connection, "CREATE INDEX IF NOT EXISTS IX_Payroll_Month ON PayrollRecords(Year, Month);");

        SeedDefaultEmployeesIfEmpty(connection);
    }

    private static void ExecuteNonQuery(SqliteConnection connection, string sql)
    {
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }

    private static void EnsureColumn(SqliteConnection connection, string tableName, string columnName, string definition)
    {
        using var check = connection.CreateCommand();
        check.CommandText = $"PRAGMA table_info({tableName});";
        using var reader = check.ExecuteReader();
        while (reader.Read())
        {
            if (string.Equals(reader.GetString(reader.GetOrdinal("name")), columnName, StringComparison.OrdinalIgnoreCase))
                return;
        }

        using var add = connection.CreateCommand();
        add.CommandText = $"ALTER TABLE {tableName} ADD COLUMN {columnName} {definition};";
        add.ExecuteNonQuery();
    }


    private static readonly (string EmployeeId, string EmployeeName, string Department, string Designation, decimal MonthlyGrossSalary)[] DefaultEmployees = new[]
    {
        ("13", "Ambarish", "Operations", "Gis Analysis", 22000m),
        ("31", "Amit", "Operations", "Gis Analysis", 15000m),
        ("9", "Anusya", "Operations", "Gis Analysis", 26040m),
        ("37", "Ashwin D", "Operations", "Gis Analysis", 15000m),
        ("35", "Ashwini", "Operations", "Gis Analysis", 20000m),
        ("12", "Bhabhni", "Operations", "Gis Analysis", 18000m),
        ("28", "Gopika", "Operations", "Gis Analysis", 18000m),
        ("14", "Harish", "Operations", "Gis Analysis", 23000m),
        ("33", "Himanshu", "Operations", "Gis Analysis", 15000m),
        ("15", "Jeevithan", "Operations", "Gis Analysis", 23000m),
        ("2", "KANMANI", "Operations", "Gis Analysis", 2128.3m),
        ("3", "KANNA", "Operations", "Gis Analysis", 27221.7m),
        ("34", "Kashi", "Operations", "Gis Analysis", 15000m),
        ("4", "Yashas", "Operations", "Gis Analysis", 15000m),
        ("5", "MANI", "Operations", "Gis Analysis", 19758.75m),
        ("6", "MANJUNATH M", "Operations", "Gis Analysis", 22305m),
        ("7", "NAGAMANI BK", "Operations", "Gis Analysis", 0m),
        ("8", "NARAYAN", "Operations", "Gis Analysis", 20592m),
        ("32", "Peter", "Operations", "Gis Analysis", 15000m),
        ("20", "Poorni", "Operations", "Gis Analysis", 21000m),
        ("1", "Sampath", "Management", "Owner", 0m),
        ("19", "Sandeep", "Operations", "Gis Analysis", 20000m),
        ("30", "Sebeshwar", "Operations", "Gis Analysis", 15000m),
        ("40", "Shagup", "Operations", "Gis Analysis", 26000m),
        ("41", "Shushanth", "Operations", "Gis Analysis", 15000m),
        ("11", "SRIKANTH", "Operations", "Gis Analysis", 26208m),
        ("17", "Sudhakar", "Operations", "Gis Analysis", 16000m),
        ("22", "Sushma", "Operations", "Gis Analysis", 15000m),
        ("16", "Aarthi", "Operations", "Gis Analysis", 15000m),
        ("21", "Ashmi", "Operations", "Gis Analysis", 15000m),
        ("23", "Sushil", "Operations", "Gis Analysis", 15000m)
    };

    private static void SeedDefaultEmployeesIfEmpty(SqliteConnection connection)
    {
        using var countCommand = connection.CreateCommand();
        countCommand.CommandText = "SELECT COUNT(*) FROM Employees;";
        var count = Convert.ToInt32(countCommand.ExecuteScalar());
        if (count > 0) return;

        using var transaction = connection.BeginTransaction();
        foreach (var employee in DefaultEmployees)
        {
            SeedEmployee(connection, transaction, employee.EmployeeId, employee.EmployeeName, employee.Department, employee.Designation, employee.MonthlyGrossSalary);
        }
        transaction.Commit();
    }

    private static void SeedEmployee(SqliteConnection connection, SqliteTransaction transaction, string employeeId, string employeeName, string department, string designation, decimal gross)
    {
        var basic = Money(gross * 0.40m);
        var hra = Money(basic * 0.40m);
        var conveyance = gross <= 0 ? 0m : Math.Min(1600m, Math.Max(0m, gross - basic - hra));
        var medical = gross <= 0 ? 0m : Math.Min(1250m, Math.Max(0m, gross - basic - hra - conveyance));
        var special = Math.Max(0m, Money(gross - basic - hra - conveyance - medical));
        var now = DateTime.UtcNow.ToString("O");

        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = @"
INSERT INTO Employees
(EmployeeId, EmployeeName, Department, Designation, Mobile, Email, LoginPassword, JoinDate, EmploymentType, Location, IsActive,
 MonthlyGrossSalary, BasicSalary, Hra, ConveyanceAllowance, MedicalAllowance, SpecialAllowance, OtherAllowance, MinimumWageMonthly,
 ProfessionalTaxEnabled, PfEnabled, EsiEnabled, TdsAmount, OtherDeduction, CreatedAt, UpdatedAt)
VALUES
($EmployeeId, $EmployeeName, $Department, $Designation, $Mobile, $Email, $LoginPassword, $JoinDate, $EmploymentType, $Location, $IsActive,
 $MonthlyGrossSalary, $BasicSalary, $Hra, $ConveyanceAllowance, $MedicalAllowance, $SpecialAllowance, $OtherAllowance, $MinimumWageMonthly,
 $ProfessionalTaxEnabled, $PfEnabled, $EsiEnabled, $TdsAmount, $OtherDeduction, $CreatedAt, $UpdatedAt)
ON CONFLICT(EmployeeId) DO NOTHING;";
        command.Parameters.AddWithValue("$EmployeeId", employeeId);
        command.Parameters.AddWithValue("$EmployeeName", employeeName);
        command.Parameters.AddWithValue("$Department", department);
        command.Parameters.AddWithValue("$Designation", designation);
        command.Parameters.AddWithValue("$Mobile", DBNull.Value);
        command.Parameters.AddWithValue("$Email", DBNull.Value);
        command.Parameters.AddWithValue("$LoginPassword", "1234");
        command.Parameters.AddWithValue("$JoinDate", DBNull.Value);
        command.Parameters.AddWithValue("$EmploymentType", "Full Time");
        command.Parameters.AddWithValue("$Location", "Karnataka");
        command.Parameters.AddWithValue("$IsActive", 1);
        command.Parameters.AddWithValue("$MonthlyGrossSalary", gross);
        command.Parameters.AddWithValue("$BasicSalary", basic);
        command.Parameters.AddWithValue("$Hra", hra);
        command.Parameters.AddWithValue("$ConveyanceAllowance", conveyance);
        command.Parameters.AddWithValue("$MedicalAllowance", medical);
        command.Parameters.AddWithValue("$SpecialAllowance", special);
        command.Parameters.AddWithValue("$OtherAllowance", 0m);
        command.Parameters.AddWithValue("$MinimumWageMonthly", 0m);
        command.Parameters.AddWithValue("$ProfessionalTaxEnabled", 1);
        command.Parameters.AddWithValue("$PfEnabled", 0);
        command.Parameters.AddWithValue("$EsiEnabled", 0);
        command.Parameters.AddWithValue("$TdsAmount", 0m);
        command.Parameters.AddWithValue("$OtherDeduction", 0m);
        command.Parameters.AddWithValue("$CreatedAt", now);
        command.Parameters.AddWithValue("$UpdatedAt", now);
        command.ExecuteNonQuery();
    }

    private static decimal Money(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    public async Task SeedDefaultEmployeesAsync(bool overwriteExisting = true)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();

        if (overwriteExisting)
        {
            // v10 migration: old v9 sample used SSN001-style IDs.
            // Keep historical records safe, but make old sample IDs inactive so the real Team Office biometric codes are used.
            await using var deactivateOld = connection.CreateCommand();
            deactivateOld.Transaction = (SqliteTransaction)transaction;
            deactivateOld.CommandText = "UPDATE Employees SET IsActive = 0, UpdatedAt = $UpdatedAt WHERE EmployeeId LIKE 'SSN%';";
            deactivateOld.Parameters.AddWithValue("$UpdatedAt", DateTime.UtcNow.ToString("O"));
            await deactivateOld.ExecuteNonQueryAsync();
        }

        foreach (var employee in DefaultEmployees)
        {
            await using var command = connection.CreateCommand();
            command.Transaction = (SqliteTransaction)transaction;
            var gross = employee.MonthlyGrossSalary;
            var basic = Money(gross * 0.40m);
            var hra = Money(basic * 0.40m);
            var conveyance = gross <= 0 ? 0m : Math.Min(1600m, Math.Max(0m, gross - basic - hra));
            var medical = gross <= 0 ? 0m : Math.Min(1250m, Math.Max(0m, gross - basic - hra - conveyance));
            var special = Math.Max(0m, Money(gross - basic - hra - conveyance - medical));
            var now = DateTime.UtcNow.ToString("O");
            command.CommandText = overwriteExisting ? @"
INSERT INTO Employees
(EmployeeId, EmployeeName, Department, Designation, EmploymentType, Location, IsActive, MonthlyGrossSalary, BasicSalary, Hra, ConveyanceAllowance, MedicalAllowance, SpecialAllowance, OtherAllowance, MinimumWageMonthly, ProfessionalTaxEnabled, PfEnabled, EsiEnabled, TdsAmount, OtherDeduction, CreatedAt, UpdatedAt)
VALUES
($EmployeeId, $EmployeeName, $Department, $Designation, 'Full Time', 'Karnataka', $IsActive, $MonthlyGrossSalary, $BasicSalary, $Hra, $ConveyanceAllowance, $MedicalAllowance, $SpecialAllowance, 0, 0, 1, 0, 0, 0, 0, $CreatedAt, $UpdatedAt)
ON CONFLICT(EmployeeId) DO UPDATE SET
    EmployeeName = excluded.EmployeeName,
    Department = excluded.Department,
    Designation = excluded.Designation,
    EmploymentType = excluded.EmploymentType,
    Location = excluded.Location,
    IsActive = excluded.IsActive,
    MonthlyGrossSalary = excluded.MonthlyGrossSalary,
    BasicSalary = excluded.BasicSalary,
    Hra = excluded.Hra,
    ConveyanceAllowance = excluded.ConveyanceAllowance,
    MedicalAllowance = excluded.MedicalAllowance,
    SpecialAllowance = excluded.SpecialAllowance,
    OtherAllowance = excluded.OtherAllowance,
    ProfessionalTaxEnabled = 1,
    PfEnabled = 0,
    EsiEnabled = 0,
    UpdatedAt = excluded.UpdatedAt;" : @"
INSERT INTO Employees
(EmployeeId, EmployeeName, Department, Designation, EmploymentType, Location, IsActive, MonthlyGrossSalary, BasicSalary, Hra, ConveyanceAllowance, MedicalAllowance, SpecialAllowance, OtherAllowance, MinimumWageMonthly, ProfessionalTaxEnabled, PfEnabled, EsiEnabled, TdsAmount, OtherDeduction, CreatedAt, UpdatedAt)
VALUES
($EmployeeId, $EmployeeName, $Department, $Designation, 'Full Time', 'Karnataka', $IsActive, $MonthlyGrossSalary, $BasicSalary, $Hra, $ConveyanceAllowance, $MedicalAllowance, $SpecialAllowance, 0, 0, 1, 0, 0, 0, 0, $CreatedAt, $UpdatedAt)
ON CONFLICT(EmployeeId) DO NOTHING;";
            command.Parameters.AddWithValue("$EmployeeId", employee.EmployeeId);
            command.Parameters.AddWithValue("$EmployeeName", employee.EmployeeName);
            command.Parameters.AddWithValue("$Department", employee.Department);
            command.Parameters.AddWithValue("$Designation", employee.Designation);
            command.Parameters.AddWithValue("$IsActive", 1);
            command.Parameters.AddWithValue("$MonthlyGrossSalary", gross);
            command.Parameters.AddWithValue("$BasicSalary", basic);
            command.Parameters.AddWithValue("$Hra", hra);
            command.Parameters.AddWithValue("$ConveyanceAllowance", conveyance);
            command.Parameters.AddWithValue("$MedicalAllowance", medical);
            command.Parameters.AddWithValue("$SpecialAllowance", special);
            command.Parameters.AddWithValue("$CreatedAt", now);
            command.Parameters.AddWithValue("$UpdatedAt", now);
            await command.ExecuteNonQueryAsync();
        }
        await transaction.CommitAsync();
    }

    public async Task<long> InsertAsync(EmployeeRequest item)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = @"
INSERT INTO Requests
(EmployeeName, EmployeeId, EmployeeMobile, Department, RequestType, LeaveFrom, LeaveTo, OtDate, OtStartTime, OtEndTime, MealDate, MealType, SalaryMonth, SalaryYear, Reason, Status, AdminRemark, CreatedAt, UpdatedAt)
VALUES
($EmployeeName, $EmployeeId, $EmployeeMobile, $Department, $RequestType, $LeaveFrom, $LeaveTo, $OtDate, $OtStartTime, $OtEndTime, $MealDate, $MealType, $SalaryMonth, $SalaryYear, $Reason, $Status, $AdminRemark, $CreatedAt, $UpdatedAt);
SELECT last_insert_rowid();";

        AddParams(command, item);
        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt64(result);
    }

    public async Task<List<EmployeeRequest>> GetAllAsync(string? status = null, string? requestType = null, string? employeeId = null, long? requestId = null)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var where = new List<string>();
        if (!string.IsNullOrWhiteSpace(status)) where.Add("Status = $StatusFilter");
        if (!string.IsNullOrWhiteSpace(requestType)) where.Add("RequestType = $TypeFilter");
        if (!string.IsNullOrWhiteSpace(employeeId)) where.Add("lower(EmployeeId) = lower($EmployeeIdFilter)");
        if (requestId is > 0) where.Add("Id = $RequestIdFilter");

        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM Requests" +
            (where.Count > 0 ? " WHERE " + string.Join(" AND ", where) : "") +
            " ORDER BY datetime(CreatedAt) DESC, Id DESC";

        if (!string.IsNullOrWhiteSpace(status)) command.Parameters.AddWithValue("$StatusFilter", status);
        if (!string.IsNullOrWhiteSpace(requestType)) command.Parameters.AddWithValue("$TypeFilter", requestType);
        if (!string.IsNullOrWhiteSpace(employeeId)) command.Parameters.AddWithValue("$EmployeeIdFilter", employeeId.Trim());
        if (requestId is > 0) command.Parameters.AddWithValue("$RequestIdFilter", requestId.Value);

        var list = new List<EmployeeRequest>();
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync()) list.Add(ReadRequest(reader));
        return list;
    }

    public async Task<RequestSummary> GetRequestSummaryAsync()
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var summary = new RequestSummary();
        await using var command = connection.CreateCommand();
        command.CommandText = @"
SELECT
    COUNT(*) AS Total,
    SUM(CASE WHEN Status = 'Pending' THEN 1 ELSE 0 END) AS Pending,
    SUM(CASE WHEN Status = 'Approved' THEN 1 ELSE 0 END) AS Approved,
    SUM(CASE WHEN Status = 'Rejected' THEN 1 ELSE 0 END) AS Rejected,
    SUM(CASE WHEN RequestType = 'Leave' THEN 1 ELSE 0 END) AS LeaveCount,
    SUM(CASE WHEN RequestType = 'OT' THEN 1 ELSE 0 END) AS OTCount,
    SUM(CASE WHEN RequestType = 'Meal' THEN 1 ELSE 0 END) AS MealCount,
    SUM(CASE WHEN RequestType = 'SalarySlip' THEN 1 ELSE 0 END) AS SalarySlipCount
FROM Requests;";

        await using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            summary.Total = GetInt(reader, "Total");
            summary.Pending = GetInt(reader, "Pending");
            summary.Approved = GetInt(reader, "Approved");
            summary.Rejected = GetInt(reader, "Rejected");
            summary.Leave = GetInt(reader, "LeaveCount");
            summary.OT = GetInt(reader, "OTCount");
            summary.Meal = GetInt(reader, "MealCount");
            summary.SalarySlip = GetInt(reader, "SalarySlipCount");
        }

        return summary;
    }

    public async Task<EmployeeRequest?> GetByIdAsync(long id)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM Requests WHERE Id = $Id";
        command.Parameters.AddWithValue("$Id", id);

        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? ReadRequest(reader) : null;
    }

    public async Task UpdateStatusAsync(long id, string status, string? adminRemark)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = @"
UPDATE Requests
SET Status = $Status,
    AdminRemark = $AdminRemark,
    UpdatedAt = $UpdatedAt,
    NotificationStatus = NULL,
    NotificationSentAt = NULL,
    NotificationError = NULL
WHERE Id = $Id";
        command.Parameters.AddWithValue("$Id", id);
        command.Parameters.AddWithValue("$Status", status);
        command.Parameters.AddWithValue("$AdminRemark", (object?)adminRemark ?? DBNull.Value);
        command.Parameters.AddWithValue("$UpdatedAt", DateTime.UtcNow.ToString("O"));
        await command.ExecuteNonQueryAsync();
    }

    public async Task UpdateNotificationAsync(long id, string? notificationStatus, DateTime? notificationSentAt, string? notificationError)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = @"
UPDATE Requests
SET NotificationStatus = $NotificationStatus,
    NotificationSentAt = $NotificationSentAt,
    NotificationError = $NotificationError
WHERE Id = $Id";
        command.Parameters.AddWithValue("$Id", id);
        command.Parameters.AddWithValue("$NotificationStatus", (object?)notificationStatus ?? DBNull.Value);
        command.Parameters.AddWithValue("$NotificationSentAt", (object?)notificationSentAt?.ToString("O") ?? DBNull.Value);
        command.Parameters.AddWithValue("$NotificationError", (object?)notificationError ?? DBNull.Value);
        await command.ExecuteNonQueryAsync();
    }

    public async Task<string> ExportCsvAsync()
    {
        var rows = await GetAllAsync();
        var sb = new StringBuilder();
        sb.AppendLine("Id,EmployeeName,EmployeeId,EmployeeMobile,Department,RequestType,LeaveFrom,LeaveTo,OtDate,OtStartTime,OtEndTime,MealDate,MealType,SalaryMonth,SalaryYear,Reason,Status,AdminRemark,NotificationStatus,NotificationSentAt,NotificationError,CreatedAt,UpdatedAt");
        foreach (var r in rows)
        {
            sb.AppendLine(string.Join(',', new[]
            {
                Csv(r.Id.ToString()), Csv(r.EmployeeName), Csv(r.EmployeeId), Csv(r.EmployeeMobile), Csv(r.Department), Csv(r.RequestType),
                Csv(DateOnly(r.LeaveFrom)), Csv(DateOnly(r.LeaveTo)), Csv(DateOnly(r.OtDate)), Csv(r.OtStartTime), Csv(r.OtEndTime),
                Csv(DateOnly(r.MealDate)), Csv(r.MealType), Csv(r.SalaryMonth?.ToString()), Csv(r.SalaryYear?.ToString()),
                Csv(r.Reason), Csv(r.Status), Csv(r.AdminRemark), Csv(r.NotificationStatus),
                Csv(r.NotificationSentAt?.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss")), Csv(r.NotificationError),
                Csv(r.CreatedAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss")), Csv(r.UpdatedAt?.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"))
            }));
        }
        return sb.ToString();
    }

    public async Task<long> InsertSalarySlipAsync(SalarySlip item)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = @"
INSERT INTO SalarySlips
(EmployeeName, EmployeeId, Department, Month, Year, OriginalFileName, StoredFileName, AdminRemark, UploadedAt)
VALUES
($EmployeeName, $EmployeeId, $Department, $Month, $Year, $OriginalFileName, $StoredFileName, $AdminRemark, $UploadedAt);
SELECT last_insert_rowid();";
        command.Parameters.AddWithValue("$EmployeeName", item.EmployeeName.Trim());
        command.Parameters.AddWithValue("$EmployeeId", item.EmployeeId.Trim());
        command.Parameters.AddWithValue("$Department", (object?)item.Department?.Trim() ?? DBNull.Value);
        command.Parameters.AddWithValue("$Month", item.Month);
        command.Parameters.AddWithValue("$Year", item.Year);
        command.Parameters.AddWithValue("$OriginalFileName", item.OriginalFileName);
        command.Parameters.AddWithValue("$StoredFileName", item.StoredFileName);
        command.Parameters.AddWithValue("$AdminRemark", (object?)item.AdminRemark ?? DBNull.Value);
        command.Parameters.AddWithValue("$UploadedAt", item.UploadedAt.ToString("O"));
        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt64(result);
    }

    public async Task<List<SalarySlip>> GetSalarySlipsAsync(string? employeeId = null, int? month = null, int? year = null)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var where = new List<string>();
        if (!string.IsNullOrWhiteSpace(employeeId)) where.Add("lower(EmployeeId) = lower($EmployeeId)");
        if (month is > 0) where.Add("Month = $Month");
        if (year is > 0) where.Add("Year = $Year");

        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM SalarySlips" +
            (where.Count > 0 ? " WHERE " + string.Join(" AND ", where) : "") +
            " ORDER BY Year DESC, Month DESC, EmployeeId ASC, UploadedAt DESC";

        if (!string.IsNullOrWhiteSpace(employeeId)) command.Parameters.AddWithValue("$EmployeeId", employeeId.Trim());
        if (month is > 0) command.Parameters.AddWithValue("$Month", month.Value);
        if (year is > 0) command.Parameters.AddWithValue("$Year", year.Value);

        var list = new List<SalarySlip>();
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync()) list.Add(ReadSalarySlip(reader));
        return list;
    }

    public async Task<SalarySlip?> GetSalarySlipByIdAsync(long id)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM SalarySlips WHERE Id = $Id";
        command.Parameters.AddWithValue("$Id", id);

        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? ReadSalarySlip(reader) : null;
    }

    public async Task DeleteSalarySlipAsync(long id)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM SalarySlips WHERE Id = $Id";
        command.Parameters.AddWithValue("$Id", id);
        await command.ExecuteNonQueryAsync();
    }


    public async Task UpsertEmployeeAsync(EmployeeProfile item)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var now = DateTime.UtcNow.ToString("O");
        await using var command = connection.CreateCommand();
        command.CommandText = @"
INSERT INTO Employees
(EmployeeId, EmployeeName, Department, Designation, Mobile, Email, LoginPassword, JoinDate, EmploymentType, Location, IsActive,
 MonthlyGrossSalary, BasicSalary, Hra, ConveyanceAllowance, MedicalAllowance, SpecialAllowance, OtherAllowance, MinimumWageMonthly,
 ProfessionalTaxEnabled, PfEnabled, EsiEnabled, TdsAmount, OtherDeduction, CreatedAt, UpdatedAt)
VALUES
($EmployeeId, $EmployeeName, $Department, $Designation, $Mobile, $Email, $LoginPassword, $JoinDate, $EmploymentType, $Location, $IsActive,
 $MonthlyGrossSalary, $BasicSalary, $Hra, $ConveyanceAllowance, $MedicalAllowance, $SpecialAllowance, $OtherAllowance, $MinimumWageMonthly,
 $ProfessionalTaxEnabled, $PfEnabled, $EsiEnabled, $TdsAmount, $OtherDeduction, $CreatedAt, $UpdatedAt)
ON CONFLICT(EmployeeId) DO UPDATE SET
    EmployeeName = excluded.EmployeeName,
    Department = excluded.Department,
    Designation = excluded.Designation,
    Mobile = excluded.Mobile,
    Email = excluded.Email,
    LoginPassword = excluded.LoginPassword,
    JoinDate = excluded.JoinDate,
    EmploymentType = excluded.EmploymentType,
    Location = excluded.Location,
    IsActive = excluded.IsActive,
    MonthlyGrossSalary = excluded.MonthlyGrossSalary,
    BasicSalary = excluded.BasicSalary,
    Hra = excluded.Hra,
    ConveyanceAllowance = excluded.ConveyanceAllowance,
    MedicalAllowance = excluded.MedicalAllowance,
    SpecialAllowance = excluded.SpecialAllowance,
    OtherAllowance = excluded.OtherAllowance,
    MinimumWageMonthly = excluded.MinimumWageMonthly,
    ProfessionalTaxEnabled = excluded.ProfessionalTaxEnabled,
    PfEnabled = excluded.PfEnabled,
    EsiEnabled = excluded.EsiEnabled,
    TdsAmount = excluded.TdsAmount,
    OtherDeduction = excluded.OtherDeduction,
    UpdatedAt = excluded.UpdatedAt;";
        AddEmployeeParams(command, item, now);
        await command.ExecuteNonQueryAsync();
    }

    public async Task<List<EmployeeProfile>> GetEmployeesAsync(bool includeInactive = false, string? search = null)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var where = new List<string>();
        if (!includeInactive) where.Add("IsActive = 1");
        if (!string.IsNullOrWhiteSpace(search)) where.Add("(lower(EmployeeId) LIKE lower($Search) OR lower(EmployeeName) LIKE lower($Search) OR lower(ifnull(Department,'')) LIKE lower($Search))");

        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM Employees" +
            (where.Count > 0 ? " WHERE " + string.Join(" AND ", where) : "") +
            " ORDER BY IsActive DESC, EmployeeName ASC";
        if (!string.IsNullOrWhiteSpace(search)) command.Parameters.AddWithValue("$Search", "%" + search.Trim() + "%");

        var list = new List<EmployeeProfile>();
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync()) list.Add(ReadEmployee(reader));
        return list;
    }

    public async Task<EmployeeProfile?> GetEmployeeAsync(string employeeId)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM Employees WHERE lower(EmployeeId) = lower($EmployeeId)";
        command.Parameters.AddWithValue("$EmployeeId", employeeId.Trim());

        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? ReadEmployee(reader) : null;
    }

    public async Task SetEmployeeActiveAsync(string employeeId, bool isActive)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = "UPDATE Employees SET IsActive = $IsActive, UpdatedAt = $UpdatedAt WHERE lower(EmployeeId) = lower($EmployeeId)";
        command.Parameters.AddWithValue("$EmployeeId", employeeId.Trim());
        command.Parameters.AddWithValue("$IsActive", isActive ? 1 : 0);
        command.Parameters.AddWithValue("$UpdatedAt", DateTime.UtcNow.ToString("O"));
        await command.ExecuteNonQueryAsync();
    }

    public async Task<string> GetSettingAsync(string key, string fallback)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT SettingValue FROM PortalSettings WHERE SettingKey = $Key";
        command.Parameters.AddWithValue("$Key", key);
        var value = await command.ExecuteScalarAsync();
        return value?.ToString() ?? fallback;
    }

    public async Task<EmployeeProfile?> GetEmployeeByIdOrContactAsync(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return null;
        var clean = input.Trim();

        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = @"
SELECT * FROM Employees 
WHERE lower(EmployeeId) = lower($Search) 
   OR lower(ifnull(Email,'')) = lower($Search) 
   OR lower(ifnull(Mobile,'')) = lower($Search)
LIMIT 1;";
        command.Parameters.AddWithValue("$Search", clean);

        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? ReadEmployee(reader) : null;
    }

    public async Task CreateOtpAsync(string userId, string code, string? mobile, string? email, TimeSpan validFor)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var now = DateTime.UtcNow;
        var expiresAt = now.Add(validFor).ToString("O");

        await using var invalidateOld = connection.CreateCommand();
        invalidateOld.CommandText = "UPDATE OtpTokens SET IsUsed = 1 WHERE lower(UserId) = lower($UserId);";
        invalidateOld.Parameters.AddWithValue("$UserId", userId.Trim());
        await invalidateOld.ExecuteNonQueryAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = @"
INSERT INTO OtpTokens (UserId, Code, TargetMobile, TargetEmail, ExpiresAt, IsUsed, CreatedAt)
VALUES ($UserId, $Code, $TargetMobile, $TargetEmail, $ExpiresAt, 0, $CreatedAt);";
        command.Parameters.AddWithValue("$UserId", userId.Trim());
        command.Parameters.AddWithValue("$Code", code.Trim());
        command.Parameters.AddWithValue("$TargetMobile", (object?)mobile ?? DBNull.Value);
        command.Parameters.AddWithValue("$TargetEmail", (object?)email ?? DBNull.Value);
        command.Parameters.AddWithValue("$ExpiresAt", expiresAt);
        command.Parameters.AddWithValue("$CreatedAt", now.ToString("O"));

        await command.ExecuteNonQueryAsync();
    }

    public async Task<bool> ValidateOtpAsync(string userId, string code)
    {
        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(code)) return false;

        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = @"
SELECT Id, ExpiresAt, IsUsed FROM OtpTokens 
WHERE lower(UserId) = lower($UserId) AND Code = $Code AND IsUsed = 0
ORDER BY Id DESC LIMIT 1;";
        command.Parameters.AddWithValue("$UserId", userId.Trim());
        command.Parameters.AddWithValue("$Code", code.Trim());

        await using var reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return false;

        var id = reader.GetInt64(0);
        var expiresAtStr = reader.GetString(1);
        if (!DateTime.TryParse(expiresAtStr, out var expiresAt) || DateTime.UtcNow > expiresAt)
        {
            return false;
        }

        await using var markUsed = connection.CreateCommand();
        markUsed.CommandText = "UPDATE OtpTokens SET IsUsed = 1 WHERE Id = $Id;";
        markUsed.Parameters.AddWithValue("$Id", id);
        await markUsed.ExecuteNonQueryAsync();

        return true;
    }

    public async Task<AdminProfile?> GetAdminUserAsync(string adminUserId)
    {
        if (string.IsNullOrWhiteSpace(adminUserId)) return null;

        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM AdminUsers WHERE lower(AdminUserId) = lower($AdminUserId) LIMIT 1;";
        command.Parameters.AddWithValue("$AdminUserId", adminUserId.Trim());

        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? ReadAdminProfile(reader) : null;
    }

    public async Task<AdminProfile?> GetAdminUserByMobileOrEmailAsync(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return null;
        var clean = input.Trim();

        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = @"
SELECT * FROM AdminUsers 
WHERE lower(AdminUserId) = lower($Search) 
   OR lower(ifnull(Email,'')) = lower($Search) 
   OR lower(ifnull(Mobile,'')) = lower($Search)
LIMIT 1;";
        command.Parameters.AddWithValue("$Search", clean);

        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? ReadAdminProfile(reader) : null;
    }

    public async Task RegisterAdminUserAsync(string adminUserId, string fullName, string email, string mobile, string password)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var now = DateTime.UtcNow.ToString("O");
        await using var command = connection.CreateCommand();
        command.CommandText = @"
INSERT INTO AdminUsers (AdminUserId, FullName, Email, Mobile, PasswordHash, Role, IsActive, CreatedAt, UpdatedAt)
VALUES ($AdminUserId, $FullName, $Email, $Mobile, $PasswordHash, 'Admin', 1, $CreatedAt, $UpdatedAt)
ON CONFLICT(AdminUserId) DO UPDATE SET
    FullName = excluded.FullName,
    Email = excluded.Email,
    Mobile = excluded.Mobile,
    PasswordHash = excluded.PasswordHash,
    UpdatedAt = excluded.UpdatedAt;";

        command.Parameters.AddWithValue("$AdminUserId", adminUserId.Trim());
        command.Parameters.AddWithValue("$FullName", fullName.Trim());
        command.Parameters.AddWithValue("$Email", (object?)email?.Trim() ?? DBNull.Value);
        command.Parameters.AddWithValue("$Mobile", mobile.Trim());
        command.Parameters.AddWithValue("$PasswordHash", password);
        command.Parameters.AddWithValue("$CreatedAt", now);
        command.Parameters.AddWithValue("$UpdatedAt", now);

        await command.ExecuteNonQueryAsync();

        await SetSettingAsync("AdminUserId", adminUserId.Trim());
        await SetSettingAsync("AdminEmail", email?.Trim() ?? "");
        await SetSettingAsync("AdminMobile", mobile.Trim());
        await SetSettingAsync("AdminPassword", password);
    }

    private static AdminProfile ReadAdminProfile(SqliteDataReader reader)
    {
        return new AdminProfile
        {
            Id = reader.GetInt64(reader.GetOrdinal("Id")),
            AdminUserId = reader.GetString(reader.GetOrdinal("AdminUserId")),
            FullName = reader.GetString(reader.GetOrdinal("FullName")),
            Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? "" : reader.GetString(reader.GetOrdinal("Email")),
            Mobile = reader.GetString(reader.GetOrdinal("Mobile")),
            PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
            Role = reader.GetString(reader.GetOrdinal("Role")),
            IsActive = reader.GetInt32(reader.GetOrdinal("IsActive")) == 1,
            CreatedAt = DateTime.TryParse(reader.GetString(reader.GetOrdinal("CreatedAt")), out var c) ? c : DateTime.UtcNow
        };
    }

    public async Task SetSettingAsync(string key, string value)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = @"
INSERT INTO PortalSettings (SettingKey, SettingValue) VALUES ($Key, $Value)
ON CONFLICT(SettingKey) DO UPDATE SET SettingValue = excluded.SettingValue;";
        command.Parameters.AddWithValue("$Key", key);
        command.Parameters.AddWithValue("$Value", value);
        await command.ExecuteNonQueryAsync();
    }

    public async Task UpsertAttendanceAsync(AttendanceRecord item)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = @"
INSERT INTO AttendanceRecords
(EmployeeId, EmployeeName, AttendanceDate, InTime, OutTime, WorkHours, OtHours, Status, Source, DeviceId, Remarks, CreatedAt)
VALUES
($EmployeeId, $EmployeeName, $AttendanceDate, $InTime, $OutTime, $WorkHours, $OtHours, $Status, $Source, $DeviceId, $Remarks, $CreatedAt)
ON CONFLICT(EmployeeId, AttendanceDate) DO UPDATE SET
    EmployeeName = excluded.EmployeeName,
    InTime = excluded.InTime,
    OutTime = excluded.OutTime,
    WorkHours = excluded.WorkHours,
    OtHours = excluded.OtHours,
    Status = excluded.Status,
    Source = excluded.Source,
    DeviceId = excluded.DeviceId,
    Remarks = excluded.Remarks,
    CreatedAt = excluded.CreatedAt;";
        AddAttendanceParams(command, item);
        await command.ExecuteNonQueryAsync();
    }

    public async Task DeleteAttendanceAsync(long id)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM AttendanceRecords WHERE Id = $Id";
        command.Parameters.AddWithValue("$Id", id);
        await command.ExecuteNonQueryAsync();
    }

    public async Task<List<AttendanceRecord>> GetAttendanceAsync(int month, int year, string? employeeId = null)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var start = new DateTime(year, month, 1).ToString("yyyy-MM-dd");
        var end = new DateTime(year, month, DateTime.DaysInMonth(year, month)).ToString("yyyy-MM-dd");

        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM AttendanceRecords WHERE AttendanceDate >= $Start AND AttendanceDate <= $End" +
            (!string.IsNullOrWhiteSpace(employeeId) ? " AND lower(EmployeeId) = lower($EmployeeId)" : "") +
            " ORDER BY AttendanceDate DESC, EmployeeId ASC";
        command.Parameters.AddWithValue("$Start", start);
        command.Parameters.AddWithValue("$End", end);
        if (!string.IsNullOrWhiteSpace(employeeId)) command.Parameters.AddWithValue("$EmployeeId", employeeId.Trim());

        var list = new List<AttendanceRecord>();
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync()) list.Add(ReadAttendance(reader));
        return list;
    }

    public async Task UpsertPayrollRecordAsync(PayrollRecord item)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = @"
INSERT INTO PayrollRecords
(EmployeeId, EmployeeName, Department, Month, Year, CalendarDays, PresentDays, PaidLeaveDays, WeekOffDays, HolidayDays, HalfDays, AbsentDays, PayableDays, OtHours,
 MonthlyGrossSalary, EarnedBasic, EarnedHra, EarnedConveyance, EarnedMedical, EarnedSpecial, EarnedOther, OtAmount, GrossPay,
 ProfessionalTax, PfDeduction, EsiDeduction, TdsAmount, OtherDeduction, TotalDeduction, NetPay, MinimumWageMonthly, ComplianceStatus, Remarks, GeneratedAt)
VALUES
($EmployeeId, $EmployeeName, $Department, $Month, $Year, $CalendarDays, $PresentDays, $PaidLeaveDays, $WeekOffDays, $HolidayDays, $HalfDays, $AbsentDays, $PayableDays, $OtHours,
 $MonthlyGrossSalary, $EarnedBasic, $EarnedHra, $EarnedConveyance, $EarnedMedical, $EarnedSpecial, $EarnedOther, $OtAmount, $GrossPay,
 $ProfessionalTax, $PfDeduction, $EsiDeduction, $TdsAmount, $OtherDeduction, $TotalDeduction, $NetPay, $MinimumWageMonthly, $ComplianceStatus, $Remarks, $GeneratedAt)
ON CONFLICT(EmployeeId, Year, Month) DO UPDATE SET
    EmployeeName = excluded.EmployeeName,
    Department = excluded.Department,
    CalendarDays = excluded.CalendarDays,
    PresentDays = excluded.PresentDays,
    PaidLeaveDays = excluded.PaidLeaveDays,
    WeekOffDays = excluded.WeekOffDays,
    HolidayDays = excluded.HolidayDays,
    HalfDays = excluded.HalfDays,
    AbsentDays = excluded.AbsentDays,
    PayableDays = excluded.PayableDays,
    OtHours = excluded.OtHours,
    MonthlyGrossSalary = excluded.MonthlyGrossSalary,
    EarnedBasic = excluded.EarnedBasic,
    EarnedHra = excluded.EarnedHra,
    EarnedConveyance = excluded.EarnedConveyance,
    EarnedMedical = excluded.EarnedMedical,
    EarnedSpecial = excluded.EarnedSpecial,
    EarnedOther = excluded.EarnedOther,
    OtAmount = excluded.OtAmount,
    GrossPay = excluded.GrossPay,
    ProfessionalTax = excluded.ProfessionalTax,
    PfDeduction = excluded.PfDeduction,
    EsiDeduction = excluded.EsiDeduction,
    TdsAmount = excluded.TdsAmount,
    OtherDeduction = excluded.OtherDeduction,
    TotalDeduction = excluded.TotalDeduction,
    NetPay = excluded.NetPay,
    MinimumWageMonthly = excluded.MinimumWageMonthly,
    ComplianceStatus = excluded.ComplianceStatus,
    Remarks = excluded.Remarks,
    GeneratedAt = excluded.GeneratedAt;";
        AddPayrollParams(command, item);
        await command.ExecuteNonQueryAsync();
    }

    public async Task<List<PayrollRecord>> GetPayrollRecordsAsync(int? month = null, int? year = null, string? employeeId = null)
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var where = new List<string>();
        if (month is > 0) where.Add("Month = $Month");
        if (year is > 0) where.Add("Year = $Year");
        if (!string.IsNullOrWhiteSpace(employeeId)) where.Add("lower(EmployeeId) = lower($EmployeeId)");

        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM PayrollRecords" +
            (where.Count > 0 ? " WHERE " + string.Join(" AND ", where) : "") +
            " ORDER BY Year DESC, Month DESC, EmployeeName ASC";
        if (month is > 0) command.Parameters.AddWithValue("$Month", month.Value);
        if (year is > 0) command.Parameters.AddWithValue("$Year", year.Value);
        if (!string.IsNullOrWhiteSpace(employeeId)) command.Parameters.AddWithValue("$EmployeeId", employeeId.Trim());

        var list = new List<PayrollRecord>();
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync()) list.Add(ReadPayroll(reader));
        return list;
    }

    public async Task<PayrollRecord?> GetPayrollRecordAsync(string employeeId, int month, int year)
    {
        var list = await GetPayrollRecordsAsync(month, year, employeeId);
        return list.FirstOrDefault();
    }

    public async Task<string> ExportPayrollCsvAsync(int month, int year)
    {
        var rows = await GetPayrollRecordsAsync(month, year);
        var sb = new StringBuilder();
        sb.AppendLine("EmployeeId,EmployeeName,Department,Month,Year,CalendarDays,PresentDays,PaidLeaveDays,WeekOffDays,HolidayDays,HalfDays,AbsentDays,PayableDays,OtHours,MonthlyGrossSalary,EarnedBasic,EarnedHra,EarnedConveyance,EarnedMedical,EarnedSpecial,EarnedOther,OtAmount,GrossPay,ProfessionalTax,PF,ESI,TDS,OtherDeduction,TotalDeduction,NetPay,MinimumWageMonthly,ComplianceStatus,Remarks,GeneratedAt");
        foreach (var r in rows)
        {
            sb.AppendLine(string.Join(',', new[]
            {
                Csv(r.EmployeeId), Csv(r.EmployeeName), Csv(r.Department), Csv(r.Month.ToString()), Csv(r.Year.ToString()),
                Csv(r.CalendarDays.ToString()), Csv(r.PresentDays.ToString("0.##")), Csv(r.PaidLeaveDays.ToString("0.##")), Csv(r.WeekOffDays.ToString("0.##")), Csv(r.HolidayDays.ToString("0.##")), Csv(r.HalfDays.ToString("0.##")), Csv(r.AbsentDays.ToString("0.##")), Csv(r.PayableDays.ToString("0.##")), Csv(r.OtHours.ToString("0.##")),
                Csv(r.MonthlyGrossSalary.ToString("0.00")), Csv(r.EarnedBasic.ToString("0.00")), Csv(r.EarnedHra.ToString("0.00")), Csv(r.EarnedConveyance.ToString("0.00")), Csv(r.EarnedMedical.ToString("0.00")), Csv(r.EarnedSpecial.ToString("0.00")), Csv(r.EarnedOther.ToString("0.00")), Csv(r.OtAmount.ToString("0.00")), Csv(r.GrossPay.ToString("0.00")),
                Csv(r.ProfessionalTax.ToString("0.00")), Csv(r.PfDeduction.ToString("0.00")), Csv(r.EsiDeduction.ToString("0.00")), Csv(r.TdsAmount.ToString("0.00")), Csv(r.OtherDeduction.ToString("0.00")), Csv(r.TotalDeduction.ToString("0.00")), Csv(r.NetPay.ToString("0.00")),
                Csv(r.MinimumWageMonthly.ToString("0.00")), Csv(r.ComplianceStatus), Csv(r.Remarks), Csv(r.GeneratedAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"))
            }));
        }
        return sb.ToString();
    }

    private static string Csv(string? value)
    {
        value ??= string.Empty;
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }

    private static string? DateOnly(DateTime? value) => value?.ToString("yyyy-MM-dd");

    private static void AddParams(SqliteCommand command, EmployeeRequest item)
    {
        command.Parameters.AddWithValue("$EmployeeName", item.EmployeeName.Trim());
        command.Parameters.AddWithValue("$EmployeeId", item.EmployeeId.Trim());
        command.Parameters.AddWithValue("$EmployeeMobile", (object?)item.EmployeeMobile?.Trim() ?? DBNull.Value);
        command.Parameters.AddWithValue("$Department", item.Department.Trim());
        command.Parameters.AddWithValue("$RequestType", item.RequestType.Trim());
        command.Parameters.AddWithValue("$LeaveFrom", (object?)DateOnly(item.LeaveFrom) ?? DBNull.Value);
        command.Parameters.AddWithValue("$LeaveTo", (object?)DateOnly(item.LeaveTo) ?? DBNull.Value);
        command.Parameters.AddWithValue("$OtDate", (object?)DateOnly(item.OtDate) ?? DBNull.Value);
        command.Parameters.AddWithValue("$OtStartTime", (object?)item.OtStartTime ?? DBNull.Value);
        command.Parameters.AddWithValue("$OtEndTime", (object?)item.OtEndTime ?? DBNull.Value);
        command.Parameters.AddWithValue("$MealDate", (object?)DateOnly(item.MealDate) ?? DBNull.Value);
        command.Parameters.AddWithValue("$MealType", (object?)item.MealType ?? DBNull.Value);
        command.Parameters.AddWithValue("$SalaryMonth", (object?)item.SalaryMonth ?? DBNull.Value);
        command.Parameters.AddWithValue("$SalaryYear", (object?)item.SalaryYear ?? DBNull.Value);
        command.Parameters.AddWithValue("$Reason", item.Reason.Trim());
        command.Parameters.AddWithValue("$Status", item.Status);
        command.Parameters.AddWithValue("$AdminRemark", (object?)item.AdminRemark ?? DBNull.Value);
        command.Parameters.AddWithValue("$CreatedAt", item.CreatedAt.ToString("O"));
        command.Parameters.AddWithValue("$UpdatedAt", (object?)item.UpdatedAt?.ToString("O") ?? DBNull.Value);
    }


    private static void AddEmployeeParams(SqliteCommand command, EmployeeProfile item, string now)
    {
        command.Parameters.AddWithValue("$EmployeeId", item.EmployeeId.Trim());
        command.Parameters.AddWithValue("$EmployeeName", item.EmployeeName.Trim());
        command.Parameters.AddWithValue("$Department", (object?)item.Department?.Trim() ?? DBNull.Value);
        command.Parameters.AddWithValue("$Designation", (object?)item.Designation?.Trim() ?? DBNull.Value);
        command.Parameters.AddWithValue("$Mobile", (object?)item.Mobile?.Trim() ?? DBNull.Value);
        command.Parameters.AddWithValue("$Email", (object?)item.Email?.Trim() ?? DBNull.Value);
        command.Parameters.AddWithValue("$LoginPassword", string.IsNullOrWhiteSpace(item.LoginPassword) ? "1234" : item.LoginPassword.Trim());
        command.Parameters.AddWithValue("$JoinDate", (object?)DateOnly(item.JoinDate) ?? DBNull.Value);
        command.Parameters.AddWithValue("$EmploymentType", string.IsNullOrWhiteSpace(item.EmploymentType) ? "Full Time" : item.EmploymentType.Trim());
        command.Parameters.AddWithValue("$Location", string.IsNullOrWhiteSpace(item.Location) ? "Karnataka" : item.Location.Trim());
        command.Parameters.AddWithValue("$IsActive", item.IsActive ? 1 : 0);
        command.Parameters.AddWithValue("$MonthlyGrossSalary", item.MonthlyGrossSalary);
        command.Parameters.AddWithValue("$BasicSalary", item.BasicSalary);
        command.Parameters.AddWithValue("$Hra", item.Hra);
        command.Parameters.AddWithValue("$ConveyanceAllowance", item.ConveyanceAllowance);
        command.Parameters.AddWithValue("$MedicalAllowance", item.MedicalAllowance);
        command.Parameters.AddWithValue("$SpecialAllowance", item.SpecialAllowance);
        command.Parameters.AddWithValue("$OtherAllowance", item.OtherAllowance);
        command.Parameters.AddWithValue("$MinimumWageMonthly", item.MinimumWageMonthly);
        command.Parameters.AddWithValue("$ProfessionalTaxEnabled", item.ProfessionalTaxEnabled ? 1 : 0);
        command.Parameters.AddWithValue("$PfEnabled", item.PfEnabled ? 1 : 0);
        command.Parameters.AddWithValue("$EsiEnabled", item.EsiEnabled ? 1 : 0);
        command.Parameters.AddWithValue("$TdsAmount", item.TdsAmount);
        command.Parameters.AddWithValue("$OtherDeduction", item.OtherDeduction);
        command.Parameters.AddWithValue("$CreatedAt", item.CreatedAt == default ? now : item.CreatedAt.ToString("O"));
        command.Parameters.AddWithValue("$UpdatedAt", now);
    }

    private static void AddAttendanceParams(SqliteCommand command, AttendanceRecord item)
    {
        command.Parameters.AddWithValue("$EmployeeId", item.EmployeeId.Trim());
        command.Parameters.AddWithValue("$EmployeeName", (object?)item.EmployeeName?.Trim() ?? DBNull.Value);
        command.Parameters.AddWithValue("$AttendanceDate", item.AttendanceDate.ToString("yyyy-MM-dd"));
        command.Parameters.AddWithValue("$InTime", (object?)item.InTime ?? DBNull.Value);
        command.Parameters.AddWithValue("$OutTime", (object?)item.OutTime ?? DBNull.Value);
        command.Parameters.AddWithValue("$WorkHours", item.WorkHours);
        command.Parameters.AddWithValue("$OtHours", item.OtHours);
        command.Parameters.AddWithValue("$Status", string.IsNullOrWhiteSpace(item.Status) ? "Present" : item.Status.Trim());
        command.Parameters.AddWithValue("$Source", string.IsNullOrWhiteSpace(item.Source) ? "Manual" : item.Source.Trim());
        command.Parameters.AddWithValue("$DeviceId", (object?)item.DeviceId ?? DBNull.Value);
        command.Parameters.AddWithValue("$Remarks", (object?)item.Remarks ?? DBNull.Value);
        command.Parameters.AddWithValue("$CreatedAt", DateTime.UtcNow.ToString("O"));
    }

    private static void AddPayrollParams(SqliteCommand command, PayrollRecord item)
    {
        command.Parameters.AddWithValue("$EmployeeId", item.EmployeeId.Trim());
        command.Parameters.AddWithValue("$EmployeeName", item.EmployeeName.Trim());
        command.Parameters.AddWithValue("$Department", (object?)item.Department?.Trim() ?? DBNull.Value);
        command.Parameters.AddWithValue("$Month", item.Month);
        command.Parameters.AddWithValue("$Year", item.Year);
        command.Parameters.AddWithValue("$CalendarDays", item.CalendarDays);
        command.Parameters.AddWithValue("$PresentDays", item.PresentDays);
        command.Parameters.AddWithValue("$PaidLeaveDays", item.PaidLeaveDays);
        command.Parameters.AddWithValue("$WeekOffDays", item.WeekOffDays);
        command.Parameters.AddWithValue("$HolidayDays", item.HolidayDays);
        command.Parameters.AddWithValue("$HalfDays", item.HalfDays);
        command.Parameters.AddWithValue("$AbsentDays", item.AbsentDays);
        command.Parameters.AddWithValue("$PayableDays", item.PayableDays);
        command.Parameters.AddWithValue("$OtHours", item.OtHours);
        command.Parameters.AddWithValue("$MonthlyGrossSalary", item.MonthlyGrossSalary);
        command.Parameters.AddWithValue("$EarnedBasic", item.EarnedBasic);
        command.Parameters.AddWithValue("$EarnedHra", item.EarnedHra);
        command.Parameters.AddWithValue("$EarnedConveyance", item.EarnedConveyance);
        command.Parameters.AddWithValue("$EarnedMedical", item.EarnedMedical);
        command.Parameters.AddWithValue("$EarnedSpecial", item.EarnedSpecial);
        command.Parameters.AddWithValue("$EarnedOther", item.EarnedOther);
        command.Parameters.AddWithValue("$OtAmount", item.OtAmount);
        command.Parameters.AddWithValue("$GrossPay", item.GrossPay);
        command.Parameters.AddWithValue("$ProfessionalTax", item.ProfessionalTax);
        command.Parameters.AddWithValue("$PfDeduction", item.PfDeduction);
        command.Parameters.AddWithValue("$EsiDeduction", item.EsiDeduction);
        command.Parameters.AddWithValue("$TdsAmount", item.TdsAmount);
        command.Parameters.AddWithValue("$OtherDeduction", item.OtherDeduction);
        command.Parameters.AddWithValue("$TotalDeduction", item.TotalDeduction);
        command.Parameters.AddWithValue("$NetPay", item.NetPay);
        command.Parameters.AddWithValue("$MinimumWageMonthly", item.MinimumWageMonthly);
        command.Parameters.AddWithValue("$ComplianceStatus", item.ComplianceStatus);
        command.Parameters.AddWithValue("$Remarks", (object?)item.Remarks ?? DBNull.Value);
        command.Parameters.AddWithValue("$GeneratedAt", item.GeneratedAt.ToString("O"));
    }

    private static EmployeeProfile ReadEmployee(SqliteDataReader reader)
    {
        return new EmployeeProfile
        {
            Id = reader.GetInt64(reader.GetOrdinal("Id")),
            EmployeeId = reader.GetString(reader.GetOrdinal("EmployeeId")),
            EmployeeName = reader.GetString(reader.GetOrdinal("EmployeeName")),
            Department = GetNullableString(reader, "Department"),
            Designation = GetNullableString(reader, "Designation"),
            Mobile = GetNullableString(reader, "Mobile"),
            Email = GetNullableString(reader, "Email"),
            LoginPassword = GetNullableString(reader, "LoginPassword") ?? "1234",
            JoinDate = GetDate(reader, "JoinDate"),
            EmploymentType = GetNullableString(reader, "EmploymentType") ?? "Full Time",
            Location = GetNullableString(reader, "Location") ?? "Karnataka",
            IsActive = GetBool(reader, "IsActive"),
            MonthlyGrossSalary = GetDecimal(reader, "MonthlyGrossSalary"),
            BasicSalary = GetDecimal(reader, "BasicSalary"),
            Hra = GetDecimal(reader, "Hra"),
            ConveyanceAllowance = GetDecimal(reader, "ConveyanceAllowance"),
            MedicalAllowance = GetDecimal(reader, "MedicalAllowance"),
            SpecialAllowance = GetDecimal(reader, "SpecialAllowance"),
            OtherAllowance = GetDecimal(reader, "OtherAllowance"),
            MinimumWageMonthly = GetDecimal(reader, "MinimumWageMonthly"),
            ProfessionalTaxEnabled = GetBool(reader, "ProfessionalTaxEnabled"),
            PfEnabled = GetBool(reader, "PfEnabled"),
            EsiEnabled = GetBool(reader, "EsiEnabled"),
            TdsAmount = GetDecimal(reader, "TdsAmount"),
            OtherDeduction = GetDecimal(reader, "OtherDeduction"),
            CreatedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal("CreatedAt"))).ToUniversalTime(),
            UpdatedAt = GetDate(reader, "UpdatedAt")?.ToUniversalTime()
        };
    }

    private static AttendanceRecord ReadAttendance(SqliteDataReader reader)
    {
        return new AttendanceRecord
        {
            Id = reader.GetInt64(reader.GetOrdinal("Id")),
            EmployeeId = reader.GetString(reader.GetOrdinal("EmployeeId")),
            EmployeeName = GetNullableString(reader, "EmployeeName"),
            AttendanceDate = DateTime.Parse(reader.GetString(reader.GetOrdinal("AttendanceDate"))),
            InTime = GetNullableString(reader, "InTime"),
            OutTime = GetNullableString(reader, "OutTime"),
            WorkHours = GetDecimal(reader, "WorkHours"),
            OtHours = GetDecimal(reader, "OtHours"),
            Status = reader.GetString(reader.GetOrdinal("Status")),
            Source = reader.GetString(reader.GetOrdinal("Source")),
            DeviceId = GetNullableString(reader, "DeviceId"),
            Remarks = GetNullableString(reader, "Remarks"),
            CreatedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal("CreatedAt"))).ToUniversalTime()
        };
    }

    private static PayrollRecord ReadPayroll(SqliteDataReader reader)
    {
        return new PayrollRecord
        {
            Id = reader.GetInt64(reader.GetOrdinal("Id")),
            EmployeeId = reader.GetString(reader.GetOrdinal("EmployeeId")),
            EmployeeName = reader.GetString(reader.GetOrdinal("EmployeeName")),
            Department = GetNullableString(reader, "Department"),
            Month = reader.GetInt32(reader.GetOrdinal("Month")),
            Year = reader.GetInt32(reader.GetOrdinal("Year")),
            CalendarDays = reader.GetInt32(reader.GetOrdinal("CalendarDays")),
            PresentDays = GetDecimal(reader, "PresentDays"),
            PaidLeaveDays = GetDecimal(reader, "PaidLeaveDays"),
            WeekOffDays = GetDecimal(reader, "WeekOffDays"),
            HolidayDays = GetDecimal(reader, "HolidayDays"),
            HalfDays = GetDecimal(reader, "HalfDays"),
            AbsentDays = GetDecimal(reader, "AbsentDays"),
            PayableDays = GetDecimal(reader, "PayableDays"),
            OtHours = GetDecimal(reader, "OtHours"),
            MonthlyGrossSalary = GetDecimal(reader, "MonthlyGrossSalary"),
            EarnedBasic = GetDecimal(reader, "EarnedBasic"),
            EarnedHra = GetDecimal(reader, "EarnedHra"),
            EarnedConveyance = GetDecimal(reader, "EarnedConveyance"),
            EarnedMedical = GetDecimal(reader, "EarnedMedical"),
            EarnedSpecial = GetDecimal(reader, "EarnedSpecial"),
            EarnedOther = GetDecimal(reader, "EarnedOther"),
            OtAmount = GetDecimal(reader, "OtAmount"),
            GrossPay = GetDecimal(reader, "GrossPay"),
            ProfessionalTax = GetDecimal(reader, "ProfessionalTax"),
            PfDeduction = GetDecimal(reader, "PfDeduction"),
            EsiDeduction = GetDecimal(reader, "EsiDeduction"),
            TdsAmount = GetDecimal(reader, "TdsAmount"),
            OtherDeduction = GetDecimal(reader, "OtherDeduction"),
            TotalDeduction = GetDecimal(reader, "TotalDeduction"),
            NetPay = GetDecimal(reader, "NetPay"),
            MinimumWageMonthly = GetDecimal(reader, "MinimumWageMonthly"),
            ComplianceStatus = reader.GetString(reader.GetOrdinal("ComplianceStatus")),
            Remarks = GetNullableString(reader, "Remarks"),
            GeneratedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal("GeneratedAt"))).ToUniversalTime()
        };
    }

    private static EmployeeRequest ReadRequest(SqliteDataReader reader)
    {
        return new EmployeeRequest
        {
            Id = reader.GetInt64(reader.GetOrdinal("Id")),
            EmployeeName = reader.GetString(reader.GetOrdinal("EmployeeName")),
            EmployeeId = reader.GetString(reader.GetOrdinal("EmployeeId")),
            EmployeeMobile = GetNullableString(reader, "EmployeeMobile"),
            Department = reader.GetString(reader.GetOrdinal("Department")),
            RequestType = reader.GetString(reader.GetOrdinal("RequestType")),
            LeaveFrom = GetDate(reader, "LeaveFrom"),
            LeaveTo = GetDate(reader, "LeaveTo"),
            OtDate = GetDate(reader, "OtDate"),
            OtStartTime = GetNullableString(reader, "OtStartTime"),
            OtEndTime = GetNullableString(reader, "OtEndTime"),
            MealDate = GetDate(reader, "MealDate"),
            MealType = GetNullableString(reader, "MealType"),
            SalaryMonth = GetNullableInt(reader, "SalaryMonth"),
            SalaryYear = GetNullableInt(reader, "SalaryYear"),
            Reason = reader.GetString(reader.GetOrdinal("Reason")),
            Status = reader.GetString(reader.GetOrdinal("Status")),
            AdminRemark = GetNullableString(reader, "AdminRemark"),
            CreatedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal("CreatedAt"))).ToUniversalTime(),
            UpdatedAt = GetDate(reader, "UpdatedAt")?.ToUniversalTime(),
            NotificationStatus = GetNullableString(reader, "NotificationStatus"),
            NotificationSentAt = GetDate(reader, "NotificationSentAt")?.ToUniversalTime(),
            NotificationError = GetNullableString(reader, "NotificationError")
        };
    }

    private static SalarySlip ReadSalarySlip(SqliteDataReader reader)
    {
        return new SalarySlip
        {
            Id = reader.GetInt64(reader.GetOrdinal("Id")),
            EmployeeName = reader.GetString(reader.GetOrdinal("EmployeeName")),
            EmployeeId = reader.GetString(reader.GetOrdinal("EmployeeId")),
            Department = GetNullableString(reader, "Department"),
            Month = reader.GetInt32(reader.GetOrdinal("Month")),
            Year = reader.GetInt32(reader.GetOrdinal("Year")),
            OriginalFileName = reader.GetString(reader.GetOrdinal("OriginalFileName")),
            StoredFileName = reader.GetString(reader.GetOrdinal("StoredFileName")),
            AdminRemark = GetNullableString(reader, "AdminRemark"),
            UploadedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal("UploadedAt"))).ToUniversalTime()
        };
    }

    private static int GetInt(SqliteDataReader reader, string name)
    {
        var index = reader.GetOrdinal(name);
        return reader.IsDBNull(index) ? 0 : Convert.ToInt32(reader.GetValue(index));
    }

    private static DateTime? GetDate(SqliteDataReader reader, string name)
    {
        var index = reader.GetOrdinal(name);
        if (reader.IsDBNull(index)) return null;
        return DateTime.TryParse(reader.GetString(index), out var dt) ? dt : null;
    }

    private static int? GetNullableInt(SqliteDataReader reader, string name)
    {
        var index = reader.GetOrdinal(name);
        return reader.IsDBNull(index) ? null : reader.GetInt32(index);
    }

    private static string? GetNullableString(SqliteDataReader reader, string name)
    {
        var index = reader.GetOrdinal(name);
        return reader.IsDBNull(index) ? null : reader.GetString(index);
    }

    private static decimal GetDecimal(SqliteDataReader reader, string name)
    {
        var index = reader.GetOrdinal(name);
        return reader.IsDBNull(index) ? 0m : Convert.ToDecimal(reader.GetValue(index));
    }

    private static bool GetBool(SqliteDataReader reader, string name)
    {
        var index = reader.GetOrdinal(name);
        if (reader.IsDBNull(index)) return false;
        return Convert.ToInt32(reader.GetValue(index)) == 1;
    }

    // --- HOLIDAYS METHODS ---
    public List<Holiday> GetHolidays()
    {
        var list = new List<Holiday>();
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM Holidays ORDER BY HolidayDate ASC;";
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Holiday
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Title = reader.GetString(reader.GetOrdinal("Title")),
                HolidayDate = reader.GetString(reader.GetOrdinal("HolidayDate")),
                DayOfWeek = GetNullableString(reader, "DayOfWeek") ?? "",
                Type = reader.GetString(reader.GetOrdinal("Type")),
                Description = GetNullableString(reader, "Description") ?? "",
                IsOptional = GetBool(reader, "IsOptional"),
                CreatedAt = reader.GetString(reader.GetOrdinal("CreatedAt"))
            });
        }
        return list;
    }

    public void AddHoliday(Holiday item)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = @"
INSERT INTO Holidays (Title, HolidayDate, DayOfWeek, Type, Description, IsOptional, CreatedAt)
VALUES (@Title, @HolidayDate, @DayOfWeek, @Type, @Description, @IsOptional, @CreatedAt);";
        command.Parameters.AddWithValue("@Title", item.Title);
        command.Parameters.AddWithValue("@HolidayDate", item.HolidayDate);
        command.Parameters.AddWithValue("@DayOfWeek", item.DayOfWeek ?? "");
        command.Parameters.AddWithValue("@Type", string.IsNullOrWhiteSpace(item.Type) ? "Public" : item.Type);
        command.Parameters.AddWithValue("@Description", item.Description ?? "");
        command.Parameters.AddWithValue("@IsOptional", item.IsOptional ? 1 : 0);
        command.Parameters.AddWithValue("@CreatedAt", DateTime.UtcNow.ToString("o"));
        command.ExecuteNonQuery();
    }

    public void DeleteHoliday(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Holidays WHERE Id = @Id;";
        command.Parameters.AddWithValue("@Id", id);
        command.ExecuteNonQuery();
    }

    public void ClearHolidays()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Holidays;";
        command.ExecuteNonQuery();
    }

    // --- EMPLOYEE ACTIVITIES METHODS ---
    public List<EmployeeActivity> GetEmployeeActivities(string? employeeId = null)
    {
        var list = new List<EmployeeActivity>();
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        if (string.IsNullOrWhiteSpace(employeeId))
        {
            command.CommandText = "SELECT * FROM EmployeeActivities ORDER BY ActivityDate DESC, Id DESC;";
        }
        else
        {
            command.CommandText = "SELECT * FROM EmployeeActivities WHERE LOWER(EmployeeId) = LOWER(@EmployeeId) ORDER BY ActivityDate DESC, Id DESC;";
            command.Parameters.AddWithValue("@EmployeeId", employeeId.Trim());
        }
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new EmployeeActivity
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                EmployeeId = reader.GetString(reader.GetOrdinal("EmployeeId")),
                EmployeeName = reader.GetString(reader.GetOrdinal("EmployeeName")),
                ActivityDate = reader.GetString(reader.GetOrdinal("ActivityDate")),
                Category = reader.GetString(reader.GetOrdinal("Category")),
                Description = reader.GetString(reader.GetOrdinal("Description")),
                HoursSpent = Convert.ToDouble(reader.GetValue(reader.GetOrdinal("HoursSpent"))),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                CreatedAt = reader.GetString(reader.GetOrdinal("CreatedAt"))
            });
        }
        return list;
    }

    public void AddEmployeeActivity(EmployeeActivity item)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = @"
INSERT INTO EmployeeActivities (EmployeeId, EmployeeName, ActivityDate, Category, Description, HoursSpent, Status, CreatedAt)
VALUES (@EmployeeId, @EmployeeName, @ActivityDate, @Category, @Description, @HoursSpent, @Status, @CreatedAt);";
        command.Parameters.AddWithValue("@EmployeeId", item.EmployeeId);
        command.Parameters.AddWithValue("@EmployeeName", item.EmployeeName);
        command.Parameters.AddWithValue("@ActivityDate", item.ActivityDate);
        command.Parameters.AddWithValue("@Category", string.IsNullOrWhiteSpace(item.Category) ? "General Work" : item.Category);
        command.Parameters.AddWithValue("@Description", item.Description ?? "");
        command.Parameters.AddWithValue("@HoursSpent", item.HoursSpent <= 0 ? 8.0 : item.HoursSpent);
        command.Parameters.AddWithValue("@Status", string.IsNullOrWhiteSpace(item.Status) ? "Completed" : item.Status);
        command.Parameters.AddWithValue("@CreatedAt", DateTime.UtcNow.ToString("o"));
        command.ExecuteNonQuery();
    }

    public void DeleteEmployeeActivity(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM EmployeeActivities WHERE Id = @Id;";
        command.Parameters.AddWithValue("@Id", id);
        command.ExecuteNonQuery();
    }

    public void ClearEmployeeActivities()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM EmployeeActivities;";
        command.ExecuteNonQuery();
    }
}
