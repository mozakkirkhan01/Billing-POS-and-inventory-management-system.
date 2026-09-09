-- Run against the application database before deploying the updated API.
-- Nullable columns preserve existing supplier records. Safe to run again.
USE [ShimlaDressCollection];
GO

SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF COL_LENGTH('dbo.Supplier', 'AccountHolderName') IS NULL
    ALTER TABLE [dbo].[Supplier] ADD [AccountHolderName] NVARCHAR(250) NULL;

IF COL_LENGTH('dbo.Supplier', 'BankName') IS NULL
    ALTER TABLE [dbo].[Supplier] ADD [BankName] NVARCHAR(250) NULL;

IF COL_LENGTH('dbo.Supplier', 'AccountNumber') IS NULL
    ALTER TABLE [dbo].[Supplier] ADD [AccountNumber] NVARCHAR(50) NULL;

IF COL_LENGTH('dbo.Supplier', 'IFSCCode') IS NULL
    ALTER TABLE [dbo].[Supplier] ADD [IFSCCode] NVARCHAR(11) NULL;

IF COL_LENGTH('dbo.Supplier', 'BranchName') IS NULL
    ALTER TABLE [dbo].[Supplier] ADD [BranchName] NVARCHAR(250) NULL;

COMMIT TRANSACTION;
GO
