-- Employee Management System - SQL Server schema
-- (Equivalent to what the EF Core migration generates; can be run manually in SSMS / Azure Data Studio.)

IF DB_ID('EmployeeDb') IS NULL CREATE DATABASE EmployeeDb;
GO
USE EmployeeDb;
GO

CREATE TABLE Departments (
    Id      INT IDENTITY(1,1) PRIMARY KEY,
    Name    NVARCHAR(100) NOT NULL,
    CONSTRAINT UQ_Departments_Name UNIQUE (Name)
);

CREATE TABLE Employees (
    Id            INT IDENTITY(1,1) PRIMARY KEY,
    FirstName     NVARCHAR(50)   NOT NULL,
    LastName      NVARCHAR(50)   NOT NULL,
    Email         NVARCHAR(100)  NOT NULL,
    Phone         NVARCHAR(20)   NULL,
    Position      NVARCHAR(100)  NOT NULL,
    Salary        DECIMAL(18,2)  NOT NULL CONSTRAINT CK_Employees_Salary CHECK (Salary >= 0),
    HireDate      DATE           NOT NULL,
    IsActive      BIT            NOT NULL CONSTRAINT DF_Employees_IsActive DEFAULT 1,
    DepartmentId  INT            NOT NULL,
    CreatedAt     DATETIME2      NOT NULL CONSTRAINT DF_Employees_CreatedAt DEFAULT SYSUTCDATETIME(),
    UpdatedAt     DATETIME2      NULL,
    CONSTRAINT UQ_Employees_Email UNIQUE (Email),
    CONSTRAINT FK_Employees_Departments FOREIGN KEY (DepartmentId) REFERENCES Departments(Id)
);

CREATE INDEX IX_Employees_DepartmentId ON Employees(DepartmentId);
GO

SET IDENTITY_INSERT Departments ON;
INSERT INTO Departments (Id, Name) VALUES
 (1,'Claims'),(2,'Underwriting'),(3,'Sales'),(4,'Customer Service'),(5,'Technology'),(6,'Finance');
SET IDENTITY_INSERT Departments OFF;

-- Sample data
INSERT INTO Employees (FirstName, LastName, Email, Phone, Position, Salary, HireDate, DepartmentId) VALUES
 ('Aisyah','Rahman','aisyah.rahman@example.com','+60123456789','Claims Executive',4800,'2023-03-01',1),
 ('Jason','Lim','jason.lim@example.com','+60129876543','Underwriter',6200,'2022-07-15',2),
 ('Priya','Nair','priya.nair@example.com','+60172223344','Sales Manager',8500,'2021-01-10',3);
GO
