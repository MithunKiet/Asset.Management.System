export interface MenuItem {
    id:string;
    title: string;
    icon: string;
    routerLink?: string;
    subMenus?: MenuItem[];
  }

  export interface MenuMapping {
    id: number;
    title: string;
    routerLink: string;
    icon: string;
    isActive:boolean;
    displayOrder : number;
    createdDate: Date;
    subMenus: RollSubMenuMapping[];

    // For saving
    roleId: number;
    departmentId: number;
    organizationId: number;
    isParentMenu: boolean;
  }

  export interface RollSubMenuMapping {
    id: number;
    title: string;
    routerLink: string;
    icon: string;
    isActive:boolean;
    displayOrder : number;
    createdDate: Date;

    // For saving
    roleId: number;
    departmentId: number;
    organizationId: number;
    isParentMenu: boolean;
     
  }

  export interface RoleMenuMappingDto {
  menuId: number;
  isParentMenu: boolean;
  roleId: number;
  departmentId: number;
  organizationId: number;
  isActive: boolean;
}