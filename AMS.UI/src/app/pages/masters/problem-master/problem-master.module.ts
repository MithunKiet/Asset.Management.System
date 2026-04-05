import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { NgbDatepickerModule } from '@ng-bootstrap/ng-bootstrap';
import { NgbAlertModule } from '@ng-bootstrap/ng-bootstrap';
import { MatInputModule } from '@angular/material/input';
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';
import { AgGridModule } from 'ag-grid-angular';
import { ModalModule } from 'ngx-bootstrap/modal';
import { DatePipe } from '@angular/common';
import { MAT_DATE_LOCALE } from '@angular/material/core';
import { ProblemMasterComponent } from './problem-master.component';
import { AllCommunityModule, ModuleRegistry, RowSelectionModule } from 'ag-grid-community';
import { SharedModule } from "src/app/_metronic/shared/shared.module";

ModuleRegistry.registerModules([RowSelectionModule, AllCommunityModule]);

@NgModule({
  declarations: [ProblemMasterComponent],
  imports: [
    CommonModule,
    FormsModule,
    RouterModule.forChild([
        {
            path: '',
            component: ProblemMasterComponent,
        },
    ]),
    MatDatepickerModule,
    MatNativeDateModule,
    NgbDatepickerModule,
    NgbAlertModule,
    MatInputModule,
    BsDatepickerModule.forRoot(),
    AgGridModule,
    ModalModule,
    SharedModule
],

  providers: [
    DatePipe,
    { provide: MAT_DATE_LOCALE, useValue: 'en-GB' }, // ✅ Set default date format to DD/MM/YYYY

  ]
})
export class ProblemMasterModule { }
