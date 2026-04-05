import { Component, Input } from '@angular/core';

import { environment } from 'src/environments/environment';

@Component({
  selector: 'app-asset-allocation-summary',
  templateUrl: './asset-allocation-summary.component.html',
  styleUrl: './asset-allocation-summary.component.scss'
})
export class AssetAllocationSummaryComponent {

  @Input() organization: any;
  //#region 🔹 Properties
  public department: string | null = null;
  private readonly authLocalStorageToken: string =
    `${environment.appVersion}-${environment.USERDATA_KEY}`;
  //#endregion

  //#region 🔹 Lifecycle
  constructor() {this.initializeUserRole(); }

  ngOnInit(): void {
    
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
      this.organization = decodedToken?.organization ?? null;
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
  printPage(): void {
   
    window.print();
  }
  //#endregion
}
