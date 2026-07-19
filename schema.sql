-- Create HostelDb database if it does not exist
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'HostelDb')
BEGIN
    CREATE DATABASE HostelDb;
END
GO

USE HostelDb;
GO

-- Drop tables if they exist to allow clean recreation
IF OBJECT_ID('dbo.CheckIns', 'U') IS NOT NULL DROP TABLE dbo.CheckIns;
IF OBJECT_ID('dbo.Students', 'U') IS NOT NULL DROP TABLE dbo.Students;
IF OBJECT_ID('dbo.Admins', 'U') IS NOT NULL DROP TABLE dbo.Admins;
IF OBJECT_ID('dbo.SystemSettings', 'U') IS NOT NULL DROP TABLE dbo.SystemSettings;
GO

-- Create SystemSettings table
CREATE TABLE SystemSettings (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TargetLatitude FLOAT NOT NULL,
    TargetLongitude FLOAT NOT NULL,
    RadiusMeters FLOAT NOT NULL DEFAULT 300.0
);

-- Create Admins table
CREATE TABLE Admins (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    FatherName NVARCHAR(100),
    Address NVARCHAR(255),
    PhoneNo NVARCHAR(20)
);

-- Create Students table
CREATE TABLE Students (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    FatherName NVARCHAR(100),
    Address NVARCHAR(255),
    PhoneNo NVARCHAR(20),
    RollNo NVARCHAR(50),
    Year NVARCHAR(50),
    RegistrationDate DATE NOT NULL DEFAULT GETDATE()
);

-- Create CheckIns table
CREATE TABLE CheckIns (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    StudentId INT NOT NULL FOREIGN KEY REFERENCES Students(Id) ON DELETE CASCADE,
    CheckInTime TIME NOT NULL,
    Date DATE NOT NULL,
    Latitude FLOAT NOT NULL,
    Longitude FLOAT NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Pending', -- 'Pending', 'Accepted', 'Rejected'
    AdminNote NVARCHAR(255) NULL
);

-- Seed SystemSettings table with default values (e.g. downtown area of a city)
INSERT INTO SystemSettings (TargetLatitude, TargetLongitude, RadiusMeters)
VALUES (16.8661, 96.1951, 300.0);
GO
