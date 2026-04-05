import { NgModule } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { RouterModule } from '@angular/router';
import { TransactionsComponent } from './transactions.component';
import { FormsModule } from '@angular/forms';
import { RepairMaintenanceComponent } from "./repair-maintenance/repair-maintenance.component";
import { AssetTransferComponent } from "./asset-transfer/asset-transfer.component";
import { AssetDisposalComponent } from "./asset-disposal/asset-disposal.component";
import { MAT_DATE_LOCALE } from '@angular/material/core';
import { AssetAmortizationComponent } from "../../asset-amortization/asset-amortization.component";



@NgModule({
    declarations: [TransactionsComponent],
    imports: [
    CommonModule,
    FormsModule,
    RouterModule.forChild([
        {
            path: '',
            component: TransactionsComponent,
        },
    ]),
    RepairMaintenanceComponent,
    AssetTransferComponent,
    AssetDisposalComponent,
],
    providers: [
        DatePipe,
        { provide: MAT_DATE_LOCALE, useValue: 'en-GB' }, // ✅ Set default date format to DD/MM/YYYY

    ]
})
export class TransactionsModule { }
