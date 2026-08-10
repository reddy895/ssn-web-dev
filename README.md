# SSN Enterprise Website & Employee Portal

This repository contains the complete SSN Enterprise Website and Employee Portal codebase organized into clean, separate **frontend** and **backend** directories.

---

## Directory Structure

```
SSN_Enterprise_Website_v8_Employee_Salary_Master/
├── README.md                              # Main project documentation
├── frontend/                              # Static HTML/CSS/JS Enterprise Website & Portal Demo
│   ├── index.html                         # SSN Enterprise Services Homepage
│   ├── employee-portal.html               # Employee Portal Browser Client & Interactive Demo
│   ├── PUBLISHING_GUIDE.txt               # Hosting & deployment notes
│   ├── GOOGLE_SITES_COPY_PASTE_CONTENT.txt# Reference site content
│   └── assets/                            # Web assets
│       ├── css/                           # Main website and portal stylesheet
│       ├── js/                            # Interactive client logic & employee salary master storage
│       ├── images/                        # High-resolution SVG illustrations and service graphics
│       ├── docs/                          # Salary master CSV sample files
│       └── videos/                        # Service feature demonstration clips
└── backend/                               # ASP.NET Core Server Application & Web APIs
    ├── README.txt                         # Portal server features & default login credentials
    ├── EMPLOYEE_PORTAL_DEPLOYMENT_GUIDE.txt # Backend IIS / Azure / Cloudflare Tunnel deployment guide
    └── SSNEmployeeRequestPortal/          # Visual Studio / .NET 8 Web App Solution
        ├── SSNEmployeeRequestPortal.sln   # Visual Studio Solution File
        ├── SSNEmployeeRequestPortal.csproj# Project Configuration
        ├── Program.cs                     # Application Entry Point
        ├── appsettings.json               # Server Configuration
        ├── Data/                          # SQLite Database & Context (AppDb.cs)
        ├── Models/                        # Entity Models & Data Contracts
        ├── Services/                      # SMS Notifier & Payroll Calculator Services
        ├── Pages/                         # Razor Pages & Admin Portal Logic
        └── wwwroot/                       # Static web root for ASP.NET server
```

---

## Quick Start & Usage

### 1. Frontend (Static Web App & Browser Demo)
- Open `frontend/index.html` directly in any web browser to view the main **SSN Enterprise Website**.
- Open `frontend/employee-portal.html` in a web browser to launch the **Employee Portal Client**.
- **Default Demo Credentials**:
  - **Employee**: ID `13`, Password `1234`
  - **Admin**: ID `admin`, Password `admin123`

### 2. Backend (ASP.NET Core Web App)
- Open `backend/SSNEmployeeRequestPortal/SSNEmployeeRequestPortal.sln` in **Visual Studio 2022** or use **.NET CLI**:
  ```bash
  cd backend/SSNEmployeeRequestPortal
  dotnet run
  ```
- Detailed backend setup, database migration, and Cloudflare tunnel scripts are located in `backend/EMPLOYEE_PORTAL_DEPLOYMENT_GUIDE.txt`.

