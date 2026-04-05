export interface AccessoryInventoryDetailView {
    id: number;
    accessoryInventoryHeaderId?: number;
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
    remark0?: string;
    statusId?: number;
    status?: string;
    assignedDate?: string;
    assignedByUserId?: string;
    workdayId?: string;
    employeeCode?: string;
    assignedByUser?: string;
    isActive?: boolean;
    displayOrder?: number;
    createdBy?: number;
    createdDate?: string; // ISO string from API
    updatedBy?: number;
    updatedDate?: string;
    isDeleted?: boolean;
    deletedBy?: number;
    deletedDate?: string;
}
