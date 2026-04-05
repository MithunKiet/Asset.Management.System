import { NgModule } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { RequestDetailsComponent } from './request-details.component';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { RepairMaintanceDetailsComponent } from "./repair-maintance-details/repair-maintance-details.component";
import { AssetTransferDetailsComponent } from "./asset-transfer-details/asset-transfer-details.component";
import { AmortizationDetailsComponent } from "./amortization-details/amortization-details.component";
import { MAT_DATE_LOCALE } from '@angular/material/core';
import { TransferAcceptanceComponent } from "./transfer-acceptance/transfer-acceptance.component";



@NgModule({
    declarations: [RequestDetailsComponent],
    imports: [
    CommonModule,
    FormsModule,
    RouterModule.forChild([
        {
            path: '',
            component: RequestDetailsComponent,
        },
    ]),
    RepairMaintanceDetailsComponent,
    AssetTransferDetailsComponent,
    AmortizationDetailsComponent,
    TransferAcceptanceComponent
],
    providers: [
        DatePipe,
        { provide: MAT_DATE_LOCALE, useValue: 'en-GB' }, // ✅ Set default date format to DD/MM/YYYY

    ]
})
export class RequestDetailsModule { }
