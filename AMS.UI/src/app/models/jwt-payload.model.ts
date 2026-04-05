export interface JwtPayload {
  nameid: number;                  // from nameid
  unique_name?: string;           // from unique_name
  organizationd?: number;
  organization?: string;
  departmentId?: number;
  department?: string;
  regionId?: number;
  warehouseId?: number;
  warehouseRegionId?: number;
  branchId?: number;
  roleId?: number;
  role?: string;
  nbf?: number;                // Not Before (epoch seconds)
  exp?: number;                // Expiry
  iat?: number;                // Issued At
  iss?: string;
  aud?: string;
}

