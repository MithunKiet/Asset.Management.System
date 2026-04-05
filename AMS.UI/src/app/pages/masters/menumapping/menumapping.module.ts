import { NgModule } from '@angular/core';
import { CommonModule,DatePipe } from '@angular/common';
import { MenumappingComponent } from './menumapping.component';

import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { DropdownMenusModule, ModalsModule, WidgetsModule } from 'src/app/_metronic/partials';
import { SharedModule } from 'src/app/_metronic/shared/shared.module';
import { AgGridModule } from 'ag-grid-angular';

import { MatTreeModule } from '@angular/material/tree'; // ✅ Import MatTreeModule
import { MatIconModule } from '@angular/material/icon'; // ✅ Required for icons
import { MatButtonModule } from '@angular/material/button'; // ✅ Required for expand/collapse buttons
import { NgbAccordionModule } from '@ng-bootstrap/ng-bootstrap';


@NgModule({
  declarations: [MenumappingComponent],
  imports: [
    CommonModule,
    NgbAccordionModule,
    RouterModule.forChild([
        {
          path: '',
          component:MenumappingComponent,
        }
        ]),
        FormsModule,
        WidgetsModule,
        ModalsModule,
        SharedModule,
        DropdownMenusModule,
        AgGridModule,
        MatTreeModule,
        MatIconModule,
        MatButtonModule
        ],
      providers:[DatePipe],
})
export class MenumappingModule { }
