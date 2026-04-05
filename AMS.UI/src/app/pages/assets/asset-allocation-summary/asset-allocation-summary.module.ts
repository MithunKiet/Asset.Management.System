
import { AssetAllocationSummaryComponent } from './asset-allocation-summary.component';
import { Input, NgModule } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { NgbAlertModule, NgbDatepickerModule, NgbTooltipModule } from '@ng-bootstrap/ng-bootstrap';
import { ModalsModule } from 'src/app/_metronic/partials/layout/modals/modals.module';
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';
import { SharedModule } from 'src/app/_metronic/shared/shared.module';
import { OtcSummaryComponent } from "./partials/otc-summary/otc-summary.component";
import { environment } from 'src/environments/environment';
import { NipSummaryComponent } from "./partials/nip-summary/nip-summary.component";
import { PipSummaryComponent } from "./partials/pip-summary/pip-summary.component";



@NgModule({
  declarations: [
    AssetAllocationSummaryComponent
  ],
  imports: [
    // Angular Core Modules
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    RouterModule.forChild([
      {
        path: '',
        component: AssetAllocationSummaryComponent,
      }
    ]),
    // NG Bootstrap Modules
    NgbDatepickerModule,
    NgbAlertModule,
    NgbTooltipModule,
    // ngx-bootstrap Modules
    BsDatepickerModule.forRoot(),
    // Shared / Feature Modules
    SharedModule,
    ModalsModule,
    OtcSummaryComponent,
    NipSummaryComponent,
    PipSummaryComponent
  ],
  providers: [
    DatePipe
  ]
})
export class AssetAllocationSummaryModule {

}
