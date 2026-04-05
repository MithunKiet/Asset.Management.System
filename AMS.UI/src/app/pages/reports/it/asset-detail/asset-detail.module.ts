import { NgModule } from '@angular/core';
import { CommonModule, DatePipe, JsonPipe } from '@angular/common';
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
import { NgbTooltipModule } from '@ng-bootstrap/ng-bootstrap';
import { QRCodeModule } from 'angularx-qrcode';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import { AssetDetailComponent } from './asset-detail.component';
@NgModule({
  declarations: [AssetDetailComponent],
  imports: [
      CommonModule,
      FormsModule,
      RouterModule.forChild([
        {
          path: '',
          component: AssetDetailComponent,
        },
      ]),
      // ✅ Fix: Ensure MatNativeDateModule is imported
      MatDatepickerModule,
      MatNativeDateModule, // This is required for Angular Material Datepicker
      // ✅ Fix: Import either NgbDatepicker or BsDatepicker (Avoid conflict)
      NgbDatepickerModule,
      NgbAlertModule,
      MatInputModule,
      FontAwesomeModule,
      // If you are using ngx-bootstrap datepicker, ensure it is imported correctly
      BsDatepickerModule.forRoot(),
      // Other modules
      WidgetsModule,
      ModalsModule,
      SharedModule,
      DropdownMenusModule,
      AgGridModule,
      NgxMaskDirective,
      NgbTooltipModule,
      QRCodeModule
    ],
    providers: [
      DatePipe,
      { provide: MAT_DATE_LOCALE, useValue: 'en-GB' }, // ✅ Set default date format to DD/MM/YYYY
      provideNgxMask(),
  
    ]
    ,
})
export class AssetDetailModule { }
