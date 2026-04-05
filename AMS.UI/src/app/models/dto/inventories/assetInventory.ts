export interface AssetInventory {
  id: number;
  systemCode: string;
  sapCode: string;
  adminAssetCode: string;
  departmentAssetCode: string;
  serialNo: string;
  quantity: number;
  purchaseDate: Date;
  originalValue: number;
  warranty: number;
  oasCode: string;
  oasFile: string;
  isAssigned: boolean;
  lastAssignedToUserId?: number;
  workdayId: string;
  employeeCode: string;
  lastAssignedUser: string;
  assetId: number;
  asset: string;
  typeId: number;
  assetType: string;
  categoryId: number;
  assetCategory: string;
  brandId: number;
  brand: string;
  modelId: number;
  model: string;
  branchId: number;
  branch: string;
  locationId: number;
  location: string;
  departmentId: number;
  department: string;
  organizationId: number;
  organization: string;
  remark: string;
  remark0: string;
  conditionId?: number; // Nullable
  ownershipId?: number; // Nullable
  statusId: number;
  status: string;
  isActive: boolean;
  displayOrder: number;
  createdBy: number;
  createdDate: Date;
  updatedBy?: number; // Nullable
  updatedDate?: Date; // Nullable

}
