import { NgModule } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { ViewTransactionComponent } from './view-transaction.component';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { ViewRepaireMaintainanceComponent } from "./view-repaire-maintainance/view-repaire-maintainance.component";
import { ViewAmortizationComponent } from "./view-amortization/view-amortization.component";
import { ViewAssetTransferComponent } from "./view-asset-transfer/view-asset-transfer.component";
import { ViewAssetDisposalComponent } from "./view-asset-disposal/view-asset-disposal.component";
import { MAT_DATE_LOCALE } from '@angular/material/core';



@NgModule({
    declarations: [ViewTransactionComponent],
    imports: [
        CommonModule,
        FormsModule,
        RouterModule.forChild([
            {
                path: '',
                component: ViewTransactionComponent,
            },
        ]),
        ViewRepaireMaintainanceComponent,
        ViewAmortizationComponent,
        ViewAssetTransferComponent,
        ViewAssetDisposalComponent
    ],
    providers: [
        DatePipe,
        { provide: MAT_DATE_LOCALE, useValue: 'en-GB' }, // ✅ Set default date format to DD/MM/YYYY

    ]
})
export class ViewTransactionModule { }
