import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { AssetVerificationService } from '../asset-verification.service';
import { VerificationAsset } from '../asset-verification.models';

@Component({
  selector: 'app-bm-asset-verification',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './bm-asset-verification.component.html',
  styleUrl: './bm-asset-verification.component.scss'
})
export class BmAssetVerificationComponent implements OnInit {
  verificationCycleId = 0;
  reviewComments = '';
  assets: VerificationAsset[] = [];

  constructor(
    private verificationService: AssetVerificationService,
    private toastr: ToastrService
  ) { }

  ngOnInit(): void {
    this.loadAssets();
  }

  loadAssets(): void {
    this.verificationService.getAssets(this.verificationCycleId, 1, 200, 'Submitted').subscribe({
      next: (response) => {
        this.assets = (response.body ?? []).map((asset: VerificationAsset) => ({ ...asset, selected: false }));
        this.verificationCycleId = this.assets[0]?.verificationCycleId ?? this.verificationCycleId;
      },
      error: () => this.toastr.error('Unable to load submitted verifications.')
    });
  }

  toggleAll(event: Event): void {
    const checked = (event.target as HTMLInputElement).checked;
    this.assets.forEach((asset) => asset.selected = checked);
  }

  async review(isApproved: boolean): Promise<void> {
    const selectedIds = this.assets.filter((asset) => asset.selected).map((asset) => asset.assetInventoryId);
    if (selectedIds.length === 0) {
      this.toastr.warning('Select at least one asset to review.');
      return;
    }

    try {
      const result = await this.verificationService.reviewVerification({
        verificationCycleId: this.verificationCycleId,
        isApproved,
        comments: this.reviewComments,
        assetInventoryIds: selectedIds
      });

      if (result.isSucceeded) {
        this.toastr.success(result.message || 'Review completed.');
        this.reviewComments = '';
        this.loadAssets();
      } else {
        this.toastr.error(result.message || 'Review failed.');
      }
    } catch {
      this.toastr.error('Review failed due to server error.');
    }
  }
}
