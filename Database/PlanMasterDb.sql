/* Run this script in SQL Server Management Studio or sqlcmd. */
IF DB_ID(N'PlanMasterDb') IS NULL CREATE DATABASE PlanMasterDb;
GO
USE PlanMasterDb;
GO
IF OBJECT_ID(N'dbo.LoanPlan', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.LoanPlan
    (
        PlanId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_LoanPlan PRIMARY KEY,
        PlanName NVARCHAR(80) NOT NULL,
        TenureMonths INT NOT NULL,
        AnnualRate DECIMAL(6,3) NOT NULL,
        CreatedAt DATETIME2(0) NOT NULL CONSTRAINT DF_LoanPlan_CreatedAt DEFAULT SYSUTCDATETIME(),
        CONSTRAINT UQ_LoanPlan_PlanName UNIQUE (PlanName),
        CONSTRAINT CK_LoanPlan_Tenure CHECK (TenureMonths BETWEEN 1 AND 600),
        CONSTRAINT CK_LoanPlan_AnnualRate CHECK (AnnualRate > 0 AND AnnualRate <= 100)
    );
END;
GO
CREATE OR ALTER PROCEDURE dbo.Plan_GetAll
AS
BEGIN
    SET NOCOUNT ON;
    SELECT PlanId, PlanName, TenureMonths, AnnualRate FROM dbo.LoanPlan ORDER BY PlanName;
END;
GO
CREATE OR ALTER PROCEDURE dbo.Plan_GetById @PlanId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT PlanId, PlanName, TenureMonths, AnnualRate FROM dbo.LoanPlan WHERE PlanId = @PlanId;
END;
GO
CREATE OR ALTER PROCEDURE dbo.Plan_Save @PlanName NVARCHAR(80), @TenureMonths INT, @AnnualRate DECIMAL(6,3)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.LoanPlan (PlanName, TenureMonths, AnnualRate) VALUES (LTRIM(RTRIM(@PlanName)), @TenureMonths, @AnnualRate);
END;
GO

/* Example plans for trying the EMI dropdown. */
IF NOT EXISTS (SELECT 1 FROM dbo.LoanPlan WHERE PlanName = N'Home Loan')
    INSERT INTO dbo.LoanPlan (PlanName, TenureMonths, AnnualRate)
    VALUES (N'Home Loan', 36, 7.000);

IF NOT EXISTS (SELECT 1 FROM dbo.LoanPlan WHERE PlanName = N'Car Loan')
    INSERT INTO dbo.LoanPlan (PlanName, TenureMonths, AnnualRate)
    VALUES (N'Car Loan', 24, 12.000);
GO
