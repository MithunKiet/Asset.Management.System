export interface SubMenu {
    id: number;
    subMenuName: string;
    subMenuRoute: string;
  }
  
  export interface Menu {
    id: number;
    name: string;
    route: string;
    icon: string;
    subMenus: SubMenu[];
  }
  