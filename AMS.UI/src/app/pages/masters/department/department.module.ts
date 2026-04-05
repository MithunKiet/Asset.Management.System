import { NgModule } from '@angular/core';
import { CommonModule,DatePipe } from '@angular/common';
import { DepartmentComponent } from './department.component';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { DropdownMenusModule, ModalsModule, WidgetsModule } from 'src/app/_metronic/partials';
import { SharedModule } from 'src/app/_metronic/shared/shared.module';
import { AgGridModule } from 'ag-grid-angular';



@NgModule({
    declarations: [DepartmentComponent],
    imports: [
      CommonModule,
      RouterModule.forChild([
          {
              path: '',
              component: DepartmentComponent,
          },
      ]),
      FormsModule,
      WidgetsModule,
      ModalsModule,
      SharedModule,
      DropdownMenusModule,
      AgGridModule
  ],
  providers: [DatePipe],

})
export class DepartmentModule { }
