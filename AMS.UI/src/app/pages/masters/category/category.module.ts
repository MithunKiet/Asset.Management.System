import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { CategoryComponent } from './category.component';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { DropdownMenusModule, ModalsModule, WidgetsModule } from 'src/app/_metronic/partials';
import { SharedModule } from 'src/app/_metronic/shared/shared.module';
import { FormatPipe } from 'src/app/_pipe/format.pipe';


@NgModule({
   declarations: [CategoryComponent,FormatPipe],
    imports: [
    CommonModule,
    RouterModule.forChild([
        {
            path: '',
            component: CategoryComponent,
        },
    ]),
    FormsModule,
    WidgetsModule,
    ModalsModule,
    SharedModule,
    DropdownMenusModule,
    
],
exports: [
    // Export the pipe if used in other modules
    FormatPipe
  ]
})
export class CategoryModule { }
