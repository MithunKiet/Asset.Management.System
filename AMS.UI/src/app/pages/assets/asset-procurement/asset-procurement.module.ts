import { NgModule } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { AssetProcurementComponent } from './asset-procurement.component';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { MatInputModule } from '@angular/material/input';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MAT_DATE_LOCALE, MatNativeDateModule } from '@angular/material/core';
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';
import { AgGridAngular } from "ag-grid-angular";
import { SharedModule } from "src/app/_metronic/shared/shared.module";
import { AllCommunityModule, ModuleRegistry, RowSelectionModule } from 'ag-grid-community';


ModuleRegistry.registerModules([RowSelectionModule, AllCommunityModule]);

@NgModule({
  declarations: [AssetProcurementComponent],
  imports: [
    CommonModule,
    ReactiveFormsModule,
    FormsModule,
    RouterModule.forChild([
      {
        path: '',
        component: AssetProcurementComponent,
      },
    ]),
    MatInputModule,
    MatDatepickerModule,
    MatNativeDateModule,
    BsDatepickerModule.forRoot(),
    AgGridAngular,
    SharedModule
  ],
  providers: [
    DatePipe,
    { provide: MAT_DATE_LOCALE, useValue: 'en-GB' }
  ]
})
export class AssetProcurementModule { }
