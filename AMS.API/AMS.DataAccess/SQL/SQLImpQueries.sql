SELECT WorkdayId,EmployeeCode,FirstName,Gender,PersonalPhoneNumber,UserName,Grade,NewExternalPosition,OrganizationId,Region,Branch,LocationId,Department,Designation,ReportingManager
 FROM UserMasterSeedDataNew

 --INSERT INTO UserMasterSeedDataNew(WorkdayId,EmployeeCode,FirstName,Gender,PersonalPhoneNumber,UserName,Grade,NewExternalPosition,OrganizationId,Region,Branch,LocationId,Department,Designation,ReportingManager)
Select  DISTINCT A.WorkdayId,A.EmployeeCode,A.Name,A.Gender,A.MobileNumber,A.BusinessMailID,'A'Grade,'New - 2025'NewExternalPosition,1,R.Id,D.Id,
E.Id,B.Id,C.Id,NULL




--DISTINCT A.Status,A.EmployeeCode,A.WorkDayID,A.Name,A.Gender,D.Id, A.Branch,E.Id,A.Locaion,R.IsActive,A.Region,A.BusinessMailID,A.MobileNumber,C.Id,A.Department
--,C.Id,A.HRPosition,A.ReportingManagerFunctional,A.ReportingManagerHRPositionFunctional
 FROM ByTarunUserMasterData A
JOIN DepartmentMasters B ON A.Department=B.Name
LEFT JOIN DesignationMasters C ON A.HRPosition=C.Name
LEFT JOIN BranchMasters D ON A.Branch=D.Name
LEFT JOIN LocationMasters E ON A.Locaion=E.Name
JOIN RegionMasters R ON A.Region=R.Name
WHERE A.BusinessMailID NOT IN(
SELECT BusinessMailID  FROM ByTarunUserMasterData GROUP BY BusinessMailID,Name HAVING COUNT(BusinessMailID)>1)


 SELECT  * FROM ByTarunUserMasterData  WHERE BusinessMailID IN ( SELECT BusinessMailID  FROM ByTarunUserMasterData GROUP BY BusinessMailID,Name HAVING COUNT(BusinessMailID)>1) ORDER BY Name


DELETE FROM UserMasterSeedDataNew
  


   SELECT *  FROM ByTarunUserMasterData GROUP BY BusinessMailID,Name HAVING COUNT(BusinessMailID)>1

--************************************07-Jul-2025
ALTER TABLE AssetInventories Add AssetStatusId [int] NULL
 GO
  
 
