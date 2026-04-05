import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AgGridModule } from 'ag-grid-angular';
import { AngularGridComponent } from './angular-grid.component';
import { BrowserModule } from '@angular/platform-browser';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { DropdownMenusModule, ModalsModule, WidgetsModule } from 'src/app/_metronic/partials';
import { SharedModule } from 'src/app/_metronic/shared/shared.module';



@NgModule({
  declarations: [AngularGridComponent],
  imports: [
     CommonModule,
     RouterModule.forChild([
         {
             path: '',
             component: AngularGridComponent,
         },
     ]),
     FormsModule,
     WidgetsModule,
     ModalsModule,
     SharedModule,
     DropdownMenusModule,
     AgGridModule
 ]
})
export class AngularGridModule { }
