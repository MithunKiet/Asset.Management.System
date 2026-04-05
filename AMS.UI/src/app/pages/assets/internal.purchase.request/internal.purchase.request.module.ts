import { NgModule } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { InternalPurchaseRequestComponent } from './internal.purchase.request.component';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { MAT_DATE_LOCALE, MatNativeDateModule } from '@angular/material/core';
import { provideNgxMask } from 'ngx-mask';
import { AgGridAngular } from "ag-grid-angular";
import { SharedModule } from "src/app/_metronic/shared/shared.module";
import { CKEditorModule } from 'ckeditor4-angular';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { ModalsModule } from "src/app/_metronic/partials";
import { AllCommunityModule, ModuleRegistry, RowSelectionModule } from 'ag-grid-community';

ModuleRegistry.registerModules([RowSelectionModule, AllCommunityModule]);


@NgModule({
  declarations: [InternalPurchaseRequestComponent],
  imports: [
    CommonModule,
    FormsModule,
    RouterModule.forChild([
      {
        path: '',
        component: InternalPurchaseRequestComponent,
      },
    ]),
    AgGridAngular,
    SharedModule,
    CKEditorModule,
    MatDatepickerModule,
    MatNativeDateModule,
    MatInputModule,
    MatFormFieldModule,
    ModalsModule
  ],
  providers: [
    DatePipe,
    { provide: MAT_DATE_LOCALE, useValue: 'en-GB' },
    provideNgxMask(),

  ]
  ,
})
export class InternalPurchaseRequestModule { }
