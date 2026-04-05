export interface IUsers {
  // Basic Information
  id: number;
  workdayId: string;
  employeeCode: string;
  userName: string;
  firstName: string;
  lastName: string;
  fullName: string | null;
  gender?: string | null;

  // Contact Details
  personalPhoneNumber?: string | null;
  personalEmail?: string | null;

  // Profile & Employment Info
  profilePicture?: string | null;
  grade?: string | null;
  newExternalPosition?: number | null;
  doj: Date;

  // Organizational Info
  organizationId?: number | null;
  organizationName: string | null;

  regionId: number;
  regionName: string | null;
  warehouseId: number;
  branchId: number;
  branchName: string | null;

  divisionId?: number | null;

  departmentId: number;
  departmentName: string | null;

  designationId: number | null;
  designationName: string | null;

  locationId: number;
  locationName: string | null;

  // Reporting Info
  reportingUserId: number;
  reportingUserName: string | null;
  reportingManager: string;
  previouslyHeldBy?: number;

  // Access & Roles
  userType?: number | null;
  userTypeName: string | null;
  applicationUserRole?: string | 'BasicUser';

  licenseTypeId: number;
  roles: any;
  userGroups: any[];
  positionType?: number | null;
  payRoleType?: number | null;
}
