-- Create table type for Location IDs if not exists
IF NOT EXISTS (SELECT * FROM sys.types WHERE name = 'LocationIdTable')
BEGIN
    CREATE TYPE [dbo].[LocationIdTable] AS TABLE(
        [LocationId] [int] NULL
    )
END
GO

-- Create BCM Location Mapping Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[BCMLocationMapping]'))
BEGIN
    CREATE TABLE [dbo].[BCMLocationMapping](
        [Id] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [UserId] [int] NOT NULL,
        [LocationId] [int] NOT NULL,
        [CreatedDate] [datetime] NOT NULL DEFAULT GETDATE()
    )
END
GO

-- Create or Alter SP for Get
CREATE OR ALTER PROCEDURE [dbo].[SP_GetBCMLocationByUserMapping]
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        L.Id,
        L.Name,
        B.Id AS BranchId,
        B.Name AS Branch,
        L.Code,
        S.Id AS StateId,
        S.Name AS State,
        L.IsActive,
        CAST(CASE WHEN M.LocationId IS NOT NULL THEN 1 ELSE 0 END AS BIT) AS IsMapped
    FROM 
        dbo.LocationMasters L
    LEFT JOIN 
        dbo.BranchMasters B ON L.BranchId = B.Id
    LEFT JOIN 
        dbo.StateMasters S ON B.StateId = S.Id
    LEFT JOIN 
        dbo.BCMLocationMapping M ON L.Id = M.LocationId AND M.UserId = @UserId
    WHERE 
        L.IsDeleted = 0 AND L.IsActive = 1
    ORDER BY 
        L.Name;
END
GO

-- Create or Alter SP for Save
CREATE OR ALTER PROCEDURE [dbo].[SP_SaveBCMLocationByUserMapping]
    @UserId INT,
    @LocationIds dbo.LocationIdTable READONLY,
    @IsSuccess BIT OUTPUT,
    @Message NVARCHAR(200) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        -- Remove existing mappings
        DELETE FROM dbo.BCMLocationMapping WHERE UserId = @UserId;

        -- Insert new mappings
        INSERT INTO dbo.BCMLocationMapping (UserId, LocationId)
        SELECT @UserId, LocationId FROM @LocationIds;

        SET @IsSuccess = 1;
        SET @Message = 'BCM Location Mapping saved successfully';

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        SET @IsSuccess = 0;
        SET @Message = ERROR_MESSAGE();
    END CATCH
END
GO
