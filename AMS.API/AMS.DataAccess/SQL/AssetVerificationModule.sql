/*
   Asset Verification Module - SQL Server DDL
   Created: 2026-03-20
*/

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID('dbo.VerificationCycles', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.VerificationCycles
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_VerificationCycles PRIMARY KEY,
        CycleCode NVARCHAR(30) NOT NULL,
        CycleMonth DATE NOT NULL,
        OpenDate DATE NOT NULL,
        DueDate DATE NOT NULL,
        VerificationWindowDays INT NOT NULL,
        Status INT NOT NULL,
        TriggeredByUserId INT NOT NULL,
        TriggeredAt DATETIME2 NOT NULL CONSTRAINT DF_VerificationCycles_TriggeredAt DEFAULT SYSUTCDATETIME(),
        FinalizedByUserId INT NULL,
        FinalizedAt DATETIME2 NULL,
        Remarks NVARCHAR(1000) NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_VerificationCycles_IsActive DEFAULT 1,
        IsDeleted BIT NOT NULL CONSTRAINT DF_VerificationCycles_IsDeleted DEFAULT 0,
        CreatedBy INT NULL,
        CreatedDate DATETIME2 NOT NULL CONSTRAINT DF_VerificationCycles_CreatedDate DEFAULT SYSUTCDATETIME(),
        UpdatedBy INT NULL,
        UpdatedDate DATETIME2 NULL
    );

    CREATE UNIQUE INDEX UX_VerificationCycles_CycleMonth ON dbo.VerificationCycles(CycleMonth);
    CREATE UNIQUE INDEX UX_VerificationCycles_CycleCode ON dbo.VerificationCycles(CycleCode);
END
GO

IF OBJECT_ID('dbo.AssetAssignments', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.AssetAssignments
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AssetAssignments PRIMARY KEY,
        AssetInventoryId INT NOT NULL,
        BCMUserId INT NOT NULL,
        BMUserId INT NOT NULL,
        BranchId INT NOT NULL,
        RegionId INT NULL,
        LocationId INT NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_AssetAssignments_IsActive DEFAULT 1,
        IsDeleted BIT NOT NULL CONSTRAINT DF_AssetAssignments_IsDeleted DEFAULT 0,
        CreatedBy INT NULL,
        CreatedDate DATETIME2 NOT NULL CONSTRAINT DF_AssetAssignments_CreatedDate DEFAULT SYSUTCDATETIME(),
        UpdatedBy INT NULL,
        UpdatedDate DATETIME2 NULL,

        CONSTRAINT FK_AssetAssignments_AssetInventories FOREIGN KEY (AssetInventoryId) REFERENCES dbo.AssetInventories(Id),
        CONSTRAINT FK_AssetAssignments_BCMUser FOREIGN KEY (BCMUserId) REFERENCES dbo.AspNetUsers(Id),
        CONSTRAINT FK_AssetAssignments_BMUser FOREIGN KEY (BMUserId) REFERENCES dbo.AspNetUsers(Id)
    );

    CREATE UNIQUE INDEX UX_AssetAssignments_AssetInventoryId ON dbo.AssetAssignments(AssetInventoryId);
    CREATE INDEX IX_AssetAssignments_BCMUserId ON dbo.AssetAssignments(BCMUserId);
    CREATE INDEX IX_AssetAssignments_BMUserId ON dbo.AssetAssignments(BMUserId);
END
GO

