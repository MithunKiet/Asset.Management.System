import { NgModule } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { RepairMaintenanceReportComponent } from './repair-maintenance-report.component';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { DropdownMenusModule, ModalsModule, WidgetsModule } from 'src/app/_metronic/partials';
import { SharedModule } from 'src/app/_metronic/shared/shared.module';
import { AgGridModule, } from 'ag-grid-angular';
import { NgbAlertModule, NgbDatepickerModule } from '@ng-bootstrap/ng-bootstrap';
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatInputModule } from '@angular/material/input';
import { MatNativeDateModule, MAT_DATE_LOCALE } from '@angular/material/core';
import { NgxMaskDirective, provideNgxMask } from 'ngx-mask';
// import {NgxMask}
import { ModalModule } from 'ngx-bootstrap/modal';
import * as bootstrap from 'bootstrap';
import { NgbTooltipModule } from '@ng-bootstrap/ng-bootstrap';
import { MatIconModule } from '@angular/material/icon';

@NgModule({
  declarations: [RepairMaintenanceReportComponent],
  imports: [
    CommonModule,
    FormsModule,
    RouterModule.forChild([
      {
        path: '',
        component: RepairMaintenanceReportComponent,
      },
    ]),
    MatDatepickerModule,
    MatNativeDateModule,
    NgbDatepickerModule,
    NgbAlertModule,
    MatInputModule,
    BsDatepickerModule.forRoot(),
    WidgetsModule,
    ModalsModule,
    SharedModule,
    DropdownMenusModule,
    AgGridModule,
    ModalModule,
    NgxMaskDirective,
    NgbTooltipModule, MatIconModule
  ],
  providers: [
    DatePipe,
    { provide: MAT_DATE_LOCALE, useValue: 'en-GB' }, // ✅ Set default date format to DD/MM/YYYY
    provideNgxMask(),

  ]
})
export class RepairMaintenanceReportModule { }
