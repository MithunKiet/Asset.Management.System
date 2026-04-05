export interface IPurchaseOrderTypes {
    id: number;
    name?: string;
    code?: string;
    isActive: boolean;
    displayOrder: number;
    createdBy?: number;
    createdDate: Date;
    updatedBy?: number;
    updatedDate?: Date;
    isDeleted: boolean;
    deletedBy?: number;
    deletedDate?: Date;
  }