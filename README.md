# Creative Media Production & Equipment Hub

A Windows Forms desktop application for managing a media production environment.  
The system is designed to handle projects, studios, professionals, equipment, sessions, assignments, and database inquiries from one control panel.

## Features

- **Project Management**
  - Insert new projects
  - Update project budget
  - Delete projects

- **Professional Management**
  - Insert professionals
  - Update professional data
  - Delete professionals

- **Equipment Management**
  - Insert equipment
  - Update equipment type
  - Delete equipment

- **Database Explorer**
  - View projects
  - View professionals
  - View equipment
  - View studios
  - View sessions
  - View assignments
  - View staffed-by relationships
  - View professional skills

- **Analytics & Inquiries**
  - Most demanded skill
  - Inactive projects
  - Top professional
  - Available studios
  - Equipment usage
  - Professionals workload

## Tech Stack

- **Language:** C#
- **Framework:** .NET 8 Windows Forms
- **Database:** SQL Server
- **Data Access:** `Microsoft.Data.SqlClient`

## Database Schema

The included `DDL.sql` script creates the `MediaProduction` database and the following tables:

- `PROJECT`
- `STUDIO`
- `SESSION`
- `PROFESSIONAL`
- `EQUIPMENT`
- `STAFFED_BY`
- `PROFESSIONAL_SKILLS`
- `ASSIGNMENT`

## Project Structure

```text
MediaProduction/
├── Forms/
│   ├── MainDashboard.cs
│   ├── ManageDataForm.cs
│   ├── ViewTablesForm.cs
│   └── InquiriesForm.cs
├── Models/
│   ├── Project.cs
│   ├── Studio.cs
│   ├── Session.cs
│   ├── Professional.cs
│   ├── Equipment.cs
│   ├── StaffedBy.cs
│   ├── ProfessionalSkill.cs
│   ├── Assignment.cs
│   └── DataConnection.cs
├── DDL.sql
└── MediaProduction.sln
```

## Prerequisites

- Visual Studio 2022 or newer
- .NET 8 SDK
- SQL Server / SQL Server Express

## How to Run

1. Open `MediaProduction.sln` in Visual Studio.
2. Run `DDL.sql` on SQL Server to create the database and tables.
3. Check the connection string in `Models/DataConnection.cs`:
   ```csharp
   Server=.\SQLEXPRESS;Database=MediaProduction;Trusted_Connection=True;TrustServerCertificate=True;
   ```
4. Make sure the server name matches your local SQL Server instance if needed.
5. Build and run the project.

## Notes

- The application starts from `Forms.MainDashboard`.
- The database connection is configured through `DataConnection.cs`.
- The project uses WinForms UI with SQL-backed data management and inquiry screens.

## Team

This project appears to include a team dashboard screen listing the contributors in the application UI.
