
export interface IPurchaseOrder {
  id: number;
  purchaseOrderDate: string; // ISO date string
  vendorId: number;
  shippingAddress?: string;
  purchaseOrderNumber?: number;
  reference0?: string;
  reference1?: string;
  remark?: string;
  orderType?: number;
  oasCode?: string;
  oasFile?: string;
  departmentId?: number;
  billingAddress?: string;
  departmentName?:string;
  vendorName?:string;
  orderTypeName?:string;

  purchaseOrderDetailsDtos?: IPurchaseOrderDetails[];
  purchaseOrderTermAndConditionsDtos?: IPurchaseOrderTermAndConditions[];
  scopeOfWorkDtos?:IScopeOfWorkDto[];
orderPurchaseCode?: string;
  isActive: boolean;
  displayOrder: number;
  createdBy?: number;
  createdDate: string;
  updatedBy?: number;
  updatedDate?: string;
  isDeleted: boolean;
  deletedBy?: number;
  deletedDate?: string;
}

export interface IPurchaseOrderDetails {
  id: number;
  purchaseOrderId: number;
  assetOrAccessoryId: number;
  description0?: string;
  description1?: string;
  unitPrice?: number;
  quantity?: number;
  isActive: boolean;
  displayOrder: number;
  createdBy?: number;
  createdDate: string;
  updatedBy?: number;
  updatedDate?: string;
  isDeleted: boolean;
  deletedBy?: number;
  deletedDate?: string;
}

export interface IPurchaseOrderTermAndConditions {
  id: number;
  purchaseOrderId: number;
  descriptions: string;
  isActive: boolean;
  displayOrder: number;
  createdBy?: number;
  createdDate: string;
  updatedBy?: number;
  updatedDate?: string;
  isDeleted: boolean;
  deletedBy?: number;
  deletedDate?: string;
}

export interface IScopeOfWorkDto {
  id?: number;
  purchaseOrderId?: number;
  scopeOfWork: string;
  isActive?: boolean;
  displayOrder?: number;
  createdBy?: number;
  createdDate?: string;
  updatedBy?: number;
  updatedDate?: string;
  isDeleted?: boolean;
  deletedBy?: number;
  deletedDate?: string;
}



