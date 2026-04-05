import { NgModule } from '@angular/core';
import { RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { OrganizationComponent } from './organization.component';
import { ModalsModule, WidgetsModule } from 'src/app/_metronic/partials';
import { SharedModule } from "../../../_metronic/shared/shared.module";
import { DropdownMenusModule } from "../../../_metronic/partials/content/dropdown-menus/dropdown-menus.module";
import { FormsModule } from '@angular/forms'; // Import FormsModule
import { HTTP_INTERCEPTORS } from '@angular/common/http';

@NgModule({
  declarations: [OrganizationComponent],
  imports: [
    CommonModule,
    RouterModule.forChild([
        {
            path: '',
            component: OrganizationComponent,
        },
    ]),
    FormsModule,
    WidgetsModule,
    ModalsModule,
    SharedModule,
    DropdownMenusModule
]
 
})
export class OrganizationModule { }
