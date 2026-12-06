# HR Management System - Backend

## Project Overview

A Human Resources Management System REST API developed using ASP.NET Core and SQL Server. The project is designed to manage employees, departments, leave requests, and attendance records with JWT authentication and role-based authorization.

## Technologies Used

- C#
- ASP.NET Core Web API (.NET 8)
- Entity Framework Core
- SQL Server
- LINQ
- JWT Authentication
- Swagger / OpenAPI
- Postman
- Git & GitHub

## Core Features

- Employee management
- Department management
- Leave request management
- Attendance management
- User authentication
- Role-based authorization
- Data validation using DTOs
- Password hashing
- Database First approach
- Dependency Injection
- Asynchronous database operations

## Authentication & Authorization

The system uses JWT-based authentication and role-based access control.

Supported roles:

- Admin
- HR
- Employee

Sensitive configuration values are managed using .NET User Secrets during development.

## API Modules

| Module | Description |
| --- | --- |
| Authentication | User login and JWT generation |
| Employees | Employee management |
| Departments | Department management |
| Leaves | Leave requests and status management |
| Attendance | Attendance records |

## Project Structure

```text
HR-System/
├── Controllers/
├── DTOs/
├── Data/
├── Models/
├── Services/
├── Program.cs
└── appsettings.json
```

## Getting Started

### Prerequisites

- .NET 8 SDK
- SQL Server
- Visual Studio or VS Code

### Configuration

1. Clone the repository.
2. Restore NuGet packages.
3. Configure the SQL Server database.
4. Configure `ConnectionStrings:HRDatabase` and `Jwt:Key` using .NET User Secrets.
5. Run the application.
6. Open Swagger to explore and test the API.

Database setup documentation is currently in progress.

## Frontend

The Angular frontend is available in a separate repository:

[HR Management System - Angular](https://github.com/fatmakhaled21/HR-Management-System)

## Project Status

In Development

Current development focuses on frontend integration, employee-specific access, validation, and API improvements.

## Author

**Fatma Khaled**

Frontend Developer | Aspiring Full Stack Developer

[GitHub Profile](https://github.com/fatmakhaled21)
