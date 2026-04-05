
import { NgModule } from '@angular/core';
import { RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { RegionComponent } from './region.component';
import { ModalsModule, WidgetsModule } from 'src/app/_metronic/partials';
import { SharedModule } from "../../../_metronic/shared/shared.module";
import { DropdownMenusModule } from "../../../_metronic/partials/content/dropdown-menus/dropdown-menus.module";
import { FormsModule } from '@angular/forms'; // Import FormsModule

@NgModule({
  declarations: [RegionComponent],
  imports: [
    CommonModule,
    RouterModule.forChild([
      {
        path: '',
        component: RegionComponent,
      },
    ]),
    FormsModule,
    WidgetsModule,
    ModalsModule,
    SharedModule,
    DropdownMenusModule
  ]
})
export class RegionModule { }