IF OBJECT_ID('dbo.AssetVerifications', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.AssetVerifications
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AssetVerifications PRIMARY KEY,
        VerificationCycleId INT NOT NULL,
        AssetInventoryId INT NOT NULL,
        BCMUserId INT NOT NULL,
        BMUserId INT NOT NULL,
        VerificationStatus INT NOT NULL,
        DecisionStatus INT NOT NULL,
        Remarks NVARCHAR(1000) NULL,
        DamageImagePath NVARCHAR(500) NULL,
        BCMSubmittedAt DATETIME2 NULL,
        BMActionAt DATETIME2 NULL,
        BMComments NVARCHAR(1000) NULL,
        FinalActionAt DATETIME2 NULL,
        FinalComments NVARCHAR(1000) NULL,
        IsDeleted BIT NOT NULL CONSTRAINT DF_AssetVerifications_IsDeleted DEFAULT 0,
        UpdatedBy INT NULL,
        UpdatedDate DATETIME2 NULL,

        CONSTRAINT FK_AssetVerifications_Cycle FOREIGN KEY (VerificationCycleId) REFERENCES dbo.VerificationCycles(Id),
        CONSTRAINT FK_AssetVerifications_Asset FOREIGN KEY (AssetInventoryId) REFERENCES dbo.AssetInventories(Id),
        CONSTRAINT FK_AssetVerifications_BCMUser FOREIGN KEY (BCMUserId) REFERENCES dbo.AspNetUsers(Id),
        CONSTRAINT FK_AssetVerifications_BMUser FOREIGN KEY (BMUserId) REFERENCES dbo.AspNetUsers(Id)
    );

    CREATE UNIQUE INDEX UX_AssetVerifications_CycleAsset ON dbo.AssetVerifications(VerificationCycleId, AssetInventoryId);
    CREATE INDEX IX_AssetVerifications_BCMUserId ON dbo.AssetVerifications(BCMUserId);
    CREATE INDEX IX_AssetVerifications_BMUserId ON dbo.AssetVerifications(BMUserId);
    CREATE INDEX IX_AssetVerifications_DecisionStatus ON dbo.AssetVerifications(DecisionStatus);
END
GO

IF OBJECT_ID('dbo.ApprovalLogs', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ApprovalLogs
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ApprovalLogs PRIMARY KEY,
        VerificationCycleId INT NOT NULL,
        AssetVerificationRecordId INT NULL,
        ActionByUserId INT NOT NULL,
        ActionByRole NVARCHAR(100) NOT NULL,
        ActionStatus INT NOT NULL,
        Comments NVARCHAR(1000) NULL,
        ActionAt DATETIME2 NOT NULL CONSTRAINT DF_ApprovalLogs_ActionAt DEFAULT SYSUTCDATETIME(),
        MetadataJson NVARCHAR(MAX) NULL,

        CONSTRAINT FK_ApprovalLogs_Cycle FOREIGN KEY (VerificationCycleId) REFERENCES dbo.VerificationCycles(Id),
        CONSTRAINT FK_ApprovalLogs_Record FOREIGN KEY (AssetVerificationRecordId) REFERENCES dbo.AssetVerifications(Id)
    );

    CREATE INDEX IX_ApprovalLogs_Cycle_ActionAt ON dbo.ApprovalLogs(VerificationCycleId, ActionAt DESC);
END
GO

IF OBJECT_ID('dbo.Notifications', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Notifications
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Notifications PRIMARY KEY,
        VerificationCycleId INT NOT NULL,
        RecipientUserId INT NOT NULL,
        NotificationType INT NOT NULL,
        Subject NVARCHAR(250) NOT NULL,
        Body NVARCHAR(MAX) NULL,
        IsSent BIT NOT NULL CONSTRAINT DF_Notifications_IsSent DEFAULT 0,
        SentAt DATETIME2 NULL,
        Channel NVARCHAR(30) NOT NULL CONSTRAINT DF_Notifications_Channel DEFAULT 'Email',
        FailureReason NVARCHAR(1000) NULL,
        CreatedDate DATETIME2 NOT NULL CONSTRAINT DF_Notifications_CreatedDate DEFAULT SYSUTCDATETIME(),

        CONSTRAINT FK_Notifications_Cycle FOREIGN KEY (VerificationCycleId) REFERENCES dbo.VerificationCycles(Id),
        CONSTRAINT FK_Notifications_User FOREIGN KEY (RecipientUserId) REFERENCES dbo.AspNetUsers(Id)
    );

    CREATE INDEX IX_Notifications_Cycle ON dbo.Notifications(VerificationCycleId);
    CREATE INDEX IX_Notifications_User ON dbo.Notifications(RecipientUserId);
END
GO
