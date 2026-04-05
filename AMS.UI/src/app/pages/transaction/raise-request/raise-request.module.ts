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
import { NgSelectModule } from '@ng-select/ng-select';
import { AllCommunityModule, ModuleRegistry, RowSelectionModule } from 'ag-grid-community';
import { RaiseRequestComponent } from './raise-request.component';
ModuleRegistry.registerModules([RowSelectionModule, AllCommunityModule]);


@NgModule({
  declarations: [RaiseRequestComponent],
    imports: [
            CommonModule,
            FormsModule,
            RouterModule.forChild([
              {
                path: '',
                component: RaiseRequestComponent,
              },
            ]),
        
            MatDatepickerModule,
            MatNativeDateModule,
            NgbDatepickerModule,
            NgbAlertModule,
            MatInputModule,
            MatSelectModule,
            ReactiveFormsModule,
            BsDatepickerModule.forRoot(),
            // Other modules
            ModalsModule,
            SharedModule,
            DropdownMenusModule,
            AgGridModule,
            NgbTooltipModule,
            TypeaheadModule.forRoot(),
            NgSelectModule
          ],
          providers: [
            DatePipe,
            { provide: MAT_DATE_LOCALE, useValue: 'en-GB' }, // ✅ Set default date format to DD/MM/YYYY
            provideNgxMask(),
            // { provide: NgbDateAdapter, useClass: CustomDateAdapter },
            // { provide: NgbDateParserFormatter, useClass: CustomDateParserFormatter }
        
          ]
})
export class RaiseRequestModule { }
