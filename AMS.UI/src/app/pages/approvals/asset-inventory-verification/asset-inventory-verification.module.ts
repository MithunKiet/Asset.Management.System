import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AssetInventoryVerificationComponent } from './asset-inventory-verification.component';
import { HeaderComponent } from "./components/header/header.component";
import { DetailsComponent } from "./components/details/details.component";
import { ApprovalComponent } from "./components/approval/approval.component";
import { FormComponent } from "./components/form/form.component";
import { StatusComponent } from "./components/status/status.component";
import { RouterModule } from '@angular/router';



@NgModule({
  declarations: [AssetInventoryVerificationComponent],
  imports: [
    CommonModule,
    RouterModule.forChild([
      {
        path: '',
        component: AssetInventoryVerificationComponent,
      },
    ]),
    HeaderComponent,
    DetailsComponent,
    ApprovalComponent,
    FormComponent,
    StatusComponent
  ]
})
export class AssetInventoryVerificationModule { }
