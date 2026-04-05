import { NgModule } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { AllocatedAsstesComponent } from './allocated-assets.component';
import { ModalsModule, WidgetsModule } from 'src/app/_metronic/partials';
import { RouterModule } from '@angular/router';
import {
  AllCommunityModule, ModuleRegistry, RowSelectionModule, themeBalham
} from 'ag-grid-community';
import { AgGridModule } from 'ag-grid-angular';
import { FormsModule } from '@angular/forms';
import { SharedModule } from "../../../_metronic/shared/shared.module";
import { DropdownMenusModule } from "../../../_metronic/partials/content/dropdown-menus/dropdown-menus.module";

ModuleRegistry.registerModules([RowSelectionModule, AllCommunityModule]);

@NgModule({
  declarations: [AllocatedAsstesComponent],
  imports: [
    CommonModule,
    RouterModule.forChild([
      {
        path: '',
        component: AllocatedAsstesComponent,
      },
    ]),
    WidgetsModule,
    ModalsModule,
    AgGridModule,
    FormsModule,
    SharedModule,
    DropdownMenusModule
  ],
  providers: [
    DatePipe,


  ]
})
export class AllocatedAsstesModule { }
