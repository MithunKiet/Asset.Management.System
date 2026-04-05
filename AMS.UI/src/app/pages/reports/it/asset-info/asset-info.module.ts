import { NgModule } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { provideNgxMask } from 'ngx-mask';
import { AssetInfoComponent } from './asset-info.component';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import { AssetInfoRoutingModule } from './asset-info-routing.module';

@NgModule({
  declarations: [AssetInfoComponent],
  imports: [
      CommonModule,
      FormsModule,
      FontAwesomeModule,
      AssetInfoRoutingModule,
    ],
    providers: [
      DatePipe,
      provideNgxMask(),
    ]
    ,
})
export class AssetInfoModule { }
