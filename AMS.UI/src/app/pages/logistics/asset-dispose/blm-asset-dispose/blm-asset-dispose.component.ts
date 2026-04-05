import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, ElementRef, OnInit, QueryList, ViewChildren } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatInputModule } from '@angular/material/input';
import { Router } from '@angular/router';
import { Modal } from 'bootstrap';
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';
import { ToastrService } from 'ngx-toastr';
import { Category } from 'src/app/models/dto/categories/category';
import { DisposalDetailsRequest } from 'src/app/models/dto/logistics/disposal/disposal-details-request';
import { CategoryService } from 'src/app/services/category/category.service';
import { InventoryService } from 'src/app/services/inventory/inventory.service';
import { AssetDisposalService } from 'src/app/services/logistics/asset-disposal.service';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-blm-asset-dispose',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatInputModule,
    MatDatepickerModule,
    MatNativeDateModule,
    BsDatepickerModule
  ],
  templateUrl: './blm-asset-dispose.component.html',
  styleUrl: './blm-asset-dispose.component.scss'
})
export class BlmAssetDisposeComponent implements OnInit {

  //#region 🔹 Properties
  processType: string = 'DisposalRequest';
  categories: Category[] = [];
  categoryId: number = 0;
  requestDetails: any[] = [];
  filteredDetails: any[] = [];
  selectedFiles: File[] = [];
  message?: string;
  today: string = new Date().toISOString().split('T')[0];
  disposableAssetList: any[] = [];
  assetDisposalForQuotationUploadList: any[] = [];
  finalAssetDisposalList: any[] = [];
  selectedFinalAssetDisposalList: any[] = [];

  selectedRequestNumber: string = '';
  documents: any[] = [];
  previewImageUrl: string = '';

  filters = {
    fromDate: null as Date | null,
    toDate: null as Date | null,
    status: 'Approved',
    searchTxt: ''
  };
  //#endregion

  //#region 🔹 Constructor
  constructor(
    private cdr: ChangeDetectorRef,
    private categoryService: CategoryService,
    private disposalService: AssetDisposalService,
    private toastr: ToastrService,
    private inventory: InventoryService,
    private router: Router
  ) { }
  //#endregion

  //#region 🔹 Lifecycle
  ngOnInit(): void {
    this.initializeFilters();
    this.loadCategories();
  }
  //#endregion

  //#region 🔹 Process Selection
  selectAssetProcess(assetProcess: string): void {
    this.processType = assetProcess;
    this.selectedFiles = [];
    if (assetProcess == 'ToBeDispose') {
      this.getAssetsReadyForFinalDisposal();
    }
    this.cdr.detectChanges();
  }
  //#endregion

  //#region 🔹 Filters
  private initializeFilters(): void {
    const today = new Date();
    const lastMonth = new Date();
    lastMonth.setMonth(today.getMonth() - 1);

    this.filters.fromDate = lastMonth;
    this.filters.toDate = today;
  }

  async reset(action: string = 'filteredRMItems'): Promise<void> {
    const result = await Swal.fire({
      title: 'Confirm Reset',
      text: 'Do you want to reset all filters?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes',
      cancelButtonText: 'No'
    });

    if (result.isConfirmed) {
      this.initializeFilters();
      this.filters.searchTxt = '';
      if (action === 'filteredRMItems') this.filteredDetails = [];
      this.cdr.detectChanges();
    }
  }
  //#endregion

  //#region 🔹 Category Handling
  private loadCategories(): void {
    this.categoryService.fatchCategories().subscribe({
      next: (response) => {
        this.categories = response.data ?? [];
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching categories:', err);
        this.toastr.error('Failed to load categories', 'Error!');
      },
    });
  }

  onCategoryChange(event: Event): void {
    const selectElement = event.target as HTMLSelectElement;
    const selectedText = selectElement.options[selectElement.selectedIndex].text;
    this.getDetails([selectedText]);
  }
  //#endregion

