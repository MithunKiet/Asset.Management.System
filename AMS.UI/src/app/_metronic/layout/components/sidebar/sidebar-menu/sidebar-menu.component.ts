
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { MenuItem } from 'src/app/models/dto/menu/sideNavBar/sideBarMenu';

import { AuthService } from 'src/app/modules/auth';
import { MenuService } from 'src/app/services/menu/menu.service';

@Component({
  selector: 'app-sidebar-menu',
  templateUrl: './sidebar-menu.component.html',
  styleUrls: ['./sidebar-menu.component.scss']
})

export class SidebarMenuComponent implements OnInit {
  public decodedToken: DecodedToken | null = null;
  activeMenus: { [key: string]: boolean } = {};
  menuItems: MenuItem[] = [];


  constructor(private _authService: AuthService, private _menuService: MenuService, private cdr: ChangeDetectorRef) { }


  hasRequiredRole(): boolean {
    const requiredRoles = ['systemadministrator','superadmin','admin','departmenthead','protecteduser','viewer','basicuser','blm','rlm','cfa'];
    
    return this.decodedToken?.roles?.some(r => requiredRoles.includes(r.toLowerCase())) ?? false;
  }

  ngOnInit(): void {
    var token = this._authService.getToken() || ''; // Use || for a default value
    this.decodedToken = this._authService.getDecodecToken(token);
    console.log(this.decodedToken);
    this._menuService.getAuthorizedMenus().subscribe({
      next: (response) => {
        console.log(response);
        this.menuItems = response.data;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching Menu:', err);
      }
    });

    console.log('Decoded Token:', this.decodedToken);
  }
}



// Interface for Decoded Token
export interface DecodedToken {
  nameid: string;
  unique_name: string;
  organizationid: string;
  divisionid: string;
  departmentid: string;
  regionid: string;
  branchid: string;
  roleId: string;
  role?: string | string[];
  roles: string[];
  nbf: number;
  exp: number;
  iat: number;
  iss: string;
  aud: string;
}

