import { NgModule,CUSTOM_ELEMENTS_SCHEMA  } from '@angular/core';
import { CommonModule,DatePipe } from '@angular/common';
import { UsersComponent } from './users.component';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { DropdownMenusModule, ModalsModule, WidgetsModule } from 'src/app/_metronic/partials';
import { SharedModule } from 'src/app/_metronic/shared/shared.module';
import { ReactiveFormsModule } from '@angular/forms';
import { NgbAlertModule,NgbDatepickerModule } from '@ng-bootstrap/ng-bootstrap';
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatInputModule } from '@angular/material/input';
import { MatNativeDateModule,MAT_DATE_LOCALE,MAT_DATE_FORMATS,DateAdapter } from '@angular/material/core';
import { ModalModule } from 'ngx-bootstrap/modal';
import * as bootstrap from 'bootstrap';
import { NgbTooltipModule } from '@ng-bootstrap/ng-bootstrap';
import { AgGridModule } from 'ag-grid-angular';
import {MatSelectModule} from '@angular/material/select';
import {MatFormFieldModule} from '@angular/material/form-field';
//import { AgGridModule } from 'ag-grid-angular';
import { NgSelectModule } from '@ng-select/ng-select';


@NgModule({
  declarations: [UsersComponent],
  imports: [
    CommonModule,
    RouterModule.forChild([
       {
        path: '',
        component:UsersComponent,
       }
        ]),
         // ✅ Fix: Ensure MatNativeDateModule is imported
            MatDatepickerModule,
            MatNativeDateModule, // This is required for Angular Material Datepicker
            // ✅ Fix: Import either NgbDatepicker or BsDatepicker (Avoid conflict)
            NgbDatepickerModule,
            NgbAlertModule,
            MatInputModule,
             // If you are using ngx-bootstrap datepicker, ensure it is imported correctly
            BsDatepickerModule.forRoot(),
            FormsModule,
            ReactiveFormsModule,
            WidgetsModule,
            ModalsModule,
            SharedModule,
            DropdownMenusModule,
            AgGridModule,
            MatSelectModule,
            MatFormFieldModule,
            NgSelectModule
         ],
         providers:[DatePipe,
          { provide: MAT_DATE_LOCALE, useValue: 'en-GB' }, // ✅ Set default date format to DD/MM/YYYY
         ],
})
export class UsersModule { }