  //#region 🔹 Asset Details
  async getDetails(identifiers: string[]): Promise<void> {
    this.requestDetails = [];
    try {
      const response = await this.inventory.fatchEligibleAssetsFordisposal(identifiers);
      if (response.isSucceeded) {
        this.message = `Total assets found: ${response.data.length}`;
        this.requestDetails = response.data.map((item: any) => ({
          ...item,
          toWarehouseId: 0,
          selected: false,
          remarks: '',
        }));
      } else {
        this.toastr.error(response.message, 'Error!');
      }
      this.cdr.detectChanges();
    } catch (error) {
      console.error('Error fetching asset details:', error);
      this.toastr.error('Something went wrong while fetching details.', 'Error!');
    }
  }

  toggleAll(event: Event): void {

    const checked = (event.target as HTMLInputElement).checked;
    if (this.processType === 'DisposalRequest') {
      this.requestDetails.forEach(s => s.selected = checked);
    }
    else if (this.processType === 'UploadQuotation') {
      this.assetDisposalForQuotationUploadList.forEach(s => s.selected = checked);
    }
    else {
      this.finalAssetDisposalList.forEach(s => s.selected = checked);
      this.selectedFinalAssetDisposalList = this.finalAssetDisposalList;
    }
    this.cdr.detectChanges();
    //this.isDisabled = !checked;
  }


  toggleSingle(event: Event, data: any): void {
    const checked = (event.target as HTMLInputElement).checked;

    if (checked) {
      // add item (only if not already added)
      if (!this.selectedFinalAssetDisposalList.includes(data)) {
        this.selectedFinalAssetDisposalList.push(data);
      }
    } else {
      // remove item when unchecked
      this.selectedFinalAssetDisposalList =
        this.selectedFinalAssetDisposalList.filter(x => x !== data);
    }

  }
  //#endregion

  //#region 🔹 File Handling
  onFilesSelected(event: any): void {
    const files: FileList = event.target.files;
    this.selectedFiles = Array.from(files);

  }
  //#endregion

  //#region 🔹 Submit Disposal Request
  async submitDisposalRequest(): Promise<void> {

    const selectedItems = this.requestDetails.filter(item => item.selected);

    if (selectedItems.length === 0) {
      this.toastr.warning('Please select at least one asset to submit.', 'Warning');
      return;
    }

    const metaData = selectedItems.map((item: any) => ({
      id: 0,
      assetInventoryId: item.id,
      toWarehouseId: item.toWarehouseId ?? 0,
      remarks: item.remarks ?? ''
    }));

    const request: DisposalDetailsRequest = { metaData, files: this.selectedFiles };

    const result = await Swal.fire({
      title: 'Are you sure?',
      text: 'Do you want to submit the disposal request?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes',
      cancelButtonText: 'Cancel'
    });

    if (!result.isConfirmed) return;

    try {
      const response = await this.disposalService.submitDisposalRequest(request);
      const { isSucceeded, message } = response;

      if (isSucceeded) {
        this.toastr.success(message, 'Success');
        this.selectedFiles = [];
        this.requestDetails = [];
        this.categoryId = 0;
        this.message = '';
      } else {
        this.toastr.error(message ?? 'Submission failed.', 'Error');
      }

      this.cdr.detectChanges();
    } catch (error) {
      console.error('Error submitting disposal request:', error);
      this.toastr.error('Something went wrong while submitting request.', 'Error!');
    }
  }
  //#endregion

  //#region 🔹 Quotation Upload
  applyFilteredItems(): void {
    if (this.processType == 'UploadQuotation') {
      this.getEligibleAssetsForDisposal();
    }
    else {
      this.getAssetsReadyForFinalDisposal();
    }
  }

  getEligibleAssetsForDisposal(): void {
    this.disposalService.fetchDisposalApprovalforUploadQuatation(this.filters).subscribe({
      next: (response) => {
        this.assetDisposalForQuotationUploadList = response.data.map((item: any) => ({
          ...item,
          selected: false,
        }));
        this.cdr.detectChanges();
      },
      error: () => this.toastr.error('Failed to fetch repair requests'),
    });
  }