ALTER PROCEDURE [dbo].[SP_ReturnAssignedUserItems]
    @UserId INT,
    @ReturnItems TTUserReturnItems READONLY,
    @CreatedBy INT,
    @Message NVARCHAR(500) = 'Success' OUTPUT,
    @Status INT = 0 OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
	 
    BEGIN TRY
        BEGIN TRANSACTION;

        -- Declare variables
        DECLARE 
            @PK INT,
            @Id INT,
            @TransactionId INT,
            @ConditionId INT,
            @Remarks NVARCHAR(1028),
            @ReturnedDate DATETIME,
            @CurrentPK INT,
            @MaxPK INT,
            @AssetCount INT = 0,
            @AccessoryCount INT = 0;

        ------------------------------
        -- Process Asset Returns (Type = 1)
        ------------------------------
        IF OBJECT_ID('tempdb..#TempAssetItems') IS NOT NULL DROP TABLE #TempAssetItems;

        SELECT *, IDENTITY(INT, 1, 1) AS PK
        INTO #TempAssetItems
        FROM @ReturnItems
        WHERE Type = 1;

        SELECT @CurrentPK = MIN(PK), @MaxPK = MAX(PK) FROM #TempAssetItems;

        WHILE @CurrentPK IS NOT NULL AND @CurrentPK <= @MaxPK
        BEGIN
			PRINT 'TempAssetItems'
            SELECT 
                @Id = Id,
                @TransactionId = TransactionId,
                @ConditionId = ConditionId,
                @Remarks = Remarks,
                @ReturnedDate = ReturnedDate
            FROM #TempAssetItems
            WHERE PK = @CurrentPK;

            IF EXISTS (
                SELECT 1 
                FROM UserAssetTransactions WITH (NOLOCK)
                WHERE AssetInventoryId = @Id 
                  AND TargetUserId = @UserId 
                  AND TransactionTypeId = 1 
                  AND ParentTransactionId IS NULL
            )
            AND NOT EXISTS (
                SELECT 1 
                FROM UserAssetTransactions WITH (NOLOCK)
                WHERE AssetInventoryId = @Id 
                  AND TargetUserId = @UserId 
                  AND TransactionTypeId = 2 
                  AND ParentTransactionId = @TransactionId
            )
            BEGIN
                INSERT INTO UserAssetTransactions (
                    AssetInventoryId, TransactionTypeId, ParentTransactionId, StatusId,
                    TargetUserId, ProcessedById, TransactionTimestamp, ReturnConditionId,
                    Quantity, Remarks, CreatedBy, CreatedDate
                )
                VALUES (
                    @Id, 2, @TransactionId, 1,
                    @UserId, @CreatedBy, @ReturnedDate, @ConditionId,
                    1, @Remarks, @CreatedBy, GETDATE()
                );

                UPDATE AssetInventories
                SET 
                    IsAssigned = 0,
                    AssetStatusId = 1,
					ConditionId=@ConditionId,
                    UpdatedBy = @CreatedBy,
                    UpdatedDate = GETDATE()
                WHERE Id = @Id;

                SET @AssetCount += 1;
            END

            SET @CurrentPK += 1;
        END

        ------------------------------
        -- Process Accessory Returns (Type = 0)
        ------------------------------
        IF OBJECT_ID('tempdb..#TempAccessoryItems') IS NOT NULL DROP TABLE #TempAccessoryItems;

        SELECT *, IDENTITY(INT, 1, 1) AS PK
        INTO #TempAccessoryItems
        FROM @ReturnItems
        WHERE Type = 0;

        SELECT @CurrentPK = MIN(PK), @MaxPK = MAX(PK) FROM #TempAccessoryItems;
		
        WHILE @CurrentPK IS NOT NULL AND @CurrentPK <= @MaxPK
        BEGIN
			PRINT 'TempAssetItems'

            SELECT 
                @Id = Id,
                @TransactionId = TransactionId,
                
                @ConditionId = ConditionId,
                @Remarks = Remarks,
                @ReturnedDate = ReturnedDate
            FROM #TempAccessoryItems
            WHERE PK = @CurrentPK;

            IF EXISTS (
                SELECT 1 
                FROM UserAccessoryTransactions WITH (NOLOCK)
                WHERE AccessoryInventoryDetailId = @Id 
                  AND TargetUserId = @UserId 
                  AND TransactionTypeId = 1 
                  AND ParentTransactionId IS NULL
            )
            AND NOT EXISTS (
                SELECT 1 
                FROM UserAccessoryTransactions WITH (NOLOCK)
                WHERE AccessoryInventoryDetailId = @Id 
                  AND TargetUserId = @UserId 
                  AND TransactionTypeId = 2 
                  AND ParentTransactionId = @TransactionId
            )
            BEGIN
                INSERT INTO UserAccessoryTransactions (
                    AccessoryInventoryDetailId, TransactionTypeId, ParentTransactionId, StatusId,
                    TargetUserId, ProcessedById, TransactionTimestamp, ReturnConditionId,
                    Quantity, Remarks, CreatedBy, CreatedDate
                )
                VALUES (
                    @Id, 2, @TransactionId, 1,
                    @UserId, @CreatedBy, @ReturnedDate, @ConditionId,
                    1, @Remarks, @CreatedBy, GETDATE()
                );

                SET @AccessoryCount += 1;
            END

            SET @CurrentPK += 1;
        END

        ------------------------------
        -- Set appropriate success message
        ------------------------------
		 
        IF @AssetCount > 0 AND @AccessoryCount > 0
            SET @Message = 'Assets and accessories returned successfully.';
        ELSE IF @AssetCount > 0
            SET @Message = 'Assets returned successfully.';
        ELSE IF @AccessoryCount > 0
            SET @Message = 'Accessories returned successfully.';
        ELSE
            SET @Message = 'No new items returned. Items may already be processed or invalid.';

        --SET @Status = CASE WHEN @AssetCount > 0 OR @AccessoryCount > 0 THEN 1 ELSE 0 END;
        SET @Status = 1

        COMMIT;
    END TRY
    BEGIN CATCH
        ROLLBACK;

        SET @Message = 'Error during item return: ' + ERROR_MESSAGE();
        SET @Status = ERROR_NUMBER();
    END CATCH
