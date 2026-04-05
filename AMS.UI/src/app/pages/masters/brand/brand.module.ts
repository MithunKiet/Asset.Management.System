import { NgModule } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { BrandComponent } from './brand.component';
import { FormsModule } from '@angular/forms';
import { DropdownMenusModule, ModalsModule, WidgetsModule } from 'src/app/_metronic/partials';
import { SharedModule } from 'src/app/_metronic/shared/shared.module';
import { RouterModule } from '@angular/router';
import { AgGridModule } from 'ag-grid-angular';
import { CheckboxRenderer } from 'src/app/_metronic/layout/renderer/checkbox-renderer.component';



@NgModule({
  
  declarations: [BrandComponent],
  imports: [
    CommonModule,
    RouterModule.forChild([
        {
            path: '',
            component: BrandComponent,
        },
    ]),
    FormsModule,
    WidgetsModule,
    ModalsModule,
    SharedModule,
    DropdownMenusModule,
    AgGridModule,
    
],
providers: [DatePipe],

  
})
export class BrandModule { }
