import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { DropdownMenusModule, ModalsModule, WidgetsModule } from 'src/app/_metronic/partials';
import { SharedModule } from 'src/app/_metronic/shared/shared.module';
import { DivisionComponent } from './division.component';



@NgModule({

  
    declarations: [DivisionComponent],
    imports: [
      CommonModule,
      RouterModule.forChild([
          {
              path: '',
              component: DivisionComponent,
          },
      ]),
      FormsModule,
      WidgetsModule,
      ModalsModule,
      SharedModule,
      DropdownMenusModule
  ]
})
export class DivisionModule { }
