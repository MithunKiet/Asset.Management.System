
import { Component, ViewChild, ElementRef, ChangeDetectorRef, AfterViewInit, HostListener } from '@angular/core';

import { ActivatedRoute } from '@angular/router';
import { AssetService } from 'src/app/services/assets/asset.service';
import { DataEncryptionService } from 'src/app/services/shared/data-encryption.service';
import { QRCodeModule } from 'angularx-qrcode';
import { IAsset } from 'src/app/models/dto/assets/asset';
import { AssetInventoryView } from 'src/app/models/dto/assets/asset-inventory-view.dto';
import { AssetsReportService } from 'src/app/services/reports/assets-report.service';
import { DatePipe } from '@angular/common';
import {
  faDesktop, faBarcode, faCode, faHashtag, faMapMarkerAlt,
  faUsers, faPhoneAlt, faDownload, faIdBadge,
  faCheckCircle
} from '@fortawesome/free-solid-svg-icons';

@Component({
  selector: 'app-asset-info',
  templateUrl: './asset-info.component.html',
  styleUrl: './asset-info.component.scss'
})
export class AssetInfoComponent {
  // Font Awesome Icons
  // Font Awesome Icons
  faDesktop = faDesktop;
  faBarcode = faBarcode;
  faCode = faCode;
  faHashtag = faHashtag;
  faMapMarkerAlt = faMapMarkerAlt;
  faUsers = faUsers;
  faPhoneAlt = faPhoneAlt;
  faDownload = faDownload;
  faIdBadge = faIdBadge;
  faCheckCircle = faCheckCircle;





  asset: AssetInventoryView = {} as AssetInventoryView;


  constructor(
    private route: ActivatedRoute,

    private assetService: AssetService,
    private cdr: ChangeDetectorRef,
    private datePipe: DatePipe

  ) { }
  ngOnInit() {
    this.route.queryParams.subscribe(params => {
      const encryptedId = params['id'];
      // const decryptedId = this.encryption.decryptData(encryptedId);
      console.log(encryptedId);
      this.getAssetById(encryptedId);
    });
  }


  async getAssetById(data: string) {

    this.assetService.fetchAssetByEncryptedId(data).subscribe({
      next: (response) => {
        this.asset = response.data;
        console.log(this.asset);
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching brands:', err);
      },
    });


  }
  formatDate(date: Date): string | null {
    return this.datePipe.transform(date, 'dd-MMM-yy');
  }
  @ViewChild('pdfContent', { static: false }) pdfContent!: ElementRef;


  exportToPDF(): void {
    const options = {
      filename: `Asset_${this.asset.sapCode}.pdf`,
      image: { type: 'jpeg', quality: 0.98 },
      html2canvas: { scale: 2 },
      jsPDF: { unit: 'mm', format: 'a4', orientation: 'portrait' }
    };

    //html2pdf().from(this.pdfContent.nativeElement).set(options).save();
  }
}
