import { NgModule } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { WarehouseComponent } from './warehouse.component';
import { FormsModule } from '@angular/forms';
import { SharedModule } from 'src/app/_metronic/shared/shared.module';
import { ModalsModule } from 'src/app/_metronic/partials';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MAT_DATE_LOCALE, MatNativeDateModule } from '@angular/material/core';
import { MatInputModule } from '@angular/material/input';
import { AgGridModule } from 'ag-grid-angular';
import { RouterModule } from '@angular/router';
import { AllCommunityModule, ModuleRegistry, RowSelectionModule } from 'ag-grid-community';

ModuleRegistry.registerModules([RowSelectionModule, AllCommunityModule]);



@NgModule({
 declarations: [WarehouseComponent],
   imports: [
     CommonModule,
     FormsModule,
     RouterModule.forChild([
         {
             path: '',
             component: WarehouseComponent,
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
export class WarehouseModule { }
