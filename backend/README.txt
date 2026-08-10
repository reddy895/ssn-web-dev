SSN ENTERPRISE WEBSITE V7 - SERVICES-FIRST + EMPLOYEE PORTAL BUTTON
===================================================================

This V7 update changes the homepage structure as requested:

1. Front page focuses on SSN services only.
2. Employee Portal is hidden from homepage content and kept only as a top-right navigation button: "Employee Portal".
3. Employee Portal opens separately when user clicks the button.
4. Service order is cleaned and improved:
   01 GIS / QGIS Production
   02 Road Infrastructure Mapping
   03 Mobile Mapping
   04 LiDAR Services
   05 BIM Services
   06 Annotation Services
   07 Face Detection Annotation Tagging
   08 Software Development
   09 AutoCAD / MicroStation Tools
   10 Excel / XML / Data Automation
   11 FTP / S3 / QGIS Utilities
5. Employee portal browser demo updated:
   - Employee login works.
   - Admin login works.
   - Employee request buttons work.
   - Admin approval buttons work.
   - Admin can change admin user ID/password.
   - Admin can set employee login passwords in Employee Master.
   - Employee can change own password.
6. ASP.NET Core employee portal source updated:
   - EmployeeProfile includes LoginPassword.
   - Employees table includes LoginPassword column migration.
   - PortalSettings table stores AdminUserId, AdminPassword, EmployeeDefaultPassword.
   - Login uses stored admin and employee passwords.
   - Admin/Settings page added for password changes.
   - Employee Master page has Login Password field.

DEFAULT DEMO LOGIN
------------------
Employee:
ID: 13
Password: 1234

Admin:
ID: admin
Password: admin123

IMPORTANT LIVE DEPLOYMENT NOTE
------------------------------
For production/live hosting, do not keep default passwords. Login as admin, open Password Settings, and update admin credentials. Then update employee passwords from Employee Master.

V8 UPDATE - EMPLOYEE SALARY MASTER
----------------------------------
- Employee portal browser demo is preloaded with the attached employee salary master CSV.
- Total employees loaded: 31.
- Default employee password for all imported employees: 1234.
- Admin can change employee passwords from Employee Master.
- Admin can change admin ID/password from Admin Password Settings.
- Salary components included: Gross, Basic, HRA, Conveyance, Medical, Special, Other, PT/PF/ESI flags.
- Attached CSV files are included in assets/docs and employee portal SampleFiles.
