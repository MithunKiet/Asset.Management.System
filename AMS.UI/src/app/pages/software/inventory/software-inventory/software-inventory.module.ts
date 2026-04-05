import { NgModule } from '@angular/core';
import { CommonModule,DatePipe } from '@angular/common';

import { ReactiveFormsModule } from '@angular/forms';
import { NgbAlertModule,NgbDatepickerModule } from '@ng-bootstrap/ng-bootstrap';
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatInputModule } from '@angular/material/input';
import { MatNativeDateModule,MAT_DATE_LOCALE,MAT_DATE_FORMATS,DateAdapter } from '@angular/material/core';
import { ModalModule } from 'ngx-bootstrap/modal';
import * as bootstrap from 'bootstrap';
import { NgbTooltipModule } from '@ng-bootstrap/ng-bootstrap';

import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { SharedModule } from 'src/app/_metronic/shared/shared.module';
import { SoftwareInventoryComponent } from './software-inventory.component';
import { AgGridModule} from 'ag-grid-angular';
import { DropdownMenusModule, ModalsModule, WidgetsModule } from 'src/app/_metronic/partials';





@NgModule({
  declarations: [SoftwareInventoryComponent],
  imports: [
    CommonModule,
     RouterModule.forChild([
               {
                   path: '',
                   component: SoftwareInventoryComponent,
               },
           ]),
           MatDatepickerModule,
           MatNativeDateModule,
           NgbDatepickerModule,
           NgbAlertModule,
           MatInputModule,
           BsDatepickerModule.forRoot(),
           ReactiveFormsModule,
           WidgetsModule,
           ModalsModule,
          FormsModule,
          SharedModule,
          DropdownMenusModule,
          AgGridModule 
  ],
  providers: [DatePipe],
})
export class SoftwareInventoryModule { }
