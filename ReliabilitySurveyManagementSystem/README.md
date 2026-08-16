# Reliability Survey Management System

Capstone ASP.NET Core MVC application for recording customers, facilities, assets, reliability surveys, findings, and recommendations. It follows the Milestone 2 requirements and Milestone 3 architecture while intentionally avoiding production-level complexity.

## Technology

- ASP.NET Core MVC / C# (.NET 9)
- Entity Framework Core with Pomelo MySQL provider
- MySQL 8+
- Bootstrap 5
- macOS development environment (Visual Studio Code or JetBrains Rider)

## Setup on macOS

1. Install .NET 9 SDK and MySQL 8 or later.
2. Confirm that the MAMP MySQL server is running on port 8889.
3. Set the connection string locally without committing the password:

   ```bash
   export ConnectionStrings__DefaultConnection='Server=127.0.0.1;Port=8889;Database=ReliabilitySurveyDb;User=YOUR_USER;Password=YOUR_PASSWORD;'
   ```

4. In this project folder, run `dotnet restore`, then `dotnet run`.
5. Open the HTTP address shown in the terminal.

No manual SQL setup is required. On the first run, the application creates the
`ReliabilitySurveyDb` database, its tables, and the demonstration accounts. On
later runs, it detects the existing database and users and bypasses that setup.

The application creates its tables and two demonstration users during its first run:

- Administrator: `admin` / `Admin123!`
- Specialist: `specialist` / `Survey123!`

These credentials are only for classroom demonstration. Change them before sharing the application.

## Main functions

- Login and role-based navigation
- Customer, facility, and asset maintenance
- Survey, finding, and recommendation workflow
- User maintenance for administrators
- Dashboard and summary reports
- Model validation, anti-forgery validation, password hashing, and parameterized EF Core queries

## Project organization

- `Models`: database entities and validation rules
- `Data`: EF Core context and first-run seed data
- `Controllers`: request handling for each planned screen
- `Views`: Bootstrap Razor user interface
- `database`: MySQL setup script
- `docs`: code overview and test documents

