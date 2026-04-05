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
import { DisposalDetailsRequest } from 'src/app/models/dto/logistics/disposal/disposal-details-request';
import { VendorMasterReqDto } from 'src/app/models/dto/vendors/vendorMasterReqDto';
import { AssetService } from 'src/app/services/assets/asset.service';
import { AssetAmortizationService } from 'src/app/services/logistics/asset-amortization.service';
import { VendorService } from 'src/app/services/vendors/vendor.service';
import Swal from 'sweetalert2';
import { MoveAssetComponent } from "../move-asset/move-asset.component";

@Component({
  selector: 'app-oas-po-docs',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatInputModule,
    MatDatepickerModule,
    MatNativeDateModule,
    BsDatepickerModule,
    MoveAssetComponent
  ],
  templateUrl: './oas-po-docs.component.html',
  styleUrl: './oas-po-docs.component.scss'
})
export class OasPoDocsComponent {


  //#region 🔹 Properties
  filteredDetails: any[] = [];
  today: string = new Date().toISOString().split('T')[0];
  selectedFiles: File[] = [];
  previewImageUrl: string = '';
  documents: any[] = [];
  selectedRequestNumber: string = '';
  vendors: VendorMasterReqDto[] = [];
  OASCode: string = '';
  VendorId: number = 0;
  Amount: number = 0;
  Installment: number = 0;
  selectedAsset: any;
  filters = {
    fromDate: null as Date | null,
    toDate: null as Date | null,
    isAmortized: null as number | null,
    status: 'Pending',
    searchTxt: ''
  };
  //#endregion

  //#region 🔹 Constructor
  constructor(
    private cdr: ChangeDetectorRef,
    private router: Router,
    private toastr: ToastrService,
    private amortizationService: AssetAmortizationService,
    private vendorService: VendorService,

  ) { }
  //#endregion

  //#region 🔹 Init
  ngOnInit(): void {
    this.initializeFilters();
    this.getFilteredItems();
    this.getActiveVendors();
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

  applyFilteredItems(): void {
    this.getFilteredItems();
  }
  public async getActiveVendors(): Promise<void> {
    this.vendors = [];
    this.vendorService.fatchActiveVendors().subscribe({
      next: (response) => {
        if (response?.data) {
          this.vendors = response.data;
          this.cdr.detectChanges();
        }
      },
      error: (err) => console.error("Error fetching vendors:", err),
    });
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
      this.filters.status = 'Pending';

      if (action = 'filteredRMItems') {
        this.filteredDetails = [];
        this.getFilteredItems();
      }

      this.cdr.detectChanges();
    }
  }

  onStatusChange(value: any) {
    console.log("Status Changed:", value);
    this.getFilteredItems();
  }
  //#endregion

