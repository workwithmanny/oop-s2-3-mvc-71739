# VGC College Management System

A multi-branch student and course management system built with ASP.NET Core MVC.

## Overview

VGC College Management System is a web application designed for Acme Global College to manage students, courses, faculty, enrolments, attendance, and academic progress tracking across three branches in Ireland.

## Technology Stack

- ASP.NET Core 10.0 MVC
- Entity Framework Core with SQLite
- ASP.NET Core Identity for authentication
- xUnit for unit testing
- Bootstrap 5 for styling

## Prerequisites

- .NET 10.0 SDK
- SQLite (included via NuGet package)

## How to Run the Application

1. Clone the repository
2. Navigate to the project directory
3. Restore dependencies:
   ```bash
   dotnet restore
   ```
4. Build the application:
   ```bash
   dotnet build
   ```
5. Run the application:
   ```bash
   dotnet run
   ```
6. Open your browser and navigate to `https://localhost:5001` or `http://localhost:5000`

The database will be automatically created and seeded with sample data on first run.

## How to Run Tests

1. Navigate to the test project directory
2. Run tests:
   ```bash
   dotnet test
   ```

Or from the solution root:
```bash
dotnet test --configuration Release
```

## Seeded Demo Accounts

The application is pre-seeded with the following accounts for testing:

### Administrator
- **Email:** admin@vgc.ie
- **Password:** admin123
- **Access:** Full access to all features including managing branches, courses, students, faculty, enrolments, assignments, and exams.

### Faculty Members
- **Email:** faculty1@vgc.ie
- **Password:** faculty123
- **Access:** Can view assigned courses, manage gradebook, view student details for their courses.

- **Email:** faculty2@vgc.ie
- **Password:** faculty123
- **Access:** Same as faculty1.

### Students
- **Email:** student1@vgc.ie
- **Password:** student123
- **Access:** Can view own profile, enrolments, attendance, and grades (exam results only if released).

- **Email:** student2@vgc.ie
- **Password:** student123
- **Access:** Same as student1.

- **Email:** student3@vgc.ie
- **Password:** student123
- **Access:** Same as student1.

## Features

### Administrator Features
- Manage branches (create, edit, delete)
- Manage courses (create, edit, delete, assign faculty)
- Manage students (create, edit, delete)
- Manage faculty (create, edit, delete)
- Manage enrolments
- Manage assignments and assignment results
- Manage exams and exam results
- Toggle exam result release status

### Faculty Features
- View assigned courses
- View students enrolled in their courses
- Access student contact details for tutored students
- Enter and manage assignment grades (gradebook)
- Enter exam grades

### Student Features
- View and edit own profile
- View course enrolments
- View attendance records
- View assignment results
- View exam results (only if released by admin)

## Design Decisions and Assumptions

1. **Database:** SQLite was chosen for simplicity and portability. The database file (`app.db`) is created automatically.

2. **Authentication:** ASP.NET Core Identity is used with simplified password requirements (no special characters required) to make testing easier.

3. **Role-Based Access Control (RBAC):** 
   - Authorization is enforced at the controller level using `[Authorize(Roles = "...")]` attributes
   - Faculty members can only see students enrolled in courses they are assigned to
   - Students can only see their own data

4. **Exam Results Visibility:** A boolean flag `ResultsReleased` on the Exam model controls whether students can view their exam results. This is enforced server-side.

5. **Attendance Tracking:** Simplified weekly session attendance is tracked per enrolment.

6. **Gradebook:** Faculty can enter scores for assignments. Scores are validated to be within the range of 0 to MaxScore.

## Project Structure

```
/
├── .github/
│   └── workflows/
│       └── ci.yml                 # GitHub Actions CI workflow
├── oop-s2-3-mvc-71739/           # Main MVC application
│   ├── Controllers/              # MVC Controllers
│   ├── Data/                     # DbContext and seed data
│   ├── Models/                   # Entity models
│   ├── Views/                    # Razor views
│   └── wwwroot/                  # Static files
├── oop-s2-3-mvc-71739.Tests/    # xUnit test project
└── README.md
```

## CI/CD

The project includes a GitHub Actions workflow (`.github/workflows/ci.yml`) that:
1. Checks out the code
2. Sets up .NET 10.0
3. Restores NuGet packages
4. Builds in Release configuration
5. Runs tests

## License

This project is for educational purposes.
