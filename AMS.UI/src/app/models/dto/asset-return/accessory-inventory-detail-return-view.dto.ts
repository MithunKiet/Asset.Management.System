export interface AccessoryInventoryDetailReturnView {
    requestId?: string;
    transactionId: number;
    id: number;
    assetInventoryId: number;
    selected: boolean|false;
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
    unit?: string;
    price?: number;
    statusId?: number;
    status?: string;
    assignedDate?: string;
    returnDate?: string;

    assignedByUserId?: string;
    workdayId?: string;
    employeeCode?: string;
    assignedByUser?: string;
    isActive?: boolean;
    remarks?: string;
    isDamage?: boolean;

}
