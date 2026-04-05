import { NgModule } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MAT_DATE_LOCALE, MatNativeDateModule } from '@angular/material/core';
import { NgbAlertModule, NgbDatepickerModule, NgbTooltipModule } from '@ng-bootstrap/ng-bootstrap';
import { MatInputModule } from '@angular/material/input';
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';
import { DropdownMenusModule, ModalsModule } from 'src/app/_metronic/partials';
import { SharedModule } from 'src/app/_metronic/shared/shared.module';
import { AgGridModule } from 'ag-grid-angular';
import { provideNgxMask } from 'ngx-mask';
import { TypeaheadModule } from 'ngx-bootstrap/typeahead';
import { MatSelectModule } from '@angular/material/select';
import { LicenseAllocationComponent } from './license-allocation.component';





@NgModule({
  declarations: [LicenseAllocationComponent],
    imports: [
      CommonModule,
       RouterModule.forChild([
                 {
                     path: '',
                     component: LicenseAllocationComponent,
                 },
             ]),
             MatDatepickerModule,
             MatNativeDateModule,
             NgbDatepickerModule,
             NgbAlertModule,
             MatInputModule,
             BsDatepickerModule.forRoot(),
             ReactiveFormsModule,
            //  WidgetsModule,
             ModalsModule,
            FormsModule,
            SharedModule,
            DropdownMenusModule,
            AgGridModule ,
            TypeaheadModule
    ],
    providers: [DatePipe],
})
export class LicenseAllocationModule { }
