USE [AMS-Prod10152025]
GO
/****** Object:  StoredProcedure [dbo].[SP_CreateRequest]    Script Date: 07-03-2026 20:15:13 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE [dbo].[SP_CreateRequest]
    @UserId INT,
    @RaiseRequestDetails TTRaiseRequestDetails READONLY,
    @RequestNumber NVARCHAR(50) = '' OUTPUT,
    @Message NVARCHAR(500) = 'Success' OUTPUT,
    @Status INT = 0 OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        -- Early validation: Check if any request details are provided
        IF NOT EXISTS (SELECT 1 FROM @RaiseRequestDetails)
        BEGIN
            SET @Status = 0;
            SET @Message = 'No raise request details provided.';
            RETURN;
        END

        -- Variable Declarations
        DECLARE 
            @OrganizationId INT,
            @OrganizationName NVARCHAR(128),
            @DepartmentId INT,
            @DepartmentName NVARCHAR(128),
            @DepartmentalHODId INT,
            @ITHODId INT,
            @SuperAdminUserId INT,
            @Sequence INT,
            @YearMonth CHAR(4) = FORMAT(GETDATE(), 'yyMM'),
            @NewId INT;

        -- Fetch Organization & Department Info
        SELECT 
            @OrganizationName = Organization,
            @DepartmentName = DepartmentName,
            @DepartmentId = DepartmentId,
            @OrganizationId = OrganizationId
        FROM V_AspNetUsers 
        WHERE Id = @UserId;

        -- Validate user organization/department
        IF @OrganizationId IS NULL OR @DepartmentId IS NULL
        BEGIN
            SET @Status = 0;
            SET @Message = 'User organization or department not found.';
            RETURN;
        END

        -- Get all HODs in a single query (OPTIMIZED: reduced from 3 queries to 1)
        -- Recommended Index: CREATE INDEX IX_V_AspNetUserRoles_Lookup ON V_AspNetUserRoles(OrganizationId, DepartmentId, Name, Department) INCLUDE(UserId)
        SELECT 
            @DepartmentalHODId = MAX(CASE WHEN DepartmentId = @DepartmentId AND Name = 'DepartmentHead' THEN UserId END),
            @ITHODId = MAX(CASE WHEN Department = 'IT' AND Name = 'DepartmentHead' THEN UserId END),
            @SuperAdminUserId = MAX(CASE WHEN Department = 'IT' AND Name = 'SuperAdmin' THEN UserId END)
        FROM V_AspNetUserRoles
        WHERE OrganizationId = @OrganizationId
          AND (
              (DepartmentId = @DepartmentId AND Name = 'DepartmentHead')
              OR (Department = 'IT' AND Name IN ('DepartmentHead', 'SuperAdmin'))
          );

        -- Validate required approvers
        IF @DepartmentalHODId IS NULL OR @ITHODId IS NULL OR @SuperAdminUserId IS NULL
        BEGIN
            SET @Status = 0;
            SET @Message = 'Required approvers (HODs) not found for the organization.';
            RETURN;
        END

        -- Check for pending requests with same items (OPTIMIZED: use EXISTS instead of returning data)
        -- Recommended Index: CREATE INDEX IX_RaiesRequestHeaders_PendingRequests ON RaiesRequestHeaders(CreatedBy, DepartmentalApprovalStatusId, ITDepartmentHODApprovalStatusId, AdminApprovalStatusId) INCLUDE(RequestNumber, RequestDate, Id)
        -- Recommended Index: CREATE INDEX IX_RaiesRequestDetails_Lookup ON RaiesRequestDetails(RaiesRequestHeaderId, AssetAccessoryId, ItemType) INCLUDE(Id)
        IF EXISTS (
            SELECT 1
            FROM dbo.RaiesRequestHeaders AS RRH
            INNER JOIN dbo.RaiesRequestDetails AS RRD
                ON RRD.RaiesRequestHeaderId = RRH.Id
            INNER JOIN @RaiseRequestDetails AS P
                ON P.Id = RRD.AssetAccessoryId
               AND P.ItemType = RRD.ItemType
            WHERE RRH.CreatedBy = @UserId
              AND (
                    RRH.DepartmentalApprovalStatusId IS NULL
                 OR RRH.ITDepartmentHODApprovalStatusId IS NULL
                 OR RRH.AdminApprovalStatusId IS NULL
              )
        )
        BEGIN
            -- Build detailed message with pending items
            DECLARE @PendingItems NVARCHAR(MAX);
            
            WITH CTE_Pending AS (
                SELECT
                    RRH.RequestNumber,
                    RRD.AssetAccessoryId,
                    RRD.ItemType,
                    COALESCE(AM.Name, ACM.Name, LM.Name) AS ItemName,
                    RRH.RequestDate
                FROM dbo.RaiesRequestHeaders AS RRH
                INNER JOIN dbo.RaiesRequestDetails AS RRD
                    ON RRD.RaiesRequestHeaderId = RRH.Id
                INNER JOIN @RaiseRequestDetails AS RRDTVP
                    ON RRDTVP.Id = RRD.AssetAccessoryId
                   AND RRDTVP.ItemType = RRD.ItemType
                LEFT JOIN dbo.AssetMasters AS AM
                    ON AM.Id = RRD.AssetAccessoryId
                   AND RRD.ItemType = 'Asset'
                LEFT JOIN dbo.AccessoryMasters AS ACM
                    ON ACM.Id = RRD.AssetAccessoryId
                   AND RRD.ItemType = 'Accessory'
                LEFT JOIN dbo.LicenceMasters AS LM
                    ON LM.Id = RRD.AssetAccessoryId
                   AND RRD.ItemType IN ('License', 'Licence')
                WHERE RRH.CreatedBy = @UserId
                  AND (
                        RRH.DepartmentalApprovalStatusId IS NULL
                     OR RRH.ITDepartmentHODApprovalStatusId IS NULL
                     OR RRH.AdminApprovalStatusId IS NULL
                  )
            )
            SELECT * FROM CTE_Pending ORDER BY RequestNumber, ItemType, AssetAccessoryId;

            SET @Message = N'You already have a pending request for one or more of these items. Please wait for approval before raising a new request.';
            SET @Status = 0;
            RETURN;
        END

        BEGIN TRANSACTION;

        -- Generate Unique Request Number (OPTIMIZED: clearer logic)
        -- Recommended Index: CREATE INDEX IX_RaiesRequestHeaders_RequestNumberLookup ON RaiesRequestHeaders(DepartmentId, RequestDate) INCLUDE(RequestNumber)
        SELECT 
            @Sequence = ISNULL(
                MAX(
                    TRY_CONVERT(INT, RIGHT(RequestNumber, CHARINDEX('-', REVERSE(RequestNumber)) - 1))
                ),
                0
            ) + 1
        FROM RaiesRequestHeaders WITH (UPDLOCK, HOLDLOCK)
        WHERE DepartmentId = @DepartmentId
          AND YEAR(RequestDate) = YEAR(GETDATE())
          AND RequestNumber LIKE CONCAT('REQ-', @DepartmentName, '-', @YearMonth, '-%');

        -- Build request number with 3-digit zero-padded sequence
        SET @RequestNumber = CONCAT(
            'REQ-',
            @DepartmentName, '-',
            @YearMonth, '-',
            FORMAT(@Sequence, '000')
        );

        -- Insert Header
        INSERT INTO RaiesRequestHeaders (
            RequestNumber, 
            RequestDate, 
            DepartmentalApproverUserId, 
            ITDepartmentHODUserId,
            AdminApproverUserId, 
            IsActive, 
            OrganizationId, 
            DepartmentId, 
            CreatedBy, 
            CreatedDate,
            DepartmentalApprovalStatusId,
            ITDepartmentHODApprovalStatusId,
            AdminApprovalStatusId,
            RequestStatusId
        )
        VALUES (
            UPPER(@RequestNumber), 
            GETDATE(), 
            @DepartmentalHODId, 
            @ITHODId,
            @SuperAdminUserId,
            1, 
            @OrganizationId, 
            @DepartmentId, 
            @UserId, 
            GETDATE(),
            3, -- Pending
            3, -- Pending
            3, -- Pending
            3  -- Pending
        );

        SET @NewId = SCOPE_IDENTITY();

        -- Insert Details
        INSERT INTO RaiesRequestDetails (
            RaiesRequestHeaderId, 
            ItemType, 
            AssetAccessoryId, 
            Quantity, 
            Remarks,
            IsActive,
            DeptApproverId,
            ITHeadApproverId,
            AdminApproverId,
            DeptStatusId,
            ITHeadStatusId,
            AdminStatusId, 
            IsDeleted, 
            DeletedBy, 
            DeletedDate
        )
        SELECT 
            @NewId,
            ItemType,
            Id, 
            Quantity, 
            Remarks,
            1,
            @DepartmentalHODId,
            @ITHODId,
            @SuperAdminUserId,
            3, -- Pending
            3, -- Pending
            3, -- Pending
            0, 
            NULL, 
            NULL
        FROM @RaiseRequestDetails;

        COMMIT TRANSACTION;

        SET @Message = 'Request submitted successfully with Request Number: ' + @RequestNumber;
        SET @Status = 1;

    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        
        SET @Message = ERROR_MESSAGE();
        SET @Status = 0;
    END CATCH
END
GO

/*
RECOMMENDED INDEXES FOR OPTIMAL PERFORMANCE:
---------------------------------------------

1. For HOD lookups:
CREATE NONCLUSTERED INDEX IX_V_AspNetUserRoles_Lookup 
ON V_AspNetUserRoles(OrganizationId, Name, DepartmentId, Department) 
INCLUDE(UserId);

2. For pending request checks:
CREATE NONCLUSTERED INDEX IX_RaiesRequestHeaders_PendingRequests 
ON RaiesRequestHeaders(CreatedBy, DepartmentalApprovalStatusId, ITDepartmentHODApprovalStatusId, AdminApprovalStatusId) 
INCLUDE(RequestNumber, RequestDate, Id);

CREATE NONCLUSTERED INDEX IX_RaiesRequestDetails_Lookup 
ON RaiesRequestDetails(AssetAccessoryId, ItemType, RaiesRequestHeaderId);

3. For sequence number generation:
CREATE NONCLUSTERED INDEX IX_RaiesRequestHeaders_RequestNumberLookup 
ON RaiesRequestHeaders(DepartmentId, RequestDate) 
INCLUDE(RequestNumber);

ADDITIONAL OPTIMIZATION CONSIDERATIONS:
---------------------------------------
- Consider partitioning RaiesRequestHeaders/Details by year if data volume grows significantly
- Monitor execution plan for table scans and add covering indexes as needed
- Consider adding a computed persisted column for the sequence number if generation becomes a bottleneck
- Review isolation level settings - if dirty reads are acceptable for some checks, use READ UNCOMMITTED
*/
