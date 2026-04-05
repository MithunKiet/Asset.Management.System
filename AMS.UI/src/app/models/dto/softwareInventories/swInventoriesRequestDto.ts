export class SoftwareInventoriesRequestDto {
  id: number;
  softwareModelId: number;
  softwareStatus?: number;
  softwareName: number;
  version: string;
  systemCode?: string;
  sapCode?: string;
  adminAssetCode?: string;
  departmentAssetCode?: string;
  licenceNumber?: string;
  quantity?: number;
  purchaseDate?: Date;
  invoiceDate?: Date;
  vendorId?: number = 0;
  licenceType?: string;
  licenceTypeId?: number;
  fromDate?: Date;
  toDate?: Date;
  renewalDate?: Date;
  cost?: number;
  originalValue?: number;
  invoiceNumber?: string;
  docPath?: string;
  isAssigned: boolean = false;
  departmentId?: number;
  organizationId?: number;
  remark?: string;
  aboutSoftware?: string;
  statusId: number = 1;
  isActive: boolean = true;
  displayOrder: number = 0;
  createdBy?: number;
  createdDate: Date = new Date();
  updatedBy?: number;
  updatedDate?: Date;
  isDeleted: boolean = false;
  deletedBy?: number;
  deletedDate?: Date;
  vendorName?: string;
  licenseKey?: string;
  oasCode?: string;
  softwareCode?: string;
  softwareTypeId: number;
  fileImport?: File | null;
  softwareLicenseDataDto: SoftwareLicenseDataDto[] = [];


  constructor(data?: Partial<SoftwareInventoriesRequestDto>) {
    if (data) {
      Object.assign(this, data);
    }
  }
}


export class SoftwareLicenseDataDto {
  id: number;
  softwareModelId?: number;
  licensekey?: string;
}
