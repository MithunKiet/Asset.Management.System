export interface IDatacard {
    id: number;
    name: string;
    code: string;
    typeId: number;
    type: string;
    categoryId: number;
    categoryCode: string | null;
    categoryName: string;
    organizationId: number;
    departmentId: number;
    departmentCode: string | null;
    departmentName: string | null;
    isActive: boolean;
    displayOrder: number;
    createdDate: string; // ISO date string
    assetCategoryId:number;
    
  }
  