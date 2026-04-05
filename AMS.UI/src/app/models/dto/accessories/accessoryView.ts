export class AccessoryView {
    id: number;
    name: string;
    code: string;
    mappingId: number;
    organizationId: number;
    departmentId: number;
    isRequestable: boolean;
    isActive: boolean;
    displayOrder: number;
    createdBy?: number;
    createdDate: Date;
    updatedBy?: number;
    updatedDate?: Date;
    isDeleted: boolean;
    deletedBy?: number;
    deletedDate?: Date;

    constructor(init?: Partial<AccessoryView>) {
        Object.assign(this, init);
    }
  
  
  }
  