END
GO
 
ALTER PROC [dbo].[SP_UserAssetAllocation]
@UserAssetTransactionId  INT = 0 OUTPUT,
@AssetInventoryId INT,
@TargetUserId  INT,
@AssignedDate DATETIME,
@IsDataCardEligible BIT,
@PreviousSerialNumber NVARCHAR(50),
@JustificationCriteriaId INT,
@AssetAgeId INT,
@Remarks NVARCHAR(1028),
@HasAcknowledgement BIT,
@CSVAccessoriesIds NVARCHAR(1028),
@CreatedBy INT,
@Message NVARCHAR(500) = 'Success' OUTPUT,
@Status INT = 0 OUTPUT
AS
BEGIN
    DECLARE @Parameters_AssetAllocation NVARCHAR(MAX), @SerialNumber NVARCHAR(128),@UserFullName NVARCHAR(128);
	SET @UserAssetTransactionId = 0;
	SET @Parameters_AssetAllocation = CONCAT(
		'@AssetInventoryId=', @AssetInventoryId,
		', @TargetUserId=', @TargetUserId,
		', @AssignedDate=', QUOTENAME(CONVERT(NVARCHAR(50), @AssignedDate, 120), ''''),
		', @IsDataCardEligible=', @IsDataCardEligible,
		', @PreviousSerialNumber=', QUOTENAME(@PreviousSerialNumber, ''''),
		', @JustificationCriteriaId=', @JustificationCriteriaId,
		', @AssetAgeId=', @AssetAgeId,
		', @Remarks=', QUOTENAME(@Remarks, ''''),
		', @HasAcknowledgement=', @HasAcknowledgement,
		', @CSVAccessoriesIds=', QUOTENAME(@CSVAccessoriesIds, ''''),
		', @CreatedBy=', @CreatedBy
	);

	-- Execute logging procedure
	EXEC LogProcedureExecution @ProcedureName = 'SP_UserAssetAllocation',  @Parameters = @Parameters_AssetAllocation;
    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM AssetInventories WHERE Id = @AssetInventoryId AND IsAssigned = 0)
        BEGIN
			SELECT @UserAssetTransactionId=Id FROM UserAssetTransactions WHERE TargetUserId=@TargetUserId AND AssetInventoryId=@AssetInventoryId AND IsActive=1
            SET @Message = 'Selected asset is either already assigned or does not exist';
            SET @Status = 0;
			
            ROLLBACK TRANSACTION;
            RETURN;
        END
		 IF EXISTS (SELECT 1 FROM UserAssetTransactions WHERE TargetUserId=@TargetUserId AND AssetInventoryId=@AssetInventoryId AND IsActive=1)
        BEGIN
            SET @Message = 'This asset is already allocated to the selected user.';
            SET @Status = 0;
            ROLLBACK TRANSACTION;
            RETURN;
        END
		-- Insert allocation record
        INSERT INTO UserAssetTransactions(AssetInventoryId, TransactionTypeId, StatusId, ProcessedById, TargetUserId, TransactionTimestamp, IsDataCardEligible, PreviousSerialNumber, JustificationCriteriaId, AssetAgeId, Remarks, HasAcknowledgement, IsActive, CreatedBy, CreatedDate)
        VALUES(@AssetInventoryId, 1, 1, @CreatedBy, @TargetUserId, @AssignedDate, @IsDataCardEligible, @PreviousSerialNumber, @JustificationCriteriaId, @AssetAgeId, @Remarks, @HasAcknowledgement, 1, @CreatedBy, GETDATE());
		
		-- Update asset as assigned
        UPDATE AssetInventories SET IsAssigned = 1, ConditionId = 1, AssetStatusId=2 WHERE Id = @AssetInventoryId;
        SELECT @UserAssetTransactionId = SCOPE_IDENTITY();
		
		 -- Insert asset acknowledgement if required
		IF @HasAcknowledgement=1
		EXEC SP_InsertAssetAcknowledgement @UserAssetTransactionId,@AssetInventoryId,@TargetUserId,@CreatedBy

		-- Allocate accessories (if any)
        EXEC [dbo].[SP_UserAccessoryAllocationBackup] @CSVAccessoriesIds, @UserAssetTransactionId, @TargetUserId, @AssignedDate, @Remarks, @CreatedBy;
		
		
		
		-- Fetch asset serial number and user name for confirmation
        SELECT @SerialNumber = SerialNumber 
        FROM V_AssetInventories 
        WHERE Id = @AssetInventoryId;

        SELECT @UserFullName = CONCAT(FirstName, ' ', LastName,' [',EmployeeCode,']') 
        FROM V_AspNetUsers 
        WHERE Id = @TargetUserId;

        -- Finalize transaction
        COMMIT TRANSACTION;

        -- Set output status and a meaningful success message
        SET @Status = 1;
        SET @Message = CONCAT('Asset [', @SerialNumber, '] has been successfully allocated to ', @UserFullName, '.');

    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        SET @Message = ERROR_MESSAGE();
        SET @Status = 0;
    END CATCH
END

GO

 
 
 
 
ALTER VIEW [dbo].[V_AssetInventories]
AS
WITH UserCTE AS (
    SELECT 
		UAT.Id UserAssetTransactionId, 
        UAT.AssetInventoryId, 
        UAT.TargetUserId,
        UAT.TransactionTypeId,
        UAT.TransactionTimestamp,
        UAT.ReturnConditionId,
		UAT.ProcessedById,
		UAT.HasAcknowledgement,
        ROW_NUMBER() OVER (PARTITION BY UAT.AssetInventoryId, UAT.TransactionTypeId ORDER BY UAT.Id DESC) AS RowNum
    FROM UserAssetTransactions UAT
    WHERE UAT.TransactionTypeId IN (1, 2) -- Fetching both statuses in one go
)
SELECT 
    AI.Id, AI.SystemCode, AI.SAPCode, AI.AdminAssetCode, AI.DepartmentAssetCode, AI.SerialNumber, 
    AI.Quantity, AI.PurchaseDate, AI.OriginalValue, AI.Warranty, AI.OASCode, AI.OASFile, 
    AI.IsAssigned,

    -- Current Assigned User Details
    --LU.TargetUserId AS LastUserId, 
    --ULU.WorkdayId, ULU.EmployeeCode, ULU.FirstName + ' ' + ULU.LastName AS LastAssignedUser,
    --ULU.UserName AS Email,ULU.DesignationId ,DESIM.Name AS HRPosition, ULU.PhoneNumber AS ContactNumber,
    --LU.TransactionTimestamp AS AllocatedDate,LU.UserAssetTransactionId,LU.HasAcknowledgement,PU.ReturnConditionId,

	LU.TargetUserId AS LastUserId,
	CASE WHEN AI.IsAssigned=1 THEN ULU.WorkdayId ELSE NULL END AS WorkdayId,
	CASE WHEN AI.IsAssigned=1 THEN ULU.EmployeeCode ELSE NULL END AS EmployeeCode,
	CASE WHEN AI.IsAssigned=1 THEN ULU.FirstName + ' ' + ULU.LastName ELSE NULL END AS LastAssignedUser,
	CASE WHEN AI.IsAssigned=1 THEN ULU.UserName ELSE NULL END AS Email,
	CASE WHEN AI.IsAssigned=1 THEN ULU.DesignationId ELSE NULL END AS DesignationId,
	CASE WHEN AI.IsAssigned=1 THEN DESIM.Name ELSE NULL END AS HRPosition,
	CASE WHEN AI.IsAssigned=1 THEN ULU.PhoneNumber ELSE NULL END AS ContactNumber,
	CASE WHEN AI.IsAssigned=1 THEN LU.TransactionTimestamp ELSE NULL END AS AllocatedDate,
	CASE WHEN AI.IsAssigned=1 THEN LU.UserAssetTransactionId ELSE NULL END AS UserAssetTransactionId,
	CASE WHEN AI.IsAssigned=1 THEN LU.HasAcknowledgement ELSE NULL END AS HasAcknowledgement,
	CASE WHEN AI.IsAssigned=1 THEN PU.ReturnConditionId ELSE NULL END AS ReturnConditionId,
    -- Previously Assigned User Details
    PU.TargetUserId AS PreviouslyUserId, 
	 
    CONCAT(LLU.FirstName + ' ' + LLU.LastName, ' (',LLU.EmployeeCode,')') AS PreviouslyUser,
	PU.TransactionTimestamp ReturnedDate,PU.ProcessedById ReturnedToUserId, COALESCE(RU.FirstName + ' ' + RU.LastName, '') AS ReturnedToUser,
    -- Asset Details
    AI.AssetId, AM.Name AS Asset, AM.TypeId, TM.Name AS AssetType, 
    AM.CategoryId, CM.Name AS AssetCategory, AI.BrandId, BM.Name AS Brand, 
    AI.ModelId, MM.Model, AI.BranchId, BRM.Name AS Branch, 

	CASE WHEN AI.IsAssigned=1 THEN LULM.Id ELSE AI.LocationId END AS LocationId,
	CASE WHEN AI.IsAssigned=1 THEN LULM.Name ELSE LM.Name END AS Location,



	--AI.LocationId, LM.Name AS Location,



	AI.RegionId,RM.Name Region,
	AI.OwnershipId,OWNM.Name Ownership,OWNM.Code OwnershipCode,
	AI.WarehouseId,WM.Name Warehouse,WM.Code,WM.FixSpace,WM.PlantCode,
	AI.VendorId,VM.Name Vendor,VM.SAPCode VendorSAPCode,
	
	
	
	
	AI.DepartmentId, DM.Name AS Department, 
    AI.OrganizationId, OM.Name AS Organization, 

    -- Other Asset Info
    AI.Remark, AI.Remark0, 
	AI.ConditionId, CNDM.Name AS AssetCondition, 
	AI.AssetStatusId,SC.StatusName AssetStatus,
    AI.StatusId, SM.Name AS Status,  
	-- AssetConfigurations
    AC.Id AssetConfigurationId,AC.ProcessorId,CDProcessor.Name Processor, AC.RAMId, CDRam.Name RAM,  AC.StorageId, CDStorage.Name Storage,
    AC.HasDataCard, AC.HasLaptopBag, AC.HasMouse, AC.HasMonitor, AC.HasKeyboard, AC.HasCharger, AC.HasUPS,

	AI.IsActive, 
    AI.DisplayOrder, AI.CreatedBy, AI.CreatedDate, AI.UpdatedBy, 
    AI.UpdatedDate, AI.IsDeleted, AI.DeletedBy, AI.DeletedDate

	FROM AssetInventories AI
	LEFT JOIN AssetMasters AM ON AI.AssetId = AM.Id AND AM.IsDeleted = 0 AND AM.IsActive = 1
	LEFT JOIN TypeMasters TM ON AM.TypeId = TM.Id AND TM.IsDeleted = 0 AND TM.IsActive = 1
	LEFT JOIN CategoryMasters CM ON AM.CategoryId = CM.Id AND CM.IsDeleted = 0 AND CM.IsActive = 1
	LEFT JOIN BrandMasters BM ON AI.BrandId = BM.Id AND BM.IsDeleted = 0 AND BM.IsActive = 1
	LEFT JOIN ModelMasters MM ON AI.ModelId = MM.Id AND MM.IsDeleted = 0 AND MM.IsActive = 1
	LEFT JOIN BranchMasters BRM ON AI.BranchId = BRM.Id AND BRM.IsDeleted = 0 AND BRM.IsActive = 1
	LEFT JOIN LocationMasters LM ON AI.LocationId = LM.Id AND LM.IsDeleted = 0 AND LM.IsActive = 1
	LEFT JOIN DepartmentMasters DM ON AI.DepartmentId = DM.Id AND DM.IsDeleted = 0 AND DM.IsActive = 1
	LEFT JOIN OrganizationMasters OM ON AI.OrganizationId = OM.Id AND OM.IsDeleted = 0 AND OM.IsActive = 1
	LEFT JOIN StatusMasters SM ON AI.StatusId = SM.Id AND SM.IsDeleted = 0 AND SM.IsActive = 1
	LEFT JOIN StatusMasters SAC ON AI.ConditionId = SAC.Id AND SAC.IsDeleted = 0 AND SAC.IsActive = 1
	LEFT JOIN ConditionMasters CNDM ON AI.ConditionId = CNDM.Id AND CNDM.IsDeleted = 0 AND CNDM.IsActive = 1
	LEFT JOIN AssetStatus SC ON SC.Id=AI.AssetStatusId
	LEFT JOIN AssetConfigurations AC ON AI.Id = AC.AssetInventoryId
	LEFT JOIN V_HardwareSpecifications CDProcessor ON CDProcessor.Id = AC.ProcessorId
	LEFT JOIN V_HardwareSpecifications CDRam ON CDRam.Id = AC.RAMId
	LEFT JOIN V_HardwareSpecifications CDStorage ON CDStorage.Id = AC.StorageId

	LEFT JOIN RegionMasters RM ON RM.Id = AI.RegionId
	LEFT JOIN OwnershipMasters OWNM ON OWNM.Id = AI.OwnershipId
	LEFT JOIN WareHouseMasters WM ON WM.Id = AI.WarehouseId
	LEFT JOIN VendorMasters VM ON VM.Id = AI.VendorId



 


	-- Join with UserCTE for Last Assigned User (StatusId = 9)
	LEFT JOIN UserCTE LU ON AI.Id = LU.AssetInventoryId AND LU.TransactionTypeId = 1 AND LU.RowNum = 1
	LEFT JOIN AspNetUsers ULU ON LU.TargetUserId = ULU.Id AND ULU.IsActive = 1
	LEFT JOIN DesignationMasters DESIM ON DESIM.Id=ULU.DesignationId
	LEFT JOIN LocationMasters LULM ON LULM.Id=ULU.LocationId

	-- Join with UserCTE for Previously Assigned User (StatusId = 10)
	LEFT JOIN UserCTE PU ON AI.Id = PU.AssetInventoryId AND PU.TransactionTypeId = 2 AND PU.RowNum = 1
	LEFT JOIN AspNetUsers LLU ON PU.TargetUserId = LLU.Id 

	LEFT JOIN AspNetUsers RU ON PU.ProcessedById = RU.Id
 --WHERE AI.SerialNumber='sdf3434'

GO


