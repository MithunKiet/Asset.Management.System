import { NgModule } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { VendorComponent } from './vendor.component';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { SharedModule } from "../../../_metronic/shared/shared.module";
import { ModalsModule } from "../../../_metronic/partials/layout/modals/modals.module";
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatInputModule } from '@angular/material/input';
import { MAT_DATE_LOCALE, MatNativeDateModule } from '@angular/material/core';
import { AgGridModule, } from 'ag-grid-angular';
import { AllCommunityModule, ModuleRegistry, RowSelectionModule } from 'ag-grid-community';
ModuleRegistry.registerModules([RowSelectionModule, AllCommunityModule]);



@NgModule({
  declarations: [VendorComponent],
  imports: [
    CommonModule,
    FormsModule,
    RouterModule.forChild([
        {
            path: '',
            component: VendorComponent,
        },
    ]),
    SharedModule,
    ModalsModule,
    MatDatepickerModule,
    MatNativeDateModule,
    MatInputModule,
    AgGridModule
],
providers: [
    DatePipe,
    { provide: MAT_DATE_LOCALE, useValue: 'en-GB' }, // ✅ Set default date format to DD/MM/YYYY

  ]
})
export class VendorModule { }
