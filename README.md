# .NET 10 Blazor Web App

## About This Project

This project is a .NET 10 Blazor web application created for my CNM .NET II/C# class.

The purpose of this assignment was to learn how to create a Blazor application using the .NET CLI and work with the basic project structure.

## Features

This project includes:

- .NET 10 Blazor
- Interactive Auto render mode
- Individual User Accounts
- ASP.NET Core Identity
- SQLite database
- User registration and login
- Authentication and authorization
- Server and client Blazor projects
- Entity Framework Core migrations

## What I Worked On

For this assignment, I created the Blazor application using the .NET CLI and tested that the project builds and runs correctly.

I also explored the SQLite database used for user authentication and looked at the tables created by ASP.NET Core Identity.

The project includes both:

- `BlazorWebApp`
- `BlazorWebApp.Client`

The solution file is:

`BlazorWebApp.sln`

## What I Learned

This assignment helped me understand how a Blazor project is organized and how the server and client portions work together.

I also learned more about how ASP.NET Core Identity uses a SQLite database for user accounts and how migrations are used to create the database structure.

I was also able to practice using the .NET CLI, VS Code, Git, and GitHub as part of the development workflow.

## Testing

I verified that:

- The project builds successfully
- The Blazor application runs
- The database is created
- User authentication components are included
- The SQLite database can be viewed
- The server and client projects are part of the solution

## AI Usage Disclosure

I used AI tools as a learning and troubleshooting resource while completing this assignment.

AI was used to help explain some steps, troubleshoot errors, review project structure, and assist with Git/GitHub workflow.

I reviewed and tested the project myself to make sure the application builds and works correctly.

## Author

Randall Rojas  
CNM  
.NET II / C#

## Competency 6 — Roles and default admin

Startup creates the `Admin`, `Editors`, and `Evaluators` roles after applying
database migrations. To create a local test admin, set both values through user
secrets and start the app in Development from the solution folder:

```powershell
dotnet user-secrets set "SeedAdmin:Email" "admin@example.test" --project .\HackerSpaceRR
dotnet user-secrets set "SeedAdmin:Password" "<choose a strong local password>" --project .\HackerSpaceRR
dotnet run --project .\HackerSpaceRR
```

Sign in with those values. After the first successful launch, the user and role
assignment are saved in SQLite. You can remove both bootstrap secrets. Without
them, startup still creates the roles.
