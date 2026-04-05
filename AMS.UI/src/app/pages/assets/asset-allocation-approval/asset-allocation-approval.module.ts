 
import { NgModule } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { NgbAlertModule, NgbDatepickerModule, NgbTooltipModule } from '@ng-bootstrap/ng-bootstrap';
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';
import { ModalsModule } from 'src/app/_metronic/partials';
import { SharedModule } from 'src/app/_metronic/shared/shared.module';
import { AssetAllocationApprovalComponent } from './asset-allocation-approval.component';



@NgModule({
  declarations: [
    AssetAllocationApprovalComponent
  ],
  imports: [
    // Angular Core Modules
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    RouterModule.forChild([
      {
        path: '',
        component: AssetAllocationApprovalComponent,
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
  
  ],
  providers: [
    DatePipe
   ]
})
export class AssetAllocationApprovalModule { }
 