import { NgModule } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { ModelComponent } from './model.component';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { DropdownMenusModule, ModalsModule, WidgetsModule } from 'src/app/_metronic/partials';
import { SharedModule } from 'src/app/_metronic/shared/shared.module';
import { AgGridModule } from 'ag-grid-angular';


@NgModule({
  declarations: [ModelComponent],
  imports: [
    CommonModule,
        RouterModule.forChild([
          {
            path: '',
            component: ModelComponent,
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
export class ModelModule { }
