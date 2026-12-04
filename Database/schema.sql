-- Run in SSMS
IF DB_ID('SchoolDb') IS NULL CREATE DATABASE SchoolDb;
GO
USE SchoolDb;
GO
CREATE TABLE Users (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    Name         NVARCHAR(100) NOT NULL,
    DateOfBirth  DATE          NOT NULL,
    Designation  NVARCHAR(10)  NOT NULL CHECK (Designation IN ('Teacher','Student')),
    Email        NVARCHAR(200) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(400) NOT NULL
);
CREATE TABLE Courses (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Title       NVARCHAR(150) NOT NULL,
    Description NVARCHAR(500) NULL,
    Credits     INT NOT NULL CHECK (Credits BETWEEN 1 AND 10)
);
GO
INSERT INTO Courses (Title, Description, Credits) VALUES
 ('Data Structures','Arrays, lists, trees, graphs',4),
 ('Database Systems','ER design, normalization, SQL',3);
