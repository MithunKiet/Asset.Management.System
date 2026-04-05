export class UsersRequestDto {
  // 1. Identifiers
  id: number | undefined | null = 0;
  workdayId: string;
  employeeCode: string;

  // 2. Basic Info
  firstName: string;
  lastName: string;
  gender?: string | null = 'Male';

  // 3. Contact Info
  personalPhoneNumber?: string | null;
  personalEmail?: string | null;

  // 4. Employment Details
  doj: Date | null;
  newExternalPosition?: number | null = 1;
  positionType?: number | null = 1;
  payRoleType?: number | null = 1;
  previouslyHeldBy: number | null = 0;

  // 5. Organizational Hierarchy
  regionId: number | null = 0;
  branchId: number | null = 0;
  divisionId?: number | null = 0;
  departmentId: number | null = 0;
  designationId: number | null = 0;
  reportingUserId: number | null = 0;
  reportingManager: string;
  locationId: number | null = 0;
  warehouseId: number | null = 0;

  // 6. Access Control
  grouping: number[] = [];
  applicationUserRole?: string | null = 'BasicUser';
  licenseTypeId?: number | null = 0;

  // 7. Constructor
  constructor(init?: Partial<UsersRequestDto>) {
    Object.assign(this, init);
  }
}
