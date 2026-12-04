# EduSphere Final
Use this as a replacement project folder, not a replacement database. Back up SchoolDb and keep the working Categories project. Stop the old backend and frontend (Ctrl+C).

1. In SSMS open Database/upgrade.sql and execute the entire script against your existing SQL Server instance. Do not rerun schema.sql on the existing database. The upgrade adds missing tables/columns without deleting data.
2. From the extracted ZIP root: `cd enhanced\Backend\SchoolApi`, then `dotnet run`. Requires .NET 8 SDK or compatible SDK with .NET 8 runtime. Preserve your working appsettings.json if connection settings differ. API: https://localhost:56822/swagger/index.html.
3. In a separate terminal from the extracted ZIP root: `cd enhanced\Frontend`, `npm.cmd ci`, `npm.cmd start`. Open http://localhost:8080 and hard refresh.
4. Use existing accounts. Teacher: teacher@school.com; student: student@school.com. Existing passwords remain unchanged.

## Verify
- Teacher publishes announcement; student sees it; teacher can delete own announcement.
- Teacher selects a course in Student Management, enters 50 and saves; student sees 50% in My Courses. Verify 100% counts as completed and out-of-range values are rejected.
- Analytics: teacher sees global enrollment counts; student sees only own enrollment counts and progress. Refresh after updates.
- My profile: edit name/date of birth; email and role are read-only. Change password with current password and confirmation; sign in with new password. Old JWTs remain valid until expiry (existing stateless JWT architecture).
- Verify existing categories, course CRUD, enrollment, search, pagination and CSV export.

Announcements are workspace-wide. Existing teacher role can manage all course progress; there is no course ownership model. This is a local educational demo; existing public teacher registration and development JWT settings are not production security controls.
JavaScript syntax and ZIP integrity checked; .NET compilation, SQL Server and browser integration tests not run in build environment.
