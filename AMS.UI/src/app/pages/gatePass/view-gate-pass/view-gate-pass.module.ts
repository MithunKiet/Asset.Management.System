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
import { AgGridModule} from 'ag-grid-angular';
import { DropdownMenusModule, ModalsModule, WidgetsModule } from 'src/app/_metronic/partials';
import { pipe } from 'rxjs';
import { TypeaheadModule } from 'ngx-bootstrap/typeahead';
import { ViewGatePassComponent } from './view-gate-pass.component';



@NgModule({
  declarations: [ViewGatePassComponent],
  imports: [
    CommonModule,
    RouterModule.forChild([
                       {
                           path: '',
                           component: ViewGatePassComponent,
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
              AgGridModule,
              TypeaheadModule.forRoot()
  ],
  providers:[DatePipe],
})
export class ViewGatePassModule { }