  //#region 🔹 Fetch Data
  getFilteredItems(): void {
    this.filteredDetails = [];

    this.amortizationService.getAssetsWithUploadedQuotationsAsync(this.filters).subscribe({
      next: (response) => {
        if (response?.data) {
          this.filteredDetails = response.data.map((item: any) => ({
            ...item,
            selected: false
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
  //#endregion

  //#region 🔹 Export


  toggleAll(event: Event): void {
    const checked = (event.target as HTMLInputElement).checked;
    this.filteredDetails.forEach(s => (s.selected = checked));
  }
  //#endregion


  //#region 🔹 Document Upload/Delete
  async onFileSelected(event: Event, data: any) {
    const input = event.target as HTMLInputElement;

    if (input.files?.length) {
      const response = await this.amortizationService.uploadAmortizationDocument(
        input.files,
        data.id
      );

      if (response.isSucceeded) {
        this.getFilteredItems();
        this.toastr.success(response.message, 'Success');
      } else {
        this.toastr.error(response.message, 'Error');
      }
    }

    input.value = '';
  }

  deleteQuatationDocuments(detailId: number) {
    Swal.fire({
      title: 'Delete Document?',
      text: 'Are you sure you want to delete this quotation document? This action cannot be undone.',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes, delete it!',
      cancelButtonColor: "#d33",
      cancelButtonText: 'No, cancel'
    }).then(async (result) => {
      if (result.isConfirmed) {
        const res = await this.amortizationService.deleteQuatationDocuments(detailId);

        if (res.isSucceeded) {
          this.toastr.success(res.message, 'Success!');
          this.getFilteredItems();
        } else {
          this.toastr.error(res.message, 'Error!');
        }
      }
    });
  }
  //#endregion

  //#region 🔹 Document Viewer / Modals
  onViewFiles(item: any) {
    this.selectedRequestNumber = item.requestNumber;
    this.documents = item.amortizationQuotationDocuments;
    this.showModal('documentModal');
  }

  onViewPurchaseOrderFiles(item: any) {
    this.selectedRequestNumber = item.requestNumber;
    this.documents = item.amortizationPurchaseOrderDocuments;
    this.showModal('documentModal');
  }

  showModal(id: string): void {
    const modalEl = document.getElementById(id);
    if (modalEl) new Modal(modalEl, { backdrop: true }).show();
  }
  closeModal(id: string): void {
    const modalEl = document.getElementById(id);
    if (modalEl) {
      const modal = Modal.getInstance(modalEl) || new Modal(modalEl);
      modal.hide();
    }
  }

  openImagePreview(fileUrl: string): void {
    this.previewImageUrl = fileUrl;
    this.showModal('imagePreviewModal');
  }
  //#endregion
  // #region 🔹 Download Helpers
  download(url: string) {
    const a = document.createElement('a');
    a.href = url;
    a.download = url.split('/').pop()!;
    a.click();
  }

  openPdf(url: string) {
    window.open(url, '_blank');
  }
  // #endregion



  // #region 🔹 Open Update PO Doc Modal
  openupdateOASPODocModel() {
    const selectedItems = this.filteredDetails.filter(item => item.selected);

    if (selectedItems.length === 0) {
      this.toastr.warning('Please select at least one asset to submit.', 'Warning');
      return;
    }

    if (!this.filters.isAmortized) this.Installment = 1;

    this.showModal('updateOASPODoc');
  }

  onFilesSelected(event: any) {
    this.selectedFiles = Array.from(event.target.files);
  }
  // #endregion



  // #region 🔹 Submit Purchase Order
  async submitAmortizationPurchaseOrder(): Promise<void> {

    if (!this.OASCode?.trim()) {
      this.toastr.warning('Please enter OAS Code.', 'Warning');
      return;
    }

    if (!this.VendorId || this.VendorId === 0) {
      this.toastr.warning('Please select a vendor.', 'Warning');
      return;
    }

    if (!this.selectedFiles || this.selectedFiles.length === 0) {
      this.toastr.warning('Please upload Purchase Order files.', 'Warning');
      return;
    }

    if (!this.Amount || this.Amount <= 0) {
      this.toastr.warning('Please enter a valid Amount.', 'Warning');
      return;
    }

    if (this.filters.isAmortized && (!this.Installment || this.Installment <= 0)) {
      this.toastr.warning('Please enter a valid Installment count.', 'Warning');
      return;
    }

    const selectedItems = this.filteredDetails.filter(x => x.selected);
    if (selectedItems.length === 0) {
      this.toastr.warning('Please select at least one asset to submit.', 'Warning');
      return;
    }

    const metaData = selectedItems.map(item => ({
      DetailId: item.id,
      OASCode: this.OASCode,
      VendorId: this.VendorId,
      Amount: this.Amount,
      Installment: this.Installment
    }));

    const request: DisposalDetailsRequest = {
      metaData,
      files: this.selectedFiles
    };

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
      const response = await this.amortizationService.submitAmortizationPurchaseOrder(request);
      const { isSucceeded, message } = response;

      if (isSucceeded) {
        this.toastr.success(message, 'Success');
        this.resetFormAfterSubmit();
      } else {
        this.toastr.error(message ?? 'Submission failed.', 'Error');
      }

      this.cdr.detectChanges();

    } catch (error) {
      console.error('Submit Error:', error);
      this.toastr.error('Something went wrong while submitting request.', 'Error!');
    }
  }
  // #endregion



  // #region 🔹 Reset Form After Submit
  resetFormAfterSubmit() {
    this.OASCode = '';
    this.VendorId = 0;
    this.Amount = 0;
    this.Installment = 0;
    this.selectedFiles = [];
    this.filteredDetails.forEach(i => i.selected = false);
    this.closeModal('updateOASPODoc');

    const fileInput = document.getElementById('fileInputPO') as HTMLInputElement;
    if (fileInput) fileInput.value = '';

    this.getFilteredItems();
  }

  deleteDocument(_t164: any) {
    throw new Error('Method not implemented.');
  }
  // #endregion



  // #region 🔹 Installment Form Object
  installmentForm = {
    detailId: 0,
    asset: '',
    amount: 0,
    installment: 0,
    paidInstallments: 0,
    perInstallmentAmount: 0,
    nextInstallmentNo: 0,
    paymentDate: '',
    remarks: '',
  };
  // #endregion



  // #region 🔹 Open Installment Modal
  openPayInstallmentModal(item: any) {
    if (!item) return;

    this.selectedAsset = item;

    const installments = item.assetAmortizationInstallments || [];
    const paidInstallments = installments.filter((x: any) => x.status === 'Paid').length;

    const totalAmount = Number(item.amount) || 0;
    const totalInstallments = Number(item.installment) || 1;

    const perInstallmentAmount =
      totalInstallments > 0 ? Number((totalAmount / totalInstallments).toFixed(2)) : 0;

    this.installmentForm = {
      detailId: item.id,
      asset: item.asset,
      amount: totalAmount,
      installment: totalInstallments,
      paidInstallments: paidInstallments,
      perInstallmentAmount: perInstallmentAmount,
      nextInstallmentNo: paidInstallments + 1,
      paymentDate: new Date().toISOString().slice(0, 10),
      remarks: ''
    };

    this.showModal('payInstallmentModal');
  }
  // #endregion



  // #region 🔹 Submit Installment
  async submitInstallment() {


    if (!this.installmentForm.paymentDate) {
      this.toastr.warning("Please select payment date.");
      return;
    }

    const result = await Swal.fire({
      title: 'Confirm Payment',
      text: `Do you want to submit installment #${this.installmentForm.nextInstallmentNo} payment of ₹${this.installmentForm.perInstallmentAmount}?`,
      icon: 'question',
      showCancelButton: true,
      confirmButtonText: 'Yes, Submit Payment',
      cancelButtonText: 'Cancel'
    });

    if (!result.isConfirmed) return;
    let payload = {
      detailId: this.installmentForm.detailId,
      installmentDate: this.installmentForm.paymentDate,
      paidAmount: this.installmentForm.perInstallmentAmount,
      remarks: this.installmentForm.remarks
    }

    const response = await this.amortizationService.manageAssetAmortizationInstallment(payload);
    const { isSucceeded, message } = response;

    if (isSucceeded) {
      this.closeModal('payInstallmentModal');
      this.getFilteredItems();
      this.toastr.success(message, 'Success');
    } else {
      this.toastr.error(message ?? 'Submission failed.', 'Error');
    }

    this.cdr.detectChanges();
  }
  // #endregion



  // #region 🔹 Move Asset Modal
  selectedItemForMove: any = null;

  openMoveInstallmentModal(item: any) {
    this.selectedItemForMove = item;
    setTimeout(() => {
      this.showModal('moveAssetModal');
    });
  }
  // #endregion



  // #region 🔹 Helpers
  sum(list: any[], field: string) {
    return (list || []).reduce((t, a) => t + (a[field] || 0), 0);
  }
  // #endregion

  // //#region 🔹 Download Helpers
  // download(url: string) {
  //   const a = document.createElement('a');
  //   a.href = url;
  //   a.download = url.split('/').pop()!;
  //   a.click();
  // }

  // openPdf(url: string) {
  //   window.open(url, '_blank');
  // }
  // //#endregion



  // openupdateOASPODocModel() {
  //   const selectedItems = this.filteredDetails.filter(item => item.selected);
  //   if (selectedItems.length === 0) {
  //     this.toastr.warning('Please select at least one asset to submit.', 'Warning');
  //     return;
  //   }
  //   if (!this.filters.isAmortized)
  //     this.Installment = 1;

  //   this.showModal('updateOASPODoc');

  // }
  // onFilesSelected(event: any) {
  //   this.selectedFiles = Array.from(event.target.files);
  // }

  // async submitAmortizationPurchaseOrder(): Promise<void> {

  //   // 🔹 Validate OAS Code
  //   if (!this.OASCode?.trim()) {
  //     this.toastr.warning('Please enter OAS Code.', 'Warning');
  //     return;
  //   }

  //   // 🔹 Validate Vendor
  //   if (!this.VendorId || this.VendorId === 0) {
  //     this.toastr.warning('Please select a vendor.', 'Warning');
  //     return;
  //   }

  //   // 🔹 Validate Files
  //   if (!this.selectedFiles || this.selectedFiles.length === 0) {
  //     this.toastr.warning('Please upload Purchase Order files.', 'Warning');
  //     return;
  //   }

  //   // 🔹 Validate Amount
  //   if (!this.Amount || this.Amount <= 0) {
  //     this.toastr.warning('Please enter a valid Amount.', 'Warning');
  //     return;
  //   }

  //   // 🔹 Validate Installment
  //   if (this.filters.isAmortized && (!this.Installment || this.Installment <= 0)) {
  //     this.toastr.warning('Please enter a valid Installment count.', 'Warning');
  //     return;
  //   }

  //   // 🔹 Validate Selected Assets
  //   const selectedItems = this.filteredDetails.filter(x => x.selected);
  //   if (selectedItems.length === 0) {
  //     this.toastr.warning('Please select at least one asset to submit.', 'Warning');
  //     return;
  //   }

  //   // 🔹 Prepare Metadata
  //   const metaData = selectedItems.map(item => ({
  //     DetailId: item.id,
  //     OASCode: this.OASCode,
  //     VendorId: this.VendorId,
  //     Amount: this.Amount,
  //     Installment: this.Installment
  //   }));

  //   const request: DisposalDetailsRequest = {
  //     metaData,
  //     files: this.selectedFiles
  //   };

  //   // 🔹 Confirmation dialog
  //   const result = await Swal.fire({
  //     title: 'Are you sure?',
  //     text: 'Do you want to upload Quotation?',
  //     icon: 'warning',
  //     showCancelButton: true,
  //     confirmButtonText: 'Yes',
  //     cancelButtonText: 'Cancel'
  //   });

  //   if (!result.isConfirmed) return;

  //   // 🔹 API Call
  //   try {
  //     const response = await this.amortizationService.submitAmortizationPurchaseOrder(request);
  //     const { isSucceeded, message } = response;

  //     if (isSucceeded) {
  //       this.toastr.success(message, 'Success');
  //       this.resetFormAfterSubmit(); // optional
  //     } else {
  //       this.toastr.error(message ?? 'Submission failed.', 'Error');
  //     }

  //     this.cdr.detectChanges();

  //   } catch (error) {
  //     console.error('Submit Error:', error);
  //     this.toastr.error('Something went wrong while submitting request.', 'Error!');
  //   }
  // }
  // resetFormAfterSubmit() {
  //   this.OASCode = '';
  //   this.VendorId = 0;
  //   this.Amount = 0;
  //   this.Installment = 0;
  //   this.selectedFiles = [];
  //   this.filteredDetails.forEach(i => i.selected = false);
  //   this.closeModal('updateOASPODoc');
  //   const fileInput = document.getElementById('fileInputPO') as HTMLInputElement;
  //   if (fileInput) fileInput.value = '';
  //   this.getFilteredItems();
  // }
  // deleteDocument(_t164: any) {
  //   throw new Error('Method not implemented.');
  // }


  // installmentForm = {
  //   detailId: 0,
  //   asset: '',
  //   amount: 0,
  //   installment: 0,
  //   paidInstallments: 0,
  //   perInstallmentAmount: 0,
  //   nextInstallmentNo: 0,
  //   paymentDate: '',
  //   remarks: '',
  // };


  // openPayInstallmentModal(item: any) {
  //   if (!item) return;

  //   this.selectedAsset = item;

  //   const installments = item.assetAmortizationInstallments || [];

  //   // ✔ Count only PAID installments
  //   const paidInstallments = installments.filter((x: any) => x.status === 'Paid').length;

  //   // ✔ Total amount & installments
  //   const totalAmount = Number(item.amount) || 0;
  //   const totalInstallments = Number(item.installment) || 1;

  //   // ✔ Per installment amount (rounded)
  //   const perInstallmentAmount = totalInstallments > 0
  //     ? Number((totalAmount / totalInstallments).toFixed(2))
  //     : 0;

  //   // ✔ Build form object
  //   this.installmentForm = {
  //     detailId: item.id,
  //     asset: item.asset,
  //     amount: totalAmount,
  //     installment: totalInstallments,
  //     paidInstallments: paidInstallments,
  //     perInstallmentAmount: perInstallmentAmount,
  //     nextInstallmentNo: paidInstallments + 1,
  //     paymentDate: new Date().toISOString().slice(0, 10),
  //     remarks: ''
  //   };

  //   this.showModal('payInstallmentModal');
  //   console.log("Installments:", installments);
  // }




  // async submitInstallment() {

  //   if (!this.installmentForm.paymentDate) {
  //     this.toastr.warning("Please select payment date.");
  //     return;
  //   }
  //   let payload = {
  //     detailId: this.installmentForm.detailId,
  //     installmentDate: this.installmentForm.paymentDate,
  //     paidAmount: this.installmentForm.perInstallmentAmount,
  //     remarks: this.installmentForm.remarks
  //   }
  //   const response = await this.amortizationService.manageAssetAmortizationInstallment(payload);
  //   const { isSucceeded, message } = response;
  //   if (isSucceeded) {
  //     this.closeModal('payInstallmentModal');
  //     this.getFilteredItems()
  //     this.toastr.success(message, 'Success');
  //   } else {
  //     this.toastr.error(message ?? 'Submission failed.', 'Error');
  //   }
  //   this.cdr.detectChanges();
  // }
  // selectedItemForMove: any = null;

  // openMoveInstallmentModal(item: any) {
  //   this.selectedItemForMove = item;
  //   setTimeout(() => {
  //     this.showModal('moveAssetModal');
  //   });

  // }
  // sum(list: any[], field: string) {
  //   return (list || []).reduce((t, a) => t + (a[field] || 0), 0);
  // }
}