import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { AssetVerificationService } from '../asset-verification.service';
import { VerificationAsset } from '../asset-verification.models';

@Component({
  selector: 'app-bcm-asset-verification',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './bcm-asset-verification.component.html',
  styleUrl: './bcm-asset-verification.component.scss'
})
export class BcmAssetVerificationComponent implements OnInit {
  verificationCycleId = 0;
  assets: VerificationAsset[] = [];
  statusOptions = [
    { label: 'Available', value: 2 },
    { label: 'Working', value: 3 },
    { label: 'Damaged', value: 4 },
    { label: 'Not Working', value: 5 },
    { label: 'Stolen', value: 6 }
  ];

  constructor(
    private verificationService: AssetVerificationService,
    private toastr: ToastrService,
    private chr: ChangeDetectorRef,
  ) { }

  ngOnInit(): void {
    this.loadAssets();
  }

  async loadAssets(): Promise<void> {
    this.verificationService.getAssets(this.verificationCycleId).subscribe({
      next: (response) => {
        this.assets = response.body ?? [];
        this.verificationCycleId = this.assets[0]?.verificationCycleId ?? this.verificationCycleId;
        this.chr.detectChanges();
      },
      error: () => this.toastr.error('Unable to load assigned assets.')
    });
  }

  async onDamageImageSelected(asset: VerificationAsset, event: Event): Promise<void> {
    const input = event.target as HTMLInputElement;
    if (!input?.files?.length) {
      return;
    }

    const file = input.files[0];
    try {
      const uploaded = await this.verificationService.uploadDamageImage(asset.assetInventoryId, file);
      asset.damageImagePath = uploaded.filePath;
      this.toastr.success('Damage image uploaded.');
    } catch {
      this.toastr.error('Damage image upload failed.');
    }
  }

  async submit(): Promise<void> {
    if (!this.verificationCycleId) {
      this.toastr.warning('Verification cycle is not available yet.');
      return;
    }

    if (this.assets.length === 0) {
      this.toastr.warning('No assets to submit.');
      return;
    }

    const payload = {
      verificationCycleId: this.verificationCycleId,
      items: this.assets.map((asset) => ({
        assetInventoryId: asset.assetInventoryId,
        verificationStatus: asset.verificationStatus || 2,
        remarks: asset.remarks,
        damageImagePath: asset.damageImagePath
      }))
    };

    try {
      const result = await this.verificationService.submitVerification(payload);
      if (result.isSucceeded) {
        this.toastr.success(result.message || 'Verification submitted successfully.');
        await this.loadAssets();
      } else {
        this.toastr.error(result.message || 'Submission failed.');
      }
    } catch {
      this.toastr.error('Submission failed due to server error.');
    }
  }
}
