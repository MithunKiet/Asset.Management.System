import { NgModule } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { ViewRequestsComponent } from './view-requests.component';
import { RouterModule } from '@angular/router';
import { ModalsModule, WidgetsModule } from 'src/app/_metronic/partials';
import { AssetAcknowledgementsComponent } from "../assets/asset-acknowledgements/asset-acknowledgements.component";
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';
import { MAT_DATE_LOCALE } from '@angular/material/core';



@NgModule({
  declarations: [ViewRequestsComponent],
  imports: [
    CommonModule,
    RouterModule.forChild([
      {
        path: '',
        component: ViewRequestsComponent,
      },
    ]),
    WidgetsModule,
    ModalsModule,
    BsDatepickerModule.forRoot(),
    AssetAcknowledgementsComponent,

  ],
  providers: [
    DatePipe,
    { provide: MAT_DATE_LOCALE, useValue: 'en-GB' },

  ]
})
export class ViewRequestsModule { }
