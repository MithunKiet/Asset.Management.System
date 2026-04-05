import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { DomSanitizer, SafeUrl } from '@angular/platform-browser';
import { ActivatedRoute } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { firstValueFrom } from 'rxjs';

import { AssetAcknowledgmentStatusRequest } from 'src/app/models/dto/assets/asset-acknowledgment-status-request.dto';
import { AssetService } from 'src/app/services/assets/asset.service';
import { MastersService } from 'src/app/services/masters/masters.service';
import { TransactionService } from 'src/app/services/transaction/transaction.service';

@Component({
  selector: 'app-asset-allocation-approval',
  templateUrl: './asset-allocation-approval.component.html',
  styleUrls: ['./asset-allocation-approval.component.scss']
})
export class AssetAllocationApprovalComponent implements OnInit {

  // #region 🔹 Properties
  assetAcknowledgmentStatusPayload = new AssetAcknowledgmentStatusRequest();
  userAssetTransactionId = 0;
  serialNumber = '';
  assetAcknowledgeDetails: any = null;
  qrCodeImageUrl: SafeUrl | null = null;
  // #endregion

  // #region 🔹 Constructor
  constructor(
    private assetService: AssetService,
    private sanitizer: DomSanitizer,
    private toastr: ToastrService,
    private transactionService: TransactionService,
    private route: ActivatedRoute,
    private cdr: ChangeDetectorRef,
    private mastersService: MastersService
  ) { }
  // #endregion

  // #region 🔹 Lifecycle Hook
  ngOnInit(): void {
    this.handleQueryParams();
  }
  // #endregion

  // #region 🔹 Public Methods
  async handleApproval(isApproved: boolean): Promise<void> {
    const action = isApproved ? 'Approve' : 'Reject';
    this.assetAcknowledgmentStatusPayload.status = isApproved ? 'approved' : 'rejected';
    this.assetAcknowledgmentStatusPayload.remarks = this.assetAcknowledgmentStatusPayload.remarks.trim();

    if (confirm(`Are you sure you want to ${action.toLowerCase()} this asset allocation?`)) {
      const response = await this.transactionService.submitAcknowledgmentStatus(this.assetAcknowledgmentStatusPayload);
      if (response.isSucceeded) {
        this.toastr.success('Asset allocation status updated successfully', 'Success');
      } else {
        this.toastr.error(response.message, 'Error');
      }

      this.cdr.detectChanges();
    }
  }

  // #endregion

  // #region 🔹 Private Methods

  private async handleQueryParams(): Promise<void> {
    this.route.queryParams.subscribe(async (params) => {
      const encryptedParam = params['data'];
      if (!encryptedParam) return;

      try {
        const response = await firstValueFrom(this.mastersService.fetchDecryptedValue(encryptedParam));
        const decryptedValue = response?.decryptedValue;

        if (!decryptedValue) return;

        const [transactionIdStr, serialNumber, targetUserId] = decryptedValue.split('#');
        const transactionId = Number(transactionIdStr);

        this.assetAcknowledgmentStatusPayload.userAssetTransactionId = transactionId;
        this.assetAcknowledgmentStatusPayload.serialNumber = serialNumber;
        this.assetAcknowledgmentStatusPayload.targetUserId = targetUserId;

        console.log('Decrypted Values:', this.assetAcknowledgmentStatusPayload);

        if (!isNaN(transactionId) && serialNumber) {
          this.userAssetTransactionId = transactionId;
          this.serialNumber = serialNumber;
          this.genrateAssetQRCodeBySerialNumber(serialNumber);
          this.getAssetAcknowledgeDetails(transactionId, serialNumber);
          this.cdr.detectChanges();
        }
      } catch (error) {
        console.error('Error decrypting query param:', error);
      }
    });
  }

  private genrateAssetQRCodeBySerialNumber(serialNumber: string): void {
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

  private getAssetAcknowledgeDetails(transactionId: number, serial: string): void {
    this.transactionService.fetchAssetAcknowledgeDetails(transactionId, serial).subscribe({
      next: (response) => {

        this.assetAcknowledgeDetails = response.data;
        this.cdr.detectChanges();
      },
      error: () => {
        this.toastr.error('Data could not be tampered with', 'Validation Error');
      }
    });
  }

  // #endregion
}
