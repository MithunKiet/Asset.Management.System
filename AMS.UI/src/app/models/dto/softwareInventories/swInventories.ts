import { SoftwareLicenseDataDto } from "./swInventoriesRequestDto";

export interface SoftwareInventories{
    id: number;
    softwareModelId:number; 
    softwareName:number; 
    version:string;
    serialNumber:string;
    softwarename:string;
    systemCode?: string;
    sapCode?: string;
    adminAssetCode?: string;
    departmentAssetCode?: string;
    licenceNumber?: string;
    quantity?: number;
    purchaseDate?: Date;
    invoiceDate?: Date;
    allocatedDate?: Date;
    vendorId?: number;
    licenceType?: string;
    fromDate?: Date;
    toDate?: Date;
    renewalDate?: Date;
    cost?: number;
    invoicenumber?: string;
    invoiceNumber?: string;
    oasCode?: string;
    docPath?: string;
    
    isAssigned: boolean;
    departmentId?: number;
    organizationId?: number;
    remark?: string;
    aboutSoftware?: string;
    statusId: number;
    isActive: boolean;
    
    displayOrder: number;
    createdBy?: number;
    createdDate: Date;
    updatedBy?: number;
    updatedDate?: Date;
  
    isDeleted: boolean;
    deletedBy?: number;
    deletedDate?: Date;

    // latter added

    licenceId?:number;
    licenceInventoryId?:number;
    totalQuantity?:number;
    allocatedCount?:number;
    availableLicences?:number;
    licensekey?:string;
    softwareTypeId : number;
    softwareLicenseDataDto:SoftwareLicenseDataDto[];
 }