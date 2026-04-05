import { NgModule } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { ManageLogisticsAssetComponent } from './manage-logistics-asset.component';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MAT_DATE_LOCALE, MatNativeDateModule } from '@angular/material/core';
import { NgbAlertModule, NgbDatepickerModule, NgbTooltipModule } from '@ng-bootstrap/ng-bootstrap';
import { MatInputModule } from '@angular/material/input';
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';
import { DropdownMenusModule, ModalsModule, WidgetsModule } from 'src/app/_metronic/partials';
import { SharedModule } from 'src/app/_metronic/shared/shared.module';
import { AgGridModule } from 'ag-grid-angular';
import { NgxMaskDirective, provideNgxMask } from 'ngx-mask';
import { NgLabelTemplateDirective, NgOptionTemplateDirective, NgSelectComponent } from '@ng-select/ng-select';



@NgModule({
  declarations: [ManageLogisticsAssetComponent],
  imports: [
      CommonModule,
      FormsModule,
      RouterModule.forChild([
        {
          path: '',
          component: ManageLogisticsAssetComponent,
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
      NgxMaskDirective,
      NgbTooltipModule,
      NgLabelTemplateDirective,
      NgOptionTemplateDirective,
      NgSelectComponent,
    ],
    providers: [
      DatePipe,
      { provide: MAT_DATE_LOCALE, useValue: 'en-GB' }, // ✅ Set default date format to DD/MM/YYYY
      provideNgxMask(),
  
    ]
})
export class ManageLogisticsAssetModule { }
