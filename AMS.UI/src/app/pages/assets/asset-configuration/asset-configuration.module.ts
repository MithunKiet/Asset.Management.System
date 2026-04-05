import { NgModule } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { NgbAlertModule, NgbDatepickerModule, NgbTooltipModule } from '@ng-bootstrap/ng-bootstrap';
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';
import { ModalsModule } from 'src/app/_metronic/partials';
import { SharedModule } from 'src/app/_metronic/shared/shared.module';
import { AgGridModule } from 'ag-grid-angular';
import { provideNgxMask } from 'ngx-mask';
import { TypeaheadModule } from 'ngx-bootstrap/typeahead';
import { AssetConfigurationComponent } from './asset-configuration.component';
import { AllCommunityModule, ModuleRegistry, RowSelectionModule } from 'ag-grid-community';
ModuleRegistry.registerModules([RowSelectionModule, AllCommunityModule]);

@NgModule({
  declarations: [
    AssetConfigurationComponent
  ],
  imports: [
    // Angular Core Modules
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    RouterModule.forChild([
      {
        path: '',
        component: AssetConfigurationComponent,
      }
    ]),

    // NG Bootstrap Modules
    NgbDatepickerModule,
    NgbAlertModule,
    NgbTooltipModule,

    // ngx-bootstrap Modules
    BsDatepickerModule.forRoot(),
    TypeaheadModule.forRoot(),

    // Shared / Feature Modules
    SharedModule,
    ModalsModule,
    AgGridModule,
    TypeaheadModule.forRoot()
  ],
  providers: [
    DatePipe,
    provideNgxMask()
  ]
})
export class AssetConfigurationModule { }

