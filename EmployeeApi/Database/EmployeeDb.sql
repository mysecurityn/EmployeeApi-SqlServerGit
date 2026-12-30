-- Run in SSMS on the intended SQL Server instance.
IF DB_ID(N'EmployeeDb') IS NULL
    EXEC(N'CREATE DATABASE [EmployeeDb]');
GO
USE [EmployeeDb];
GO
IF DB_NAME() <> N'EmployeeDb'
    THROW 50000, 'Select EmployeeDb before running this script.', 1;

SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF OBJECT_ID(N'dbo.Employees', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Employees
    (
        Id       INT IDENTITY(1,1) CONSTRAINT PK_Employees PRIMARY KEY,
        FullName NVARCHAR(100) NOT NULL,
        Mobile   NVARCHAR(16) NOT NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'dbo.Employees')
      AND name = N'IX_Employees_Mobile'
)
    CREATE UNIQUE INDEX IX_Employees_Mobile ON dbo.Employees (Mobile);

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes i
    WHERE i.object_id = OBJECT_ID(N'dbo.Employees')
      AND i.name = N'IX_Employees_Mobile' AND i.is_unique = 1
      AND i.is_disabled = 0 AND i.has_filter = 0
      AND INDEX_COL(N'dbo.Employees', i.index_id, 1) = N'Mobile'
      AND INDEX_COL(N'dbo.Employees', i.index_id, 2) IS NULL
)
    THROW 50001, 'Check IX_Employees_Mobile. Expected a unique index on Mobile.', 1;

INSERT INTO dbo.Employees (FullName, Mobile)
SELECT v.FullName, v.Mobile
FROM (VALUES
    (N'Ahmed Ali',        N'0500000001'),
    (N'Mohammed Hassan',  N'0500000002'),
    (N'Khalid Saleh',     N'0500000003'),
    (N'Abdullah Omar',    N'0500000004'),
    (N'Faisal Nasser',    N'0500000005'),
    (N'Sara Ahmed',       N'0500000006'),
    (N'Noura Fahad',      N'0500000007'),
    (N'Reem Sultan',      N'0500000008'),
    (N'Huda Ibrahim',     N'0500000009'),
    (N'Maha Yousef',      N'0500000010')
) AS v (FullName, Mobile)
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Employees e WITH (UPDLOCK, HOLDLOCK)
    WHERE e.Mobile = v.Mobile
);
COMMIT TRANSACTION;
SELECT Id, FullName, Mobile FROM dbo.Employees ORDER BY Id;
GO
