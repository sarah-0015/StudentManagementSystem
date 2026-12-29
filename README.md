# Student Management System

A simple ASP.NET Core MVC application to manage student records.

## Technologies

- ASP.NET Core MVC
- C#
- Razor Views
- Microsoft SQL Server
- ADO.NET
- Microsoft.Data.SqlClient
- Bootstrap

## Features

- Add Student
- View All Students
- Edit Student
- Delete Student
- Ascending Order by ID

## Database

Database: StudentDB

Table: Students

Columns:
- ID
- Name
- Email
- Course
- Age

## Setup

1. Install the .NET SDK.
2. Install SQL Server and SSMS.
3. Clone this repository.
4. Open the project in VS Code.
5. Create StudentDB and the Students table.
6. Configure the connection string in appsettings.json.
7. Run `dotnet restore`.
8. Run `dotnet build`.
9. Run `dotnet run`.
10. Open the localhost URL shown in the terminal.

## Database Connectivity

Uses Microsoft.Data.SqlClient (ADO.NET).
