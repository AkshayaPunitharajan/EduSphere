USE SchoolDb;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF OBJECT_ID('dbo.Enrollments','U') IS NULL
 CREATE TABLE dbo.Enrollments(Id int IDENTITY PRIMARY KEY, StudentId int NOT NULL REFERENCES dbo.Users(Id), CourseId int NOT NULL REFERENCES dbo.Courses(Id), EnrolledAt datetime2 NOT NULL DEFAULT SYSUTCDATETIME(), Progress int NOT NULL DEFAULT 0 CHECK(Progress BETWEEN 0 AND 100), UNIQUE(StudentId,CourseId));
IF OBJECT_ID('dbo.Categories','U') IS NULL
 CREATE TABLE dbo.Categories(Id int IDENTITY PRIMARY KEY, Name nvarchar(100) NOT NULL UNIQUE);
IF COL_LENGTH('dbo.Courses','CategoryId') IS NULL
 ALTER TABLE dbo.Courses ADD CategoryId int NULL REFERENCES dbo.Categories(Id);
COMMIT;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF OBJECT_ID('dbo.Announcements','U') IS NULL
 CREATE TABLE dbo.Announcements(Id int IDENTITY PRIMARY KEY, Title nvarchar(150) NOT NULL, Body nvarchar(2000) NOT NULL, AuthorId int NOT NULL REFERENCES dbo.Users(Id), CreatedAt datetime2 NOT NULL DEFAULT SYSUTCDATETIME());
COMMIT;
GO
