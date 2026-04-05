-- ============================================================
-- Internal Purchase Request - Table & Stored Procedures
-- Created: 02-Mar-2026
-- ============================================================

-- 1. CREATE TABLE: Main Request
CREATE TABLE [dbo].[InternalPurchaseRequests]
(
    [Id]                INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [RequestCode]       NVARCHAR(50) NULL,
    [DepartmentId]      INT NOT NULL,
    [Description]       NVARCHAR(MAX) NULL,
    [Amount]            DECIMAL(18,2) NULL,
    [Remark1]           NVARCHAR(MAX) NULL,
    [Remark2]           NVARCHAR(MAX) NULL,
    [StatusId]          INT NULL DEFAULT 0,           -- 0=Pending, 1=Approved, 2=Rejected, 3=Hold
    [IsActive]          BIT NOT NULL DEFAULT 1,
    [DisplayOrder]      INT NULL DEFAULT 0,
    [CreatedBy]         INT NULL,
    [CreatedDate]       DATETIME NULL DEFAULT GETDATE(),
    [UpdatedBy]         INT NULL,
    [UpdatedDate]       DATETIME NULL,
    [IsDeleted]         BIT NOT NULL DEFAULT 0,
    [DeletedBy]         INT NULL,
    [DeletedDate]       DATETIME NULL,

    CONSTRAINT [FK_InternalPurchaseRequests_DepartmentMasters] 
        FOREIGN KEY ([DepartmentId]) REFERENCES [dbo].[DepartmentMasters]([Id])
);
GO

-- 2. CREATE TABLE: Supplier Type Master (lookup)
CREATE TABLE [dbo].[SupplierTypeMasters]
(
    [Id]            INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Name]          NVARCHAR(100) NOT NULL,
    [IsActive]      BIT NOT NULL DEFAULT 1,
    [IsDeleted]     BIT NOT NULL DEFAULT 0,
    [CreatedBy]     INT NULL,
    [CreatedDate]   DATETIME NULL DEFAULT GETDATE()
);
GO

-- Seed supplier types
INSERT INTO [dbo].[SupplierTypeMasters] ([Name]) VALUES
('Manufacturer'),
('OEM'),
('IT Development'),
('Consulting'),
('SI Partner'),
('Infra & Networking'),
('Others');
GO

-- 3. CREATE TABLE: Junction table (many-to-many)
CREATE TABLE [dbo].[InternalPurchaseRequestSupplierTypes]
(
    [Id]                        INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [InternalPurchaseRequestId] INT NOT NULL,
    [SupplierTypeMasterId]      INT NOT NULL,

    CONSTRAINT [FK_IPRST_InternalPurchaseRequests] 
        FOREIGN KEY ([InternalPurchaseRequestId]) REFERENCES [dbo].[InternalPurchaseRequests]([Id]),
    CONSTRAINT [FK_IPRST_SupplierTypeMasters] 
        FOREIGN KEY ([SupplierTypeMasterId]) REFERENCES [dbo].[SupplierTypeMasters]([Id]),
    CONSTRAINT [UQ_IPRST_Request_SupplierType] 
        UNIQUE ([InternalPurchaseRequestId], [SupplierTypeMasterId])
);
GO

