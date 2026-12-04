# EduSphere UI upgrade
This archive uses the updated nested SchoolApp from your upload. Backend source and database schema are unchanged. Existing accounts and courses remain in SchoolDb. Do not rerun schema.sql on your existing database.

## Run
1. Extract into a new folder. Open Backend/SchoolApi/SchoolApi.csproj in Visual Studio or run the following from Backend/SchoolApi in PowerShell:
   $env:ASPNETCORE_ENVIRONMENT = "Development"
   dotnet run --no-launch-profile --urls "https://localhost:56822"
2. In a second terminal, enter Frontend, run npm.cmd ci then npm.cmd start. Open http://localhost:8080 and use Ctrl+F5.
3. Run npm.cmd test in Frontend and dotnet test in Backend/SchoolApi.Tests. Existing tests are retained; rerun them after this upgrade.

## Changes
Responsive login/register, sidebar, dashboard metrics from actual courses, search, credits filter, sorting, six-item pagination, CSV export, delete confirmation, read-only session profile, persistent dark mode. Teacher CRUD and Student read-only permissions remain as before.

Enrollment, announcements, progress tracking, password changes and server-side profile editing are not implemented in this release; these need new API/database work. The existing assignment permits self-selected Teacher roles; not suitable for production. AngularJS is end-of-life. Review npm audit findings before deployment.

The JWT key in this copy is a development placeholder; set a private random key before real use. Changing it invalidates existing JWTs, not database accounts.
