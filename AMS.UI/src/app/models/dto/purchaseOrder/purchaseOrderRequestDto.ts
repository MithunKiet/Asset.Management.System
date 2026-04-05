
export class PurchaseOrderReqDto {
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
  departmentId?: number;
  billingAddress?: string;
  departmentName?:string;
  vendorName?:string;
  orderTypeName?:string;
  ckeditorContent?: string;
  reqstatus?: number;
  OrderPurchaseCode?: string;
  orderPurchaseCode?: string;
  isdraf?: number;
  isHeader?: number;
  isFooter?: number;
  amount?: string;
  status?: string;


  
    purchaseOrderDetailsDtos: PurchaseOrderDetailsDto[] = [];
    purchaseOrderTermAndConditionsDtos: PurchaseOrderTermAndConditionsDto[] = [];
    scopeOfWorkDtos:ScopeOfWorkDto[] = [];
  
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

  export class PurchaseOrderDetailsDto {
    id?: number;
    purchaseOrderId?: number;
    assetOrAccessory?: string;
    description0?: string;
    description1?: string;
    unitPrice?: number;
    quantity?: number;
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

  export class PurchaseOrderTermAndConditionsDto {
    id?: number;
    purchaseOrderId?: number;
    descriptions: string;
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

  export class ScopeOfWorkDto {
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

 
  
  
  