import { NgModule } from '@angular/core';
import { RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { AssetComponent } from './asset.component'; 
import { ModalsModule, WidgetsModule } from 'src/app/_metronic/partials';
import { SharedModule } from "../../../_metronic/shared/shared.module";
import { DropdownMenusModule } from "../../../_metronic/partials/content/dropdown-menus/dropdown-menus.module";
import { FormsModule } from '@angular/forms'; // Import FormsModule



@NgModule({
 declarations: [AssetComponent],
  imports: [
    CommonModule,
    RouterModule.forChild([
        {
            path: '',
            component: AssetComponent,
        },
    ]),
    FormsModule,
    WidgetsModule,
    ModalsModule,
    SharedModule,
    DropdownMenusModule
]
  
})
export class AssetModule { }
