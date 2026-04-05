import { NgModule } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { MAT_DATE_LOCALE } from '@angular/material/core';
import { AssetDisposeComponent } from './asset-dispose.component';
import { AdminAssetDisposeComponent } from './admin-asset-dispose/admin-asset-dispose.component';
import { BlmAssetDisposeComponent } from './blm-asset-dispose/blm-asset-dispose.component';
import { FinancerAssetDisposeComponent } from './financer-asset-dispose/financer-asset-dispose.component';


@NgModule({

declarations: [AssetDisposeComponent],
    imports: [
        CommonModule,
        FormsModule,
        RouterModule.forChild([
            {
                path: '',
                component: AssetDisposeComponent,
            },
        ]),
        AdminAssetDisposeComponent,
        BlmAssetDisposeComponent,
        FinancerAssetDisposeComponent
    ],
    providers: [
        DatePipe,
        { provide: MAT_DATE_LOCALE, useValue: 'en-GB' }, // ✅ Set default date format to DD/MM/YYYY

    ]

  
})
export class AssetDisposeModule { }
