import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatInputModule } from '@angular/material/input';
import { Modal } from 'bootstrap';
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';
import { ToastrService } from 'ngx-toastr';
import { DisposalDetailsRequest } from 'src/app/models/dto/logistics/disposal/disposal-details-request';
import { InventoryService } from 'src/app/services/inventory/inventory.service';
import { AssetDisposalService } from 'src/app/services/logistics/asset-disposal.service';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-admin-asset-dispose',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatInputModule,
    MatDatepickerModule,
    MatNativeDateModule,
    BsDatepickerModule
  ],
  templateUrl: './admin-asset-dispose.component.html',
  styleUrl: './admin-asset-dispose.component.scss'
})
export class AdminAssetDisposeComponent implements OnInit {
  constructor(
    private cdr: ChangeDetectorRef,
    private disposalService: AssetDisposalService,
    private toastr: ToastrService
  ) { }

  processType: string = 'ApproveReject';
  disposableAssetList: any[] = [];
  selectedFiles: File[] = [];
  documents: any[] = [];
  selectedRequestNumber: string = '';
  previewImageUrl: string = '';
  assetDisposalForOASList: any[] = [];



  filters = {
    fromDate: null as Date | null,
    toDate: null as Date | null,
    searchTxt: '',
    status: 'Pending',
  };

  ngOnInit(): void {
    this.initializeFilters();
    this.getEligibleAssetsForDisposal();
  }

  //#region 🔹 Process Type Handling
  selectAssetProcess(type: string): void {
    this.processType = type;
    if (this.processType == 'ApproveReject') {
      this.filters.status = 'Pending'
      this.getEligibleAssetsForDisposal();
    } else {
      this.filters.status = 'QuotationUploaded'
      this.getOASCodeApprovalList();
    }
  }
  //#endregion

  //#region 🔹 Filter Initialization & Reset
  private initializeFilters(): void {
    const today = new Date();
    const lastMonth = new Date();
    lastMonth.setMonth(today.getMonth() - 1);
    this.filters.fromDate = lastMonth;
    this.filters.toDate = today;
  }

  async reset(): Promise<void> {
    const result = await Swal.fire({
      title: 'Confirm Reset',
      text: 'Do you want to reset all filters?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes',
      cancelButtonText: 'No',
    });

    if (!result.isConfirmed) return;
    this.initializeFilters();
    this.filters.searchTxt = '';
    this.cdr.detectChanges();
  }
  //#endregion

  //#region Approve/Reject
  //#region 🔹 Fetch & Apply Filters
  getEligibleAssetsForDisposal(): void {
    this.disposalService.fetchDisposalApprovalList(this.filters).subscribe({
      next: (response) => {
        this.disposableAssetList = response.data.map((item: any) => ({
          ...item,
          repairDate: item.repairDate ? new Date(item.repairDate).toISOString().split('T')[0] : null,
          inspectionDate: item.inspectionDate ? new Date(item.inspectionDate).toISOString().split('T')[0] : null,
          selected: false,
        }));
        this.cdr.detectChanges();
      },
      error: () => this.toastr.error('Failed to fetch repair requests'),
    });
  }

  applyFilteredItems(): void {
    if (this.processType == 'ApproveReject') {
      this.getEligibleAssetsForDisposal();
    } else {
      this.getOASCodeApprovalList();
    }
  }
  //#endregion

  //#region 🔹 Selection & File Handling

  toggleAll(event: Event): void {
    const checked = (event.target as HTMLInputElement).checked;
    if (this.processType === 'ApproveReject') {
      this.disposableAssetList.forEach((item) => (item.selected = checked));
    } else {
      this.assetDisposalForOASList.forEach(s => s.selected = checked);
    }
  }


  onFilesSelected(event: any): void {
    this.selectedFiles = Array.from(event.target.files);
  }
  //#endregion

  //#region 🔹 Disposal Request Submission
  async submitDisposalRequest(): Promise<void> {
    const selectedItems = this.disposableAssetList.filter((x) => x.selected);

    if (selectedItems.length === 0) {
      this.toastr.warning('Please select at least one asset to submit.');
      return;
    }

    const metaData = selectedItems.map((item) => ({
      id: 0,
      assetInventoryId: item.id,
      toWarehouseId: item.toWarehouseId ?? 0,
      remarks: item.remarks ?? '',
    }));

    const request: DisposalDetailsRequest = { metaData, files: this.selectedFiles };

    const result = await Swal.fire({
      title: 'Are you sure?',
      text: 'Do you want to submit the disposal request?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes',
      cancelButtonText: 'Cancel',
    });

    if (!result.isConfirmed) return;

    try {
      const { isSucceeded, message } = await this.disposalService.submitDisposalRequest(request);
      if (isSucceeded) {
        this.toastr.success(message, 'Success');
        this.selectedFiles = [];
        this.getEligibleAssetsForDisposal();
      } else {
        this.toastr.error(message ?? 'Submission failed.');
      }
    } catch {
      this.toastr.error('Something went wrong while submitting request.');
    }
  }
  //#endregion

