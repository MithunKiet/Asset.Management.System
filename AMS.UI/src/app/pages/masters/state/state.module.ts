import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { StateComponent } from './state.component';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { DropdownMenusModule, ModalsModule, WidgetsModule } from 'src/app/_metronic/partials';
import { SharedModule } from 'src/app/_metronic/shared/shared.module';



@NgModule({
  
  declarations: [StateComponent],
    imports: [
      CommonModule,
      RouterModule.forChild([
        {
          path: '',
          component: StateComponent,
        },
      ]),
      FormsModule,
      WidgetsModule,
      ModalsModule,
      SharedModule,
      DropdownMenusModule
    ]
})
export class StateModule { }
