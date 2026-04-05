import { NgModule } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { AssetAmortizationComponent } from './asset-amortization.component';
import { FormsModule } from '@angular/forms';
import { MAT_DATE_LOCALE } from '@angular/material/core';
import { RouterModule } from '@angular/router';
import { RequestAmortizationComponent } from './request-amortization/request-amortization.component';
import { ApprovalAmortizationComponent } from './approval-amortization/approval-amortization.component';
import { DirectPurchaseComponent } from "./direct-purchase/direct-purchase.component";
import { AmortizationComponent } from './amortization/amortization.component';
import { DetailButtonComponent } from "src/app/_metronic/partials/agGrid/detail-button/detail-button.component";
import { OasPoDocsComponent } from "./oas-po-docs/oas-po-docs.component";



@NgModule({
  declarations: [AssetAmortizationComponent],
   
   imports: [
    CommonModule,
    FormsModule,
    RouterModule.forChild([
        {
            path: '',
            component: AssetAmortizationComponent,
        },
    ]),
    RequestAmortizationComponent,
    ApprovalAmortizationComponent,
    DirectPurchaseComponent,
    AmortizationComponent,
    DetailButtonComponent,
    OasPoDocsComponent
],
      providers: [
          DatePipe,
          { provide: MAT_DATE_LOCALE, useValue: 'en-GB' }, // ✅ Set default date format to DD/MM/YYYY
  
      ]
})
export class AssetAmortizationModule { }
