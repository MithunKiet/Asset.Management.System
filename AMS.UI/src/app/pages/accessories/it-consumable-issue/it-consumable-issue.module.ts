import { NgModule } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { ItConsumableIssueComponent } from './it-consumable-issue.component';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { ModalsModule } from 'src/app/_metronic/partials';
import { NgbAlertModule, NgbDatepickerModule, NgbTooltipModule } from '@ng-bootstrap/ng-bootstrap';
import { SharedModule } from 'src/app/_metronic/shared/shared.module';
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';



@NgModule({
  declarations: [ItConsumableIssueComponent],
  imports: [
    // Angular Core Modules
    CommonModule,

    RouterModule.forChild([
      {
        path: 'issue',
        component: ItConsumableIssueComponent,
      },
      {
        path: '',
        component: ItConsumableIssueComponent,
      }
    ]),

  ],
  providers: [
    DatePipe
  ]
})
export class ItConsumableIssueModule { }
