import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatInputModule } from '@angular/material/input';
import { Router } from '@angular/router';
import { Modal } from 'bootstrap';
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';
import { ToastrService } from 'ngx-toastr';
import { IAsset } from 'src/app/models/dto/assets/asset';
import { AssetService } from 'src/app/services/assets/asset.service';
import { AssetAmortizationService } from 'src/app/services/logistics/asset-amortization.service';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-request-amortization',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatInputModule,
    MatDatepickerModule,
    MatNativeDateModule,
    BsDatepickerModule

  ],
  templateUrl: './request-amortization.component.html',
  styleUrl: './request-amortization.component.scss'
})
export class RequestAmortizationComponent implements OnInit {

  public assets: IAsset[];
  public selectedAsset: any[] = [];
  existingAssets: any[] = [];
  selectedAssetId: 0;
  filteredDetails: any[] = [];
  filters = {
    fromDate: null as Date | null,
    toDate: null as Date | null,
    status: 'Pending',
    searchTxt: ''
  };


  constructor(
    private cdr: ChangeDetectorRef,
    private router: Router,
    private assetService: AssetService,
    private toastr: ToastrService,
    private amortizationService: AssetAmortizationService,


  ) { }


  ngOnInit(): void {
    this.selectedAssetId = 0;
    this.getFilteredItems();
    this.getAssetsByUserContext();
  }

  async getAssetsByUserContext() {
    this.assets = [];
    this.assetService.fetchAssetsByUserContext().subscribe({
      next: (response) => {
        this.assets = response.data.map((item: any) => ({
          ...item,
          quantity: 1
        }));
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching brands:', err);
      },
    });


  }

  onAddClick() {
    const id = Number(this.selectedAssetId);
    if (!id || id === 0) {
      this.toastr.warning('Please select an asset.', 'Warning');
      return;
    }
    const selectedAsset = this.assets.find(a => a.id === id);
    if (!selectedAsset) {
      this.toastr.warning('Invalid asset selection.', 'Warning');
      return;
    }
    if (this.selectedAsset.some(a => a.id === id)) {
      this.toastr.warning('This asset is already added.', 'Warning');
      return;
    }
    this.selectedAsset.push(selectedAsset);
  }

  async removeAsset(asset: any) {
    const result = await Swal.fire({
      title: 'Are you sure?',
      text: `Do you want to remove ${asset.name}?`,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes, Remove',
      cancelButtonText: 'Cancel',
    });


    if (result.isConfirmed) {
      this.selectedAsset = this.selectedAsset.filter(a => a.id !== asset.id);
    }
    this.cdr.detectChanges();
  }
  remarks: string;

  async submit() {
    if (!this.remarks || this.remarks.trim() === '') {
      this.toastr.warning('Remarks required.', 'Warning');
      return;
    }
    const result = await Swal.fire({
      title: 'Are you sure?',
      text: 'Are you sure you want to submit this request?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes, Submit',
      cancelButtonText: 'Cancel',
      reverseButtons: true
    });
    if (result.isConfirmed) {
      let payload = {
        assetItems: this.selectedAsset.map(a => ({
          assetId: a.id,
          quantity: a.quantity
        })),
        remarks: this.remarks   // textarea ka value
      };
      const response = await this.amortizationService.executeManageAmortizationRequest(payload);
      const { isSucceeded, message, data } = response;
      this.existingAssets = data;
      if (isSucceeded) {
        this.selectedAsset = [];
        this.remarks = '';
        this.toastr.success(message, 'Success');
        this.getFilteredItems();
      } else {
        this.toastr.error(message ?? 'Submission failed.', 'Error');
      }
      this.cdr.detectChanges();
    }
  }

  openDetails(): void {
    const modalEl = document.getElementById('existingRequestPendingData');
    if (modalEl) {
      const modal = new Modal(modalEl, { backdrop: true });
      document.body.appendChild(modalEl);
      modal.show();
    }
  }
  getFilteredItems(): void {
    this.filteredDetails = [];

    this.amortizationService.getFilteredDetails(this.filters).subscribe({
      next: (response) => {
        if (response?.data) {
          this.filteredDetails = response.data.map((item: any) => ({
            ...item,
            selected: false,
            isAmortization: item.isAmortized,
            approverRemarks: ''
          }));
        }
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching transfer details:', err);
        this.toastr.error('Failed to fetch transfer details');
      }
    });
  }
}
