# project_c - Simple ASP.NET Core MVC Auth (No DB)

This sample implements register/login/profile pages without a database. Users are stored in an in-memory store and authenticated via a session cookie. Profile images are saved to `wwwroot/uploads`.

Requirements:
- .NET 7 SDK (or change `TargetFramework` in `project_c.csproj` to `net6.0` if you prefer .NET 6)

Quick run (from repository root `d:\miniProject\project_c`):

```bash
dotnet build
dotnet run --project project_c.csproj













- Add edit profile functionality.- Switch to a JSON-backed store for persistence across restarts.- Add client-side validation and nicer styling.Next steps I can do for you:- Passwords are stored hashed using PBKDF2.- This uses an in-memory store; if the app restarts all users are lost. To persist across restarts, implement a simple JSON file store.- After one successful login/register, the app sets an `AuthSession` cookie and will skip the login page until cookie expires or you logout.Notes:Open browser: `http://localhost:5000` (or the URL shown by `dotnet run`).```