namespace AMS.Service.Repository.AssetVerification
{
    internal static class VerificationQueries
    {
        internal const string GetVerificationUsers = @"
        SELECT
            A.UserId AS UserId,
            B.OfficialEmail AS OfficialEmail,
            A.Name AS Role,
            B.DepartmentId AS DepartmentId,
            B.LocationId AS LocationId,
            B.BranchId AS BranchId
        FROM V_AspNetUserRoles A
        INNER JOIN AspNetUsers B ON A.UserId = B.Id
        WHERE A.Name IN @RoleNames
          AND B.OrganizationId = @OrganizationId
          AND B.IsActive = 1
          AND B.IsDeleted = 0;";
    }
}
