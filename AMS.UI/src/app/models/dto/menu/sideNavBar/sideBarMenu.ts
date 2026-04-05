export interface MenuItem {
    id:string;
    title: string;
    icon: string;
    routerLink?: string;
    subItems?: MenuItem[];
  }

  export interface RollMenuMappingDto {
    id: number;
    title: string;
    routerLink: string;
    icon: string;
    IsActive:boolean;
    DisplayOrder : number;
    CreatedDate: Date;
    subItems: RollSubMenuMappingDto[];
  }

  export interface RollSubMenuMappingDto {
    subMenuId: number;
    title: string;
    routerLink: string;
    icon: string;
    IsActive:boolean;
    DisplayOrder : number;
    CreatedDate: Date;
     
  }
