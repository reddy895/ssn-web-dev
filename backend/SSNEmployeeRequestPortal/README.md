# SSN Employee Request Portal

ASP.NET Core Razor Pages C# application for SSN Infotech Solutions employee self-service, attendance, salary structure, and payroll.

## Main Features

- Leave Apply
- OT Apply
- Lunch / Dinner Apply
- Salary Slip Apply
- Employee Request Status Check
- Employee Salary Slip PDF Download
- Generated salary slip view/print from payroll
- Admin Login
- Admin Dashboard with summary counts
- Admin Approve / Reject / Pending update
- Admin salary slip PDF upload/delete
- Employee Master with salary structure
- Karnataka Professional Tax calculation in payroll
- PF and ESI kept disabled by default as requested
- Configurable Karnataka minimum wage check field per employee
- Team Office/eTimeOffice attendance CSV import
- Manual attendance entry
- Attendance-linked payroll generation
- Payroll CSV export
- SQLite database
- Responsive UI design

## Open in Visual Studio

1. Extract the ZIP file.
2. Open `SSNEmployeeRequestPortal.sln` in Visual Studio 2022.
3. Run the project.
4. Local URL example: `https://localhost:7222`

## Pages

### Employee Pages

- `/` - Home
- `/Apply?type=Leave` - Leave Apply
- `/Apply?type=OT` - OT Apply
- `/Apply?type=Meal` - Lunch / Dinner Apply
- `/Apply?type=SalarySlip` - Salary Slip Apply
- `/Status` - Employee request status check
- `/SalarySlip` - Uploaded salary slip PDF download
- `/PayrollSlip` - Generated salary slip view and print/save as PDF

### Admin Pages

- `/Admin` or `/Admin/Index` - Admin Dashboard
- `/Admin/Employees` - Employee master and salary structure
- `/Admin/Attendance` - Team Office/eTimeOffice CSV attendance import and manual entry
- `/Admin/Payroll` - Generate payroll and export payroll CSV
- `/Admin/SalarySlips` - Upload/Delete Salary Slip PDFs
- `/Admin/Export` - Export all employee requests to CSV

Default admin password is in `appsettings.json`:

```json
"Admin": {
  "Password": "admin123"
}
```

Change this password before real company usage.

## Payroll Rules Implemented

- Monthly gross salary is stored in Employee Master.
- If Basic/HRA/Special components are blank, the system auto-creates a simple Indian salary structure:
  - Basic = 40% of monthly gross
  - HRA = 40% of Basic
  - Conveyance = up to ₹1,600 when possible
  - Medical = up to ₹1,250 when possible
  - Special Allowance = balance amount
- Payroll uses attendance records for the selected month.
- Payable days = Present + Paid Leave + Week Off + Holiday + 0.5 × Half Day.
- Missing days are treated as absent. There is an option to auto-pay Sundays as weekly off.
- OT = monthly gross / calendar days / standard daily hours × OT hours × OT multiplier.
- Standard daily hours and OT multiplier are configurable in `appsettings.json`.
- Karnataka Professional Tax is calculated when enabled in Employee Master:
  - Gross pay ₹25,000 and above: ₹200 per month
  - February: ₹300
- PF and ESI are zero by default as requested.
- If you enter a value in `MinimumWageMonthly`, payroll flags employees below that configured value.

## Team Office / eTimeOffice Attendance

The project does not store your Team Office password in source code.

Recommended workflow:

1. Log in to Team Office/eTimeOffice.
2. Export attendance as CSV for the salary month.
3. Go to `/Admin/Attendance`.
4. Download the CSV template if needed.
5. Upload the Team Office CSV.
6. Check imported rows.
7. Go to `/Admin/Payroll` and generate payroll.

Supported CSV column names include common variations:

- Employee ID: `EmployeeId`, `EmpId`, `EmpCode`, `EmployeeCode`, `UserId`
- Name: `EmployeeName`, `Name`, `UserName`
- Date: `Date`, `AttendanceDate`, `PunchDate`, `LogDate`
- In/Out: `InTime`, `OutTime`, `CheckIn`, `CheckOut`, `PunchIn`, `PunchOut`
- Hours: `WorkHours`, `WorkingHours`, `Duration`, `TotalHours`, `OTHours`, `Overtime`, `OT`
- Status: `Present`, `Absent`, `HalfDay`, `PaidLeave`, `WeekOff`, `Holiday`

If Team Office provides an official API endpoint and token, place them under `TeamOffice` in `appsettings.json` or environment variables. Do not hard-code passwords in the project.

## Where data is stored

When running from Visual Studio or Cloudflare quick tunnel, data is stored on the same PC where the app is running.

### Request, employee, attendance, and payroll data

All records are stored in:

```text
Data/employee_requests.db
```

This is a SQLite database file.

### Salary slip PDF files

Uploaded salary slip PDFs are stored in:

```text
Data/SalarySlips/
```

### Important backup instruction

Backup this full folder regularly:

```text
Data/
```

It contains the database and salary slip PDF files.

## Google Sites / Cloudflare Quick Tunnel

For free testing:

1. Run the app in Visual Studio.
2. Run cloudflared command:

```bat
cloudflared tunnel --protocol http2 --url https://localhost:7222 --no-tls-verify
```

3. Copy the `https://xxxx.trycloudflare.com` URL.
4. Add that link to your Google Site button/menu.

For production usage, use a proper domain/subdomain, HTTPS, strong admin password, regular database backup, and server hosting that stays on 24/7.

## v9 HR / Attendance / Payroll update

Admin login default password: `admin123` (change in `appsettings.json` before public hosting).

### New direct pages
- `/Admin/Employees` - employee master and salary structure.
- `/Admin/Attendance` - Team Office / eTimeOffice CSV attendance import and manual attendance.
- `/Admin/Payroll` - attendance-linked monthly payroll generation and CSV export.
- `/PayrollSlip` - employee generated salary slip search and print/save PDF.

### Payroll logic
- PF and ESI are forced to zero by default as requested.
- Karnataka Professional Tax is calculated as ₹0 under ₹25,000 monthly gross; ₹200 for eligible months; ₹300 in February.
- Salary structure auto-splits Monthly Gross into Basic 40%, HRA 40% of Basic, Conveyance up to ₹1,600, Medical up to ₹1,250, and balance as Special Allowance.
- Attendance statuses supported: Present, Absent, HalfDay, PaidLeave, WeekOff, Holiday.
- Payroll can auto-pay Sundays as WeekOff.

### Team Office / eTimeOffice
Use Team Office/eTimeOffice export CSV and upload it in `/Admin/Attendance`. Direct API sync requires an official API endpoint/token from Team Office, so credentials are not stored in code.


## v10 Latest Employee Salary Data

The Employee Master is preloaded with the latest salary list from the supplied screenshot. EmployeeId now uses the Team Office / biometric **CODE** values so attendance import and payroll match correctly. PF and ESI remain disabled by default.

Use Admin -> Employee Master -> **Load / Update Latest Employees** to refresh an existing database. This also makes old SSN001-style sample employees inactive.

Included CSV files:

- `SampleFiles/ssn_employee_salary_master_sample.csv`
- `SampleFiles/ssn_employee_salary_master_with_components.csv`
- `SampleFiles/teamoffice_attendance_import_template.csv`
