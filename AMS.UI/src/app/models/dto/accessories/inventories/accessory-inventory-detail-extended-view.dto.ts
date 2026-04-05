export interface AccessoryInventoryDetailExtendedView {
    id?: number;
    accessoryId?: number;
    accessory?: string;
    brandId?: number;
    brand?: string;
    modelId?: number;
    model?: string;
    description?: string;
    serialNumber?: string;
    hsnsacCode?: string;
    totalQuantity?: number;
    usedQuantity?: number;
    disposedQuantity?: number;
    unit?: string;
    price?: number;
    headerId?: number;
    vendorId?: number;
    vendorName?: string;
    sapCode?: string;
    contactPerson?: string;
    contactNumber?: string;
    invoiceNumber?: string;
    invoiceDate?: string; // use `Date` if you parse it as a Date object
    docPath?: string;
    remark?: string;
    headerIsActive?: boolean;
    departmentId?: number;
    departmentName?: string;
    organizationId?: number;
    organization?: string;
    headerDisplayOrder?: number;
    headerCreatedBy?: number;
    remark0?: string;
    statusId?: number;
    status?: string;
    isActive?: boolean;
    displayOrder?: number;
    createdBy?: number;
    createdDate?: string; // or Date
    updatedBy?: number;
    updatedDate?: string; // or Date
    isDeleted?: boolean;
    deletedBy?: number;


}
