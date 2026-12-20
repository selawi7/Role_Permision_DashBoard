# Role and permission dashboard

An ASP.NET Core MVC dashboard with role-based access, Entity Framework Core and SQL Server.

## Run locally

Install the .NET 8 SDK, Git and SQL Server. This PowerShell example uses SQL Server Express LocalDB on Windows. Start with a separate development database because the application seeds data on startup.

### 1. Restore the project

```powershell
git clone https://github.com/selawi7/Role_Permision_DashBoard.git
cd Role_Permision_DashBoard
cd Motel_DashBoard
dotnet restore
```

Install the EF Core CLI once if you do not already have version 8.

```powershell
dotnet tool install --global dotnet-ef --version 8.0.11
```

### 2. Create the database and start the site

Keep the same PowerShell window open so the connection override applies to both commands. For another SQL Server instance, substitute your own development connection string.

```powershell
$env:ConnectionStrings__DefaultConnection = 'Server=(localdb)\MSSQLLocalDB;Database=MotelDashboardDev;Trusted_Connection=True;TrustServerCertificate=True'
dotnet ef database update
dotnet run --launch-profile http
```

Open [localhost:5080](http://localhost:5080). If startup fails during seeding, confirm the migrations ran against the same database. Keep database passwords out of source control.