-- 4. VIEW
CREATE VIEW [dbo].[V_InternalPurchaseRequests]
AS
SELECT 
    IPR.Id,
    IPR.RequestCode,
    IPR.DepartmentId,
    DM.Name AS Department,
    IPR.[Description],
    IPR.Amount,
    IPR.Remark1,
    IPR.Remark2,
    IPR.StatusId,
    CASE IPR.StatusId
        WHEN 0 THEN 'Pending'
        WHEN 1 THEN 'Approved'
        WHEN 2 THEN 'Rejected'
        WHEN 3 THEN 'Hold'
        ELSE 'Unknown'
    END AS StatusName,
    -- Aggregate supplier types into a display string
    STUFF((
        SELECT ', ' + STM.Name
        FROM InternalPurchaseRequestSupplierTypes IPRST
        JOIN SupplierTypeMasters STM ON STM.Id = IPRST.SupplierTypeMasterId
        WHERE IPRST.InternalPurchaseRequestId = IPR.Id
        FOR XML PATH(''), TYPE
    ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS SupplierTypes,
    -- Aggregate supplier type IDs as comma-separated string for edit form
    STUFF((
        SELECT ',' + CAST(IPRST.SupplierTypeMasterId AS NVARCHAR(10))
        FROM InternalPurchaseRequestSupplierTypes IPRST
        WHERE IPRST.InternalPurchaseRequestId = IPR.Id
        FOR XML PATH('')
    ), 1, 1, '') AS SupplierTypeIds,
    IPR.IsActive,
    IPR.DisplayOrder,
    IPR.CreatedBy,
    CU.FirstName + ' ' + CU.LastName AS CreatedByUser,
    IPR.CreatedDate,
    IPR.UpdatedBy,
    IPR.UpdatedDate,
    IPR.IsDeleted,
    IPR.DeletedBy,
    IPR.DeletedDate
FROM InternalPurchaseRequests IPR
LEFT JOIN DepartmentMasters DM ON DM.Id = IPR.DepartmentId AND DM.IsDeleted = 0 AND DM.IsActive = 1
LEFT JOIN AspNetUsers CU ON CU.Id = IPR.CreatedBy
WHERE IPR.IsDeleted = 0;
GO

-- 5. TABLE TYPE: For passing supplier type IDs
CREATE TYPE [dbo].[TTSupplierTypeIds] AS TABLE
(
    [SupplierTypeMasterId] INT NOT NULL
);
GO

-- 6. STORED PROCEDURE: Insert/Update
CREATE PROCEDURE [dbo].[SP_UpsertInternalPurchaseRequest]
    @Id              INT = 0,
    @DepartmentId    INT,
    @Description     NVARCHAR(MAX) = NULL,
    @Amount          DECIMAL(18,2) = NULL,
    @Remark1         NVARCHAR(MAX) = NULL,
    @Remark2         NVARCHAR(MAX) = NULL,
    @SupplierTypeIds TTSupplierTypeIds READONLY,
    @CreatedBy       INT,
    @Message         NVARCHAR(500) = 'Success' OUTPUT,
    @Status          INT = 0 OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF @Id = 0
        BEGIN
            -- Generate Request Code: IPR-YYYYMMDD-NNNN
            DECLARE @NextSeq INT;
            SELECT @NextSeq = ISNULL(MAX(Id), 0) + 1 FROM InternalPurchaseRequests;

            DECLARE @RequestCode NVARCHAR(50);
            SET @RequestCode = CONCAT('IPR-', FORMAT(GETDATE(), 'yyyyMMdd'), '-', RIGHT('0000' + CAST(@NextSeq AS NVARCHAR), 4));

            INSERT INTO InternalPurchaseRequests
            (RequestCode, DepartmentId, [Description], Amount, Remark1, Remark2, StatusId, IsActive, CreatedBy, CreatedDate)
            VALUES
            (@RequestCode, @DepartmentId, @Description, @Amount, @Remark1, @Remark2, 0, 1, @CreatedBy, GETDATE());

            SET @Id = SCOPE_IDENTITY();
            SET @Message = CONCAT('Purchase Request ', @RequestCode, ' created successfully.');
        END
        ELSE
        BEGIN
            UPDATE InternalPurchaseRequests
            SET 
                DepartmentId  = @DepartmentId,
                [Description] = @Description,
                Amount        = @Amount,
                Remark1       = @Remark1,
                Remark2       = @Remark2,
                UpdatedBy     = @CreatedBy,
                UpdatedDate   = GETDATE()
            WHERE Id = @Id AND IsDeleted = 0;

            -- Clear old supplier types before re-inserting
            DELETE FROM InternalPurchaseRequestSupplierTypes
            WHERE InternalPurchaseRequestId = @Id;

            SET @Message = 'Purchase Request updated successfully.';
        END

        -- Insert supplier types from table-valued parameter
        INSERT INTO InternalPurchaseRequestSupplierTypes (InternalPurchaseRequestId, SupplierTypeMasterId)
        SELECT @Id, SupplierTypeMasterId
        FROM @SupplierTypeIds;

        SET @Status = 1;
        COMMIT;
    END TRY
    BEGIN CATCH
        ROLLBACK;
        SET @Message = 'Error: ' + ERROR_MESSAGE();
        SET @Status = 0;
    END CATCH
END
GO

-- 7. STORED PROCEDURE: Get (Paginated for ag-grid infinite row model)
CREATE OR ALTER PROCEDURE [dbo].[SP_GetInternalPurchaseRequests]
    @PageIndex        INT = 0,
    @PageSize         INT = 100,
    @SortColumn       NVARCHAR(50) = 'Id',
    @SortDirection    NVARCHAR(4) = 'DESC',
    @FilterRequestCode NVARCHAR(50) = NULL,
    @FilterDepartment NVARCHAR(100) = NULL,
    @FilterStatus     NVARCHAR(50) = NULL,
    @FilterL1ApprovedBy     NVARCHAR(50) = NULL,
    @FilterL2ApprovedBy     NVARCHAR(50) = NULL,
    @FilterCreatedBy     NVARCHAR(50) = NULL,
    @UserId           INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        Id
		,RequestCode
		,DepartmentId
		,Department
		,Description
		,Amount
		,Remark1
		,Remark2
		,StatusId
		,CurrentApprovalLevel
		,StatusName
		,SupplierTypes
		,SupplierTypeIds
		,L1ApprovedBy
		,L1ApprovedByUser
		,L1ApprovedDate
		,L2ApprovedBy
		,L2ApprovedByUser
		,L2ApprovedDate
		,RejectedBy
		,RejectedByUser
		,RejectedDate
		,RejectionRemark
		,MaxApprovalLevel
		,IsActive
		,DisplayOrder
		,CreatedBy
		,CreatedByUser
		,CreatedDate
		,UpdatedBy
		,UpdatedDate
		,IsDeleted
		,DeletedBy
		,DeletedDate
    FROM V_InternalPurchaseRequests
    WHERE IsActive = 1
        AND (@FilterRequestCode IS NULL OR RequestCode LIKE '%' + @FilterRequestCode + '%')
        AND (@FilterDepartment IS NULL OR Department LIKE '%' + @FilterDepartment + '%')
        AND (@FilterStatus IS NULL OR StatusName LIKE '%' + @FilterStatus + '%')
        AND (@FilterL1ApprovedBy IS NULL OR L1ApprovedByUser LIKE '%' + @FilterL1ApprovedBy + '%')
        AND (@FilterL2ApprovedBy IS NULL OR L2ApprovedByUser LIKE '%' + @FilterL2ApprovedBy + '%')
        AND (@FilterCreatedBy IS NULL OR CreatedByUser LIKE '%' + @FilterCreatedBy + '%')
    ORDER BY
        CASE WHEN @SortDirection = 'ASC' THEN
            CASE @SortColumn
                WHEN 'Id' THEN CAST(Id AS NVARCHAR(50))
                WHEN 'RequestCode' THEN RequestCode
                WHEN 'Department' THEN Department
                WHEN 'CreatedDate' THEN CONVERT(NVARCHAR(50), CreatedDate, 120)
                ELSE CAST(Id AS NVARCHAR(50))
            END
        END ASC,
        CASE WHEN @SortDirection = 'DESC' THEN
            CASE @SortColumn
                WHEN 'Id' THEN CAST(Id AS NVARCHAR(50))
                WHEN 'RequestCode' THEN RequestCode
                WHEN 'Department' THEN Department
                WHEN 'CreatedDate' THEN CONVERT(NVARCHAR(50), CreatedDate, 120)
                ELSE CAST(Id AS NVARCHAR(50))
            END
        END DESC
    OFFSET @PageIndex * @PageSize ROWS
    FETCH NEXT @PageSize ROWS ONLY;
END
GO

-- 8. STORED PROCEDURE: Soft Delete
CREATE PROCEDURE [dbo].[SP_DeleteInternalPurchaseRequest]
    @Id         INT,
    @DeletedBy  INT,
    @Message    NVARCHAR(500) = 'Success' OUTPUT,
    @Status     INT = 0 OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM InternalPurchaseRequests WHERE Id = @Id AND IsDeleted = 0)
        BEGIN
            SET @Message = 'Purchase Request not found or already deleted.';
            SET @Status = 0;
            RETURN;
        END

        UPDATE InternalPurchaseRequests
        SET 
            IsDeleted   = 1,
            IsActive    = 0,
            DeletedBy   = @DeletedBy,
            DeletedDate = GETDATE()
        WHERE Id = @Id;

        SET @Message = 'Purchase Request deleted successfully.';
        SET @Status = 1;
    END TRY
    BEGIN CATCH
        SET @Message = 'Error: ' + ERROR_MESSAGE();
        SET @Status = 0;
    END CATCH
END
GO

-- ============================================================
-- Multi-Level Approval System
-- ============================================================

-- 9. APPROVAL CONFIG TABLE: Defines who approves at each level
CREATE TABLE [dbo].[IPR_ApprovalConfig]
(
    [Id]              INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [ApprovalLevel]   INT NOT NULL,
    [ApproverUserId]  INT NOT NULL,
    [ApproverName]    NVARCHAR(100) NULL,
    [IsActive]        BIT NOT NULL DEFAULT 1,
    [IsDeleted]       BIT NOT NULL DEFAULT 0,
    [CreatedBy]       INT NULL,
    [CreatedDate]     DATETIME NULL DEFAULT GETDATE(),

    CONSTRAINT [FK_IPRApprovalConfig_AspNetUsers] 
        FOREIGN KEY ([ApproverUserId]) REFERENCES [dbo].[AspNetUsers]([Id]),
    CONSTRAINT [UQ_IPRApprovalConfig_Level] 
        UNIQUE ([ApprovalLevel])
);
GO

-- Seed: Arun = Level 1 (userId=1), Manoj = Level 2 (userId=2)
-- ⚠️ Replace userId 1 and 2 with actual AspNetUsers.Id values
INSERT INTO [dbo].[IPR_ApprovalConfig] ([ApprovalLevel], [ApproverUserId], [ApproverName])
VALUES 
(1, 1, 'Arun'),
(2, 2, 'Manoj');
GO

-- 10. APPROVAL LOG TABLE: Audit trail of every action
CREATE TABLE [dbo].[IPR_ApprovalLogs]
(
    [Id]                        INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [InternalPurchaseRequestId] INT NOT NULL,
    [ApprovalLevel]             INT NOT NULL,
    [Action]                    NVARCHAR(20) NOT NULL,      -- 'Approved' or 'Rejected'
    [ActionBy]                  INT NOT NULL,
    [ActionDate]                DATETIME NOT NULL DEFAULT GETDATE(),
    [Remark]                    NVARCHAR(MAX) NULL,

    CONSTRAINT [FK_IPRApprovalLogs_Request] 
        FOREIGN KEY ([InternalPurchaseRequestId]) REFERENCES [dbo].[InternalPurchaseRequests]([Id]),
    CONSTRAINT [FK_IPRApprovalLogs_ActionBy] 
        FOREIGN KEY ([ActionBy]) REFERENCES [dbo].[AspNetUsers]([Id])
);
GO

-- 11. ALTER TABLE: Add approval tracking columns
ALTER TABLE [dbo].[InternalPurchaseRequests]
    ADD [CurrentApprovalLevel] INT NULL DEFAULT 0;   -- Tracks which level is next (0=pending L1)
GO

-- 12. UPDATE VIEW: Include approval details
-- Drop and recreate the view
DROP VIEW IF EXISTS [dbo].[V_InternalPurchaseRequests];
GO

CREATE VIEW [dbo].[V_InternalPurchaseRequests]
AS
SELECT 
    IPR.Id,
    IPR.RequestCode,
    IPR.DepartmentId,
    DM.Name AS Department,
    IPR.[Description],
    IPR.Amount,
    IPR.Remark1,
    IPR.Remark2,
    IPR.StatusId,
    IPR.CurrentApprovalLevel,
    CASE IPR.StatusId
        WHEN 0 THEN 'Pending'
        WHEN 1 THEN 'L1 Approved'
        WHEN 2 THEN 'Fully Approved'
        WHEN 3 THEN 'Rejected'
        ELSE 'Unknown'
    END AS StatusName,
    -- Aggregate supplier types
    STUFF((
        SELECT ', ' + STM.Name
        FROM InternalPurchaseRequestSupplierTypes IPRST
        JOIN SupplierTypeMasters STM ON STM.Id = IPRST.SupplierTypeMasterId
        WHERE IPRST.InternalPurchaseRequestId = IPR.Id
        FOR XML PATH(''), TYPE
    ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS SupplierTypes,
    -- Aggregate supplier type IDs as comma-separated string for edit form
    STUFF((
        SELECT ',' + CAST(IPRST.SupplierTypeMasterId AS NVARCHAR(10))
        FROM InternalPurchaseRequestSupplierTypes IPRST
        WHERE IPRST.InternalPurchaseRequestId = IPR.Id
        FOR XML PATH('')
    ), 1, 1, '') AS SupplierTypeIds,
    -- L1 Approval Info
    L1.ActionBy AS L1ApprovedBy,
    L1U.FirstName + ' ' + L1U.LastName AS L1ApprovedByUser,
    L1.ActionDate AS L1ApprovedDate,
    -- L2 Approval Info
    L2.ActionBy AS L2ApprovedBy,
    L2U.FirstName + ' ' + L2U.LastName AS L2ApprovedByUser,
    L2.ActionDate AS L2ApprovedDate,
    -- Rejection Info
    REJ.ActionBy AS RejectedBy,
    REJU.FirstName + ' ' + REJU.LastName AS RejectedByUser,
    REJ.ActionDate AS RejectedDate,
    REJ.Remark AS RejectionRemark,
    -- Max approval level (for dynamic level count)
    (SELECT MAX(ApprovalLevel) FROM IPR_ApprovalConfig WHERE IsActive = 1 AND IsDeleted = 0) AS MaxApprovalLevel,
    IPR.IsActive,
    IPR.DisplayOrder,
    IPR.CreatedBy,
    CU.FirstName + ' ' + CU.LastName AS CreatedByUser,
    IPR.CreatedDate,
    IPR.UpdatedBy,
    IPR.UpdatedDate,
    IPR.IsDeleted,
    IPR.DeletedBy,
    IPR.DeletedDate
FROM InternalPurchaseRequests IPR
LEFT JOIN DepartmentMasters DM ON DM.Id = IPR.DepartmentId AND DM.IsDeleted = 0 AND DM.IsActive = 1
LEFT JOIN AspNetUsers CU ON CU.Id = IPR.CreatedBy
-- L1 approval log
LEFT JOIN IPR_ApprovalLogs L1 ON L1.InternalPurchaseRequestId = IPR.Id AND L1.ApprovalLevel = 1 AND L1.[Action] = 'Approved'
LEFT JOIN AspNetUsers L1U ON L1U.Id = L1.ActionBy
-- L2 approval log
LEFT JOIN IPR_ApprovalLogs L2 ON L2.InternalPurchaseRequestId = IPR.Id AND L2.ApprovalLevel = 2 AND L2.[Action] = 'Approved'
LEFT JOIN AspNetUsers L2U ON L2U.Id = L2.ActionBy
-- Rejection log (latest rejection)
OUTER APPLY (
    SELECT TOP 1 * FROM IPR_ApprovalLogs 
    WHERE InternalPurchaseRequestId = IPR.Id AND [Action] = 'Rejected'
    ORDER BY ActionDate DESC
) REJ
LEFT JOIN AspNetUsers REJU ON REJU.Id = REJ.ActionBy
WHERE IPR.IsDeleted = 0;
GO

-- 13. STORED PROCEDURE: Approve (works for any level)
CREATE PROCEDURE [dbo].[SP_ApproveInternalPurchaseRequest]
    @Id         INT,
    @UserId     INT,
    @Message    NVARCHAR(500) = 'Success' OUTPUT,
    @Status     INT = 0 OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        -- Check request exists
        IF NOT EXISTS (SELECT 1 FROM InternalPurchaseRequests WHERE Id = @Id AND IsDeleted = 0)
        BEGIN
            SET @Message = 'Purchase Request not found.';
            SET @Status = 0;
            RETURN;
        END

        -- Check request is not already rejected or fully approved
        DECLARE @CurrentStatusId INT;
        SELECT @CurrentStatusId = StatusId FROM InternalPurchaseRequests WHERE Id = @Id;

        IF @CurrentStatusId = 3
        BEGIN
            SET @Message = 'Request has already been rejected.';
            SET @Status = 0;
            RETURN;
        END

        -- Get max approval level
        DECLARE @MaxLevel INT;
        SELECT @MaxLevel = MAX(ApprovalLevel) FROM IPR_ApprovalConfig WHERE IsActive = 1 AND IsDeleted = 0;

        IF @CurrentStatusId = @MaxLevel
        BEGIN
            SET @Message = 'Request is already fully approved.';
            SET @Status = 0;
            RETURN;
        END

        -- Determine next approval level
        DECLARE @NextLevel INT;
        SET @NextLevel = ISNULL((SELECT CurrentApprovalLevel FROM InternalPurchaseRequests WHERE Id = @Id), 0) + 1;

        -- Verify if the user is an approver, and what their configured level is
        DECLARE @UserApprovalLevel INT;
        SELECT @UserApprovalLevel = ApprovalLevel 
        FROM IPR_ApprovalConfig 
        WHERE ApproverUserId = @UserId AND IsActive = 1 AND IsDeleted = 0;

        IF @UserApprovalLevel IS NULL
        BEGIN
            SET @Message = 'You are not configured as an approver.';
            SET @Status = 0;
            RETURN;
        END

        -- Explicit hierarchy check: block if they are trying to approve when a lower level is still pending
        IF @UserApprovalLevel > @NextLevel
        BEGIN
            SET @Message = CONCAT('Cannot approve. This request is currently pending Level ', @NextLevel, ' approval.');
            SET @Status = 0;
            RETURN;
        END

        -- Verify the current user is exactly the approver for this current pending level
        IF @UserApprovalLevel < @NextLevel OR NOT EXISTS (
            SELECT 1 FROM IPR_ApprovalConfig 
            WHERE ApprovalLevel = @NextLevel AND ApproverUserId = @UserId AND IsActive = 1 AND IsDeleted = 0
        )
        BEGIN
            SET @Message = 'You are not authorized to approve at this level.';
            SET @Status = 0;
            RETURN;
        END

        -- Check if already approved at this level
        IF EXISTS (
            SELECT 1 FROM IPR_ApprovalLogs 
            WHERE InternalPurchaseRequestId = @Id AND ApprovalLevel = @NextLevel AND [Action] = 'Approved'
        )
        BEGIN
            SET @Message = 'This level has already been approved.';
            SET @Status = 0;
            RETURN;
        END

        BEGIN TRANSACTION;

        -- Insert approval log
        INSERT INTO IPR_ApprovalLogs (InternalPurchaseRequestId, ApprovalLevel, [Action], ActionBy, ActionDate)
        VALUES (@Id, @NextLevel, 'Approved', @UserId, GETDATE());

        -- Update request status
        DECLARE @NewStatusId INT;
        IF @NextLevel = @MaxLevel
            SET @NewStatusId = 2;  -- Fully Approved
        ELSE
            SET @NewStatusId = 1;  -- Partially approved (L1 done, waiting L2+)

        UPDATE InternalPurchaseRequests
        SET StatusId = @NewStatusId,
            CurrentApprovalLevel = @NextLevel,
            UpdatedBy = @UserId,
            UpdatedDate = GETDATE()
        WHERE Id = @Id;

        SET @Message = CONCAT('Level ', @NextLevel, ' approval successful.');
        SET @Status = 1;

        COMMIT;
    END TRY
    BEGIN CATCH
        ROLLBACK;
        SET @Message = 'Error: ' + ERROR_MESSAGE();
        SET @Status = 0;
    END CATCH
END
GO

-- 14. STORED PROCEDURE: Reject (at any level)
CREATE PROCEDURE [dbo].[SP_RejectInternalPurchaseRequest]
    @Id         INT,
    @UserId     INT,
    @Remark     NVARCHAR(MAX) = NULL,
    @Message    NVARCHAR(500) = 'Success' OUTPUT,
    @Status     INT = 0 OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM InternalPurchaseRequests WHERE Id = @Id AND IsDeleted = 0)
        BEGIN
            SET @Message = 'Purchase Request not found.';
            SET @Status = 0;
            RETURN;
        END

        DECLARE @CurrentStatusId INT;
        SELECT @CurrentStatusId = StatusId FROM InternalPurchaseRequests WHERE Id = @Id;

        IF @CurrentStatusId IN (2, 3)
        BEGIN
            SET @Message = 'Request is already fully approved or rejected.';
            SET @Status = 0;
            RETURN;
        END

        -- Verify user is a valid approver at some level
        DECLARE @NextLevel INT;
        SET @NextLevel = ISNULL((SELECT CurrentApprovalLevel FROM InternalPurchaseRequests WHERE Id = @Id), 0) + 1;

        IF NOT EXISTS (
            SELECT 1 FROM IPR_ApprovalConfig 
            WHERE ApprovalLevel = @NextLevel AND ApproverUserId = @UserId AND IsActive = 1 AND IsDeleted = 0
        )
        BEGIN
            SET @Message = 'You are not authorized to reject at this level.';
            SET @Status = 0;
            RETURN;
        END

        BEGIN TRANSACTION;

        -- Insert rejection log
        INSERT INTO IPR_ApprovalLogs (InternalPurchaseRequestId, ApprovalLevel, [Action], ActionBy, ActionDate, Remark)
        VALUES (@Id, @NextLevel, 'Rejected', @UserId, GETDATE(), @Remark);

        -- Update status to Rejected
        UPDATE InternalPurchaseRequests
        SET StatusId = 3,
            UpdatedBy = @UserId,
            UpdatedDate = GETDATE()
        WHERE Id = @Id;

        SET @Message = 'Request rejected successfully.';
        SET @Status = 1;

        COMMIT;
    END TRY
    BEGIN CATCH
        ROLLBACK;
        SET @Message = 'Error: ' + ERROR_MESSAGE();
        SET @Status = 0;
    END CATCH
END
GO
