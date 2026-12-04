# School App – ADO.NET Full-Stack (ASP.NET Core Web API + AngularJS)

```
Database/schema.sql            SSMS script: Users + Courses tables
Backend/SchoolApi              Web API (ADO.NET DAL, JWT, role-based auth)
Backend/SchoolApi.Tests        xUnit + Moq (25+ tests)
Frontend                       AngularJS app + Jasmine/Karma tests
```

## 1. Database (SSMS)
Open `Database/schema.sql` in SQL Server Management Studio and run it. Adjust the connection string in `Backend/SchoolApi/appsettings.json`.

## 2. Backend
```
cd Backend
dotnet new sln -n SchoolApp
dotnet sln add SchoolApi/SchoolApi.csproj SchoolApi.Tests/SchoolApi.Tests.csproj
dotnet test                         # backend unit tests
dotnet run --project SchoolApi      # or press F5 in Visual Studio (IIS Express profile)
```
Change `Jwt:Key` before using it for anything real (store it in user-secrets / environment variable).
Update `API_URL` in `Frontend/app/core.js` to the port your API prints.

## 3. Frontend
```
cd Frontend
npm install
npm test        # Jasmine + Karma (ChromeHeadless)
npm start       # serves on http://localhost:8080 (allowed by the API's CORS policy)
```

## 4. Local IIS Express deployment
1. Visual Studio → open the solution → choose the **IIS Express** launch profile → F5.
2. Or publish: right-click `SchoolApi` → Publish → Folder; point an IIS site at the folder (Hosting Bundle required).
3. Serve `Frontend` as a static site (`npm start`, or a second IIS site) and update CORS origin + `API_URL` if ports differ.

## 5. Git / GitHub
```
git init && git add . && git commit -m "Initial commit"
git remote add origin <repo-url> && git push -u origin main
git pull          # get teammates' changes
```
Add a `.gitignore` for `bin/ obj/ node_modules/ .vs/`.
