import { Component, Input, OnInit } from '@angular/core';

import {
  AllCommunityModule, ModuleRegistry, RowSelectionModule
} from 'ag-grid-community';

import { environment } from 'src/environments/environment';

ModuleRegistry.registerModules([RowSelectionModule, AllCommunityModule]);

@Component({
  selector: 'app-manage-assets',
  templateUrl: './manage-assets.component.html',
  styleUrl: './manage-assets.component.scss'
})
export class ManageAssetsComponent implements OnInit {

  @Input() userRole: any;
  //#region 🔹 Properties
  public department: string | null = null;
  private readonly authLocalStorageToken: string =
    `${environment.appVersion}-${environment.USERDATA_KEY}`;
  //#endregion

  //#region 🔹 Lifecycle
  constructor() { }

  ngOnInit(): void {
    this.initializeUserRole();
  }
  //#endregion

  //#region 🔹 Private Methods
  private initializeUserRole(): void {
    const storedAuth = localStorage.getItem(this.authLocalStorageToken);
    if (!storedAuth) {
      return;
    }

    try {
      const parsedAuth = JSON.parse(storedAuth);
      const decodedToken = this.decodeJwtToken(parsedAuth?.authToken);
      this.userRole = decodedToken?.role ?? null;
      this.department = decodedToken?.department ?? null;
    } catch (error) {
      console.error('[ManageAssetsComponent] Failed to parse stored auth:', error);
    }
  }

  private decodeJwtToken(token: string): any | null {
    try {
      const payload = token.split('.')[1];
      const decodedPayload = atob(payload);
      return JSON.parse(decodedPayload);
    } catch (error) {
      console.error('[ManageAssetsComponent] Invalid JWT token format:', error);
      return null;
    }
  }
  //#endregion
}