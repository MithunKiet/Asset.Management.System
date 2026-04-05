import { NgModule } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { QRCodeModule } from 'angularx-qrcode';
import { AssetQrCodeComponent } from './asset-qr-code.component';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { SharedModule } from "../../../_metronic/shared/shared.module";
import { MatInputModule } from '@angular/material/input';
import { MatNativeDateModule, MAT_DATE_LOCALE } from '@angular/material/core';
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';
import { MatDatepickerModule } from '@angular/material/datepicker';

@NgModule({
    declarations: [AssetQrCodeComponent],
    imports: [
        CommonModule,
        FormsModule,
        RouterModule.forChild([
            {
                path: '',
                component: AssetQrCodeComponent,
            },
        ]),
        QRCodeModule,
        SharedModule,
        MatInputModule,
        MatDatepickerModule,
        MatNativeDateModule,
        BsDatepickerModule.forRoot(),
    ],
    providers: [
        DatePipe,
        { provide: MAT_DATE_LOCALE, useValue: 'en-GB' }
    ]
})
export class AssetQrCodeModule { }