  //#region 🔹 Approve / Reject Processing
  async processDisposalRequest(action: 'Approve' | 'Reject'): Promise<void> {
    const selectedItems = this.disposableAssetList.filter(item => item.selected);

    if (selectedItems.length === 0) {
      this.toastr.warning('Please select at least one asset.', 'Warning');
      return;
    }

    const metaData = selectedItems.map((item: any) => ({
      id: item.id,
      assetInventoryId: item.assetInventoryId,
      remarks: item.remarks ?? ''
    }));

    const payload = {
      action: action,
      assetDisposalItems: metaData
    };

    const result = await Swal.fire({
      title: `${action} Request`,
      text: `Do you want to ${action.toLowerCase()} the selected disposal request(s)?`,
      icon: action === 'Approve' ? 'success' : 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes',
      cancelButtonText: 'Cancel'
    });

    if (!result.isConfirmed) return;

    try {
      const response = await this.disposalService.processDisposalRequest(payload);

      if (response?.isSucceeded) {
        this.toastr.success(`Request ${action.toLowerCase()}ed successfully!`, 'Success');
        // 🔹 Refresh list
        this.getEligibleAssetsForDisposal();
      } else {
        this.toastr.error(response?.message || `Failed to ${action.toLowerCase()} the request.`, 'Error');
      }
    } catch (error) {
      console.error(`Error while processing disposal request (${action}):`, error);
      this.toastr.error(`An error occurred while processing the request.`, 'Error');
    }
  }

  //#endregion

  //#region 🔹 Document Handling & Preview
  openRequestDetails(item: any): void {
    if (!item.hasDocuments) return;
    this.selectedRequestNumber = item.requestNumber;
    this.disposalService.getRequestDocuments(item.requestNumber).subscribe({
      next: (response) => {
        this.documents = response.data;
        this.showModal('documentModal');
        this.cdr.detectChanges();

      },
      error: () => this.toastr.error('Failed to fetch documents'),
    });
  }
  //#endregion
  //#endregion


  //#region Update OAS Code
  getOASCodeApprovalList(): void {
    this.disposalService.fetchOASCodeApprovalList(this.filters).subscribe({
      next: (response) => {
        this.assetDisposalForOASList = response.data.map((item: any) => ({
          ...item,
          selected: false,
        }));
        this.cdr.detectChanges();
      },
      error: () => this.toastr.error('Failed to fetch repair requests'),
    });
  }
  openQuotationDocuments(item: any): void {
    if (!item.hasDocuments) return;
    this.selectedRequestNumber = item.requestNumber;
    this.disposalService.getRequestQuotationDocuments(item.requestNumber).subscribe({
      next: (response) => {
        this.documents = response.data;
        this.showModal('documentModal');
        this.cdr.detectChanges();
      },
      error: () => this.toastr.error('Failed to fetch documents'),
    });
  }





 async updateOASCode() {
  const selectedItems = this.assetDisposalForOASList.filter(item => item.selected);

  if (selectedItems.length === 0) {
    this.toastr.warning('Please select at least one asset.', 'Warning');
    return;
  }

  const result = await Swal.fire({
    title: 'Update OAS Code',
    text: 'Please enter the new OAS Code:',
    input: 'text',
    inputPlaceholder: 'Enter OAS Code',
    showCancelButton: true,
    confirmButtonText: 'Update',
    cancelButtonText: 'Cancel',
    allowOutsideClick: false,
    didOpen: () => {
      const confirmBtn = Swal.getConfirmButton();
      const inputEl = Swal.getInput();

      if (confirmBtn) confirmBtn.disabled = true;

      inputEl?.addEventListener('input', (e: any) => {
        const target = e.target as HTMLInputElement;
        target.value = target.value.toUpperCase(); // 🔹 Convert to uppercase
        if (confirmBtn) confirmBtn.disabled = !target.value.trim();
      });
    },
    preConfirm: (value) => {
      if (!value.trim()) {
        Swal.showValidationMessage('OAS Code cannot be empty!');
        return false;
      }
      return value.trim().toUpperCase(); // ensure uppercase on confirm
    }
  });

  // 🧩 Handle confirmation
  if (result.isConfirmed && result.value) {
    const newOASCode = result.value;
    console.log('Entered OAS Code:', newOASCode, selectedItems);

    const payload = selectedItems.map((item: any) => ({
      id: item.id,
      oasCode: newOASCode, // ✅ consistent naming
    }));

    try {
      const response = await this.disposalService.updateOASCode(payload);

      if (response?.isSucceeded) {
        this.toastr.success(response.message, 'Success');
        this.getOASCodeApprovalList();
      } else {
        this.toastr.error(response?.message || 'Failed to update OAS Code.', 'Error');
      }
    } catch (error) {
      this.toastr.error('Something went wrong while updating OAS Code.', 'Error');
      console.error(error);
    }
  }
  
}






  //#endregion

  showModal(id: string): void {
    const modalEl = document.getElementById(id);
    if (modalEl) new Modal(modalEl, { backdrop: true }).show();
  }

  openImagePreview(fileUrl: string): void {
    this.previewImageUrl = fileUrl;
    this.showModal('imagePreviewModal');
  }
  //#endregion
}
