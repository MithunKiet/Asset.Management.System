import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { AssetVerificationComponent } from './asset-verification.component';
import { BcmAssetVerificationComponent } from './bcm-asset-verification/bcm-asset-verification.component';
import { BmAssetVerificationComponent } from './bm-asset-verification/bm-asset-verification.component';
import { SuperAdminAssetVerificationComponent } from './super-admin-asset-verification/super-admin-asset-verification.component';
 
@NgModule({
  declarations: [AssetVerificationComponent],
  imports: [
    CommonModule,
    FormsModule,
    RouterModule.forChild([
      {
        path: '',
        component: AssetVerificationComponent,
      },
    ]),
    BcmAssetVerificationComponent,
    BmAssetVerificationComponent,
    SuperAdminAssetVerificationComponent,
  ],
})
export class AssetVerificationModule { }
