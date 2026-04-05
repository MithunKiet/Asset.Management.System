import { AccessoryInventoryDetailView } from "./accessory-inventory-detail-view.dto";

export interface AccessoryInventoryHeaderView {
    id: number;
    vendorId?: number;
    vendorName?: string;
    sapCode?: string;
    contactPerson?: string;
    contactNumber?: string;
    invoiceNumber?: string;
    invoiceDate: string; // ISO date string
    docPath?: string;
    remark?: string;
    isActive?: boolean;
    departmentId?: number;
    departmentName?: string;
    organizationId?: number;
    organization?: string;
    displayOrder?: number;
    createdBy?: number;
    createdDate?: string;
    updatedBy?: number;
    updatedDate?: string;
    isDeleted: boolean;
    deletedBy?: number;
    deletedDate?: string;
    accessoryInventoryDetails: AccessoryInventoryDetailView[];
}