  async uploadQuotations(): Promise<void> {
    const selectedItems = this.assetDisposalForQuotationUploadList.filter(item => item.selected);

    if (selectedItems.length === 0) {
      this.toastr.warning('Please select at least one asset to submit.', 'Warning');
      return;
    }

    const metaData = selectedItems.map((item: any) => ({ id: item.id }));
    const request: DisposalDetailsRequest = { metaData, files: this.selectedFiles };

    const result = await Swal.fire({
      title: 'Are you sure?',
      text: 'Do you want to upload Quotation?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes',
      cancelButtonText: 'Cancel'
    });

    if (!result.isConfirmed) return;

    try {
      const response = await this.disposalService.submitQuotationRequest(request);
      const { isSucceeded, message } = response;

      if (isSucceeded) {
        this.toastr.success(message, 'Success');
        this.getEligibleAssetsForDisposal();
        this.selectedFiles = [];
        this.requestDetails = [];
        this.categoryId = 0;
        this.message = '';
      } else {
        this.toastr.error(message ?? 'Submission failed.', 'Error');
      }

      this.cdr.detectChanges();
    } catch (error) {
      console.error('Error submitting disposal request:', error);
      this.toastr.error('Something went wrong while submitting request.', 'Error!');
    }
  }
  //#endregion




  getAssetsReadyForFinalDisposal(): void {
    this.disposalService.fetchAssetsReadyForFinalDisposal(this.filters).subscribe({
      next: (response) => {
        this.finalAssetDisposalList = response.data.map((item: any) => ({
          ...item,
          selected: false,
        }));
        this.cdr.detectChanges();
      },
      error: () => this.toastr.error('Failed to fetch repair requests'),
    });
  }

  async proceedToDispose(): Promise<void> {

    const selectedItems = this.finalAssetDisposalList.filter(item => item.selected);

    if (selectedItems.length === 0) {
      this.toastr.warning('Please select at least one asset to submit.', 'Warning');
      return;
    }

    const metaData = selectedItems.map((item: any) => ({ id: item.id, assetInventoryId: item.assetInventoryId, remarks: item.remarks }));
    const request: DisposalDetailsRequest = { metaData, files: this.selectedFiles };

    const result = await Swal.fire({
      title: 'Are you sure?',
      text: 'Do you want to submit the disposal request?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes',
      cancelButtonText: 'Cancel'
    });

    if (!result.isConfirmed) return;
    try {
      const response = await this.disposalService.proceedToDispose(request);
      const { isSucceeded, message } = response;
      if (isSucceeded) {
        this.getAssetsReadyForFinalDisposal();
        this.toastr.success(message, 'Success');
        this.selectedFiles = [];
        this.requestDetails = [];
        this.categoryId = 0;
        this.message = '';
      } else {
        this.toastr.error(message ?? 'Submission failed.', 'Error');
      }
      this.cdr.detectChanges();
    } catch (error) {
      console.error('Error submitting disposal request:', error);
      this.toastr.error('Something went wrong while submitting request.', 'Error!');
    }
  }

  //#region 🔹 Document & Preview Handling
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

  showModal(id: string): void {
    const modalEl = document.getElementById(id);
    if (modalEl) new Modal(modalEl, { backdrop: true }).show();
  }

  openImagePreview(fileUrl: string): void {
    this.previewImageUrl = fileUrl;
    this.showModal('imagePreviewModal');
  }
  //#endregion


  download(url: string) {
    const a = document.createElement('a');
    a.href = url;
    a.download = url.split('/').pop()!;
    a.click();
  }
  openPdf(url: string) {
    window.open(url, '_blank');
  }

  goBack() {
    this.router.navigate(['/logistics/transaction']); // 👉 apne module ka exact home route dalna
  }


}
