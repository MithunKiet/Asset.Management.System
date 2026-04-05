import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, ElementRef, ViewChild } from '@angular/core';
import { DomSanitizer, SafeUrl } from '@angular/platform-browser';
import { ActivatedRoute } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { AssetService } from 'src/app/services/assets/asset.service';
import { DataEncryptionService } from 'src/app/services/shared/data-encryption.service';
import { TransactionService } from 'src/app/services/transaction/transaction.service';

@Component({
  selector: 'app-nip-summary',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './nip-summary.component.html',
  styleUrl: './nip-summary.component.scss'
})
export class NipSummaryComponent {
 //#region 🔹 Properties

  userAssetTransactionId: number = 0;
  serialNumber: string = '';
  assetAcknowledgeDetails: any = null;
  qrCodeImageUrl: SafeUrl | null = null;
  currentDateTime = new Date();

  //#endregion

  //#region 🔹 Constructor & Injected Services

  constructor(
    private assetService: AssetService,
    private sanitizer: DomSanitizer,
    private toastr: ToastrService,
    private transactionService: TransactionService,
    private route: ActivatedRoute,
    private encryption: DataEncryptionService,
    private cdr: ChangeDetectorRef
  ) { }

  //#endregion

  //#region 🔹 Lifecycle Hooks

  ngOnInit(): void {
    this.handleQueryParams();

  }

  //#endregion

  //#region 🔹 Public Methods



  genrateAssetQRCodeBySerialNumber(serialNumber: string): void {
    this.assetService.genrateAssetQRCodeBySerialNumber(serialNumber).subscribe({
      next: (blob: Blob) => {
        const objectUrl = URL.createObjectURL(blob);
        this.qrCodeImageUrl = this.sanitizer.bypassSecurityTrustUrl(objectUrl);
        this.cdr.detectChanges();
      },
      error: () => {
        this.qrCodeImageUrl = null;
        console.error('Failed to load QR code.');
      }
    });
  }

  getAssetAcknowledgeDetails(userAssetTransactionId: number, serialNumber: string): void {
    this.transactionService.fetchAssetAcknowledgeDetails(userAssetTransactionId, serialNumber).subscribe({
      next: (response) => {
        this.assetAcknowledgeDetails = response.data;
        console.log('Asset Acknowledge Details:', this.assetAcknowledgeDetails);
        this.cdr.detectChanges();
      },
      error: () => this.toastr.error('Data could not be tampered with', 'Validation Error')
    });
  }


  //#endregion

  //#region 🔹 Private Methods

  private handleQueryParams(): void {
    this.route.queryParams.subscribe(params => {
      const encryptedParam = params['data'];

      if (!encryptedParam) return;

      const decryptedData = this.encryption.decryptData(encryptedParam);

      if (decryptedData === null) {
        this.toastr.error('Data could not be tampered with', 'Validation Error');
        this.cdr.detectChanges();
        return;
      }

      this.userAssetTransactionId = +decryptedData.split('#')[0];
      this.serialNumber = decryptedData.split('#')[1];

      if (!isNaN(this.userAssetTransactionId) && this.serialNumber) {
        this.genrateAssetQRCodeBySerialNumber(this.serialNumber);
        this.getAssetAcknowledgeDetails(this.userAssetTransactionId, this.serialNumber);
      }

      this.cdr.detectChanges();
      console.log('Decrypted Serial Number:', decryptedData);
    });
  }

  getStatusClass(status: string | null | undefined): string {
    const normalizedStatus = (status || 'Pending').toLowerCase();

    switch (normalizedStatus) {
      case 'approved':
        return 'text-success fw-bold';
      case 'rejected':
        return 'text-danger fw-bold';
      case 'pending':
      default:
        return 'text-warning fw-bold';
    }
  }

  get maxLengthArray(): number[] {
    const softwareLen = this.assetAcknowledgeDetails?.softwareInventories?.length || 0;
    const accessoryLen = this.assetAcknowledgeDetails?.userAccessoryTransaction?.length || 0;
    const max = Math.max(softwareLen, accessoryLen);
    return Array.from({ length: max });
  }

  //#endregion
}
