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
import { AssetService } from 'src/app/services/assets/asset.service';
import { AssetAmortizationService } from 'src/app/services/logistics/asset-amortization.service';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-approval-amortization',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatInputModule,
    MatDatepickerModule,
    MatNativeDateModule,
    BsDatepickerModule
  ],
  templateUrl: './approval-amortization.component.html',
  styleUrl: './approval-amortization.component.scss'
})
export class ApprovalAmortizationComponent implements OnInit {

  //#region 🔹 Properties
  filteredDetails: any[] = [];
  today: string = new Date().toISOString().split('T')[0];
  selectedFiles: File[] = [];
  previewImageUrl: string = '';
  documents: any[] = [];
  selectedRequestNumber: string = '';

  filters = {
    fromDate: null as Date | null,
    toDate: null as Date | null,
    status: 'Pending',
    searchTxt: ''
  };
  //#endregion

  //#region 🔹 Constructor
  constructor(
    private cdr: ChangeDetectorRef,
    private router: Router,
    private assetService: AssetService,
    private toastr: ToastrService,
    private amortizationService: AssetAmortizationService
  ) { }
  //#endregion

  //#region 🔹 Init
  ngOnInit(): void {
    this.initializeFilters();
    this.getFilteredItems();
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
  //#endregion

  //#region 🔹 Export
   
  toggleAll(event: Event): void {
    const checked = (event.target as HTMLInputElement).checked;
    this.filteredDetails.forEach(s => (s.selected = checked));
  }
  //#endregion

  //#region 🔹 Approve & Reject
  async submitted(): Promise<void> {


    const payload = this.filteredDetails.filter(x => x.selected).map((item: any) => ({
      detailId: item.id,
      isAmortization: item.isAmortization,
      approverRemarks: item.approverRemarks
    }));




    if (payload.length == 0) {
      this.toastr.warning('Please select at least one record to approve.');
      return;
    }

    const result = await Swal.fire({
      title: 'Confirm Approval',
      text: 'Are you sure you want to approve the selected transfer items?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes, Approve',
      cancelButtonText: 'Cancel'
    });

    if (result.isConfirmed) {





      const response = await this.amortizationService.approveAmortizationDetails(payload);
      const { isSucceeded, message } = response;

      if (isSucceeded) {
        this.toastr.success(message || 'Transfers approved successfully');
        this.getFilteredItems();
      } else {
        this.toastr.error(message || 'Error approving transfers');
      }
    }
  }

  async rejected(): Promise<void> {
    const selectedIds = this.filteredDetails
      .filter(x => x.selected)
      .map(x => x.id);

    if (!selectedIds.length) {
      this.toastr.warning('Please select at least one record to reject.');
      return;
    }

    const result = await Swal.fire({
      title: 'Confirm Rejection',
      text: 'Are you sure you want to reject the selected transfer items?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes, Reject',
      cancelButtonText: 'Cancel',
      confirmButtonColor: '#d33',
      cancelButtonColor: '#3085d6'
    });

    if (result.isConfirmed) {
      const response = await this.amortizationService.rejectAmortizationDetails(selectedIds);
      const { isSucceeded, message } = response;

      if (isSucceeded) {
        this.toastr.success(message || 'Transfers rejected successfully');
        this.getFilteredItems();
      } else {
        this.toastr.error(message || 'Error rejecting transfers');
      }
    }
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

  showModal(id: string): void {
    const modalEl = document.getElementById(id);
    if (modalEl) new Modal(modalEl, { backdrop: true }).show();
  }

  openImagePreview(fileUrl: string): void {
    this.previewImageUrl = fileUrl;
    this.showModal('imagePreviewModal');
  }
  //#endregion

  //#region 🔹 Download Helpers
  download(url: string) {
    const a = document.createElement('a');
    a.href = url;
    a.download = url.split('/').pop()!;
    a.click();
  }

  openPdf(url: string) {
    window.open(url, '_blank');
  }
  //#endregion
}

// export class ApprovalAmortizationComponent implements OnInit {

//   filteredDetails: any[] = [];
//   today: string = new Date().toISOString().split('T')[0];
//   selectedFiles: File[] = [];
//   filters = {
//     fromDate: null as Date | null,
//     toDate: null as Date | null,
//     status: 'Pending',
//     searchTxt: ''
//   };
//   previewImageUrl: string = '';
//   documents: any[] = [];

//   selectedRequestNumber: string = '';

//   constructor(
//     private cdr: ChangeDetectorRef,
//     private router: Router,
//     private assetService: AssetService,
//     private toastr: ToastrService,
//     private amortizationService: AssetAmortizationService,


//   ) { }
//   ngOnInit(): void {
//     this.initializeFilters();
//     this.getFilteredItems();
//   }


//   applyFilteredItems(): void {
//     this.getFilteredItems();
//   }
//   private initializeFilters(): void {
//     const today = new Date();
//     const lastMonth = new Date();
//     lastMonth.setMonth(today.getMonth() - 1);

//     this.filters.fromDate = lastMonth;
//     this.filters.toDate = today;
//   }

//   async reset(action: string = 'filteredRMItems'): Promise<void> {
//     const result = await Swal.fire({
//       title: 'Confirm Reset',
//       text: 'Do you want to reset all filters?',
//       icon: 'warning',
//       showCancelButton: true,
//       confirmButtonText: 'Yes',
//       cancelButtonText: 'No'
//     });

//     if (result.isConfirmed) {

//       this.initializeFilters();
//       this.filters.searchTxt = '';
//       this.filters.status = 'Pending';
//       if (action = 'filteredRMItems') {
//         this.filteredDetails = []
//         this.getFilteredItems();
//       }
//       this.cdr.detectChanges();
//     }
//   }
//   onStatusChange(value: any) {
//     console.log("Status Changed:", value);
//     this.getFilteredItems();
//   }

//   getFilteredItems(): void {
//     this.filteredDetails = [];
//     this.amortizationService.getFilteredDetails(this.filters).subscribe({
//       next: (response) => {
//         if (response && response.data) {
//           this.filteredDetails = response.data.map((item: any) => ({
//             ...item,
//             selected: false,
//             isAmortization: false,
//           }));
//         }
//         this.cdr.detectChanges();
//       },
//       error: (err) => {
//         console.error('Error fetching transfer details:', err);
//         this.toastr.error('Failed to fetch transfer details');
//       },
//     });
//   }
//   exportFilteredItems(): void {
//     this.amortizationService.exportExcelFile(this.filters).subscribe({
//       next: (data: Blob) => {
//         // Construct a name for the downloaded file
//         const fileName = `RepaireMaintaince_${new Date().getTime()}.xlsx`;

//         // Create a Blob URL from the response
//         const blobUrl = URL.createObjectURL(data);

//         // Create a hidden anchor element and trigger the download
//         const link = document.createElement('a');
//         link.href = blobUrl;
//         link.download = fileName;
//         link.click();

//         // Clean up memory
//         URL.revokeObjectURL(blobUrl);
//       },
//       error: (error) => {
//         console.error('Error downloading Excel file:', error);
//       },
//     });
//   }
//   toggleAll(event: Event): void {
//     const checked = (event.target as HTMLInputElement).checked;
//     this.filteredDetails.forEach(s => (s.selected = checked));
//   }
//   //#region 🔹 Submit / Approve Transfers
//   async submitted(): Promise<void> {
//     const selectedIds = this.filteredDetails
//       .filter((item) => item.selected)
//       .map((item) => item.id);

//     if (selectedIds.length === 0) {
//       this.toastr.warning('Please select at least one record to approve.');
//       return;
//     }
//     const result = await Swal.fire({
//       title: 'Confirm Approval',
//       text: 'Are you sure you want to approve the selected transfer items?',
//       icon: 'warning',
//       showCancelButton: true,
//       confirmButtonText: 'Yes, Approve',
//       cancelButtonText: 'Cancel'
//     });

//     if (result.isConfirmed) {
//       let payload = {
//         assetItems: this.filteredDetails.map(a => ({
//           assetId: a.id,
//           isAmortization: a.isAmortization
//         })),
//       };
//       console.log(payload)
//       return
//       const response = await this.amortizationService.approveAmortizationDetails(selectedIds);
//       const { isSucceeded, message } = response;

//       if (isSucceeded) {
//         this.toastr.success(message || 'Transfers approved successfully');
//         this.getFilteredItems();
//       } else {
//         this.toastr.error(message || 'Error approving transfers');
//       }
//     }
//   }
//   //#endregion
//   //#region 🔹 Submit / Approve Transfers
//   async rejected(): Promise<void> {
//     const selectedIds = this.filteredDetails
//       .filter((item) => item.selected)
//       .map((item) => item.id);

//     if (selectedIds.length === 0) {
//       this.toastr.warning('Please select at least one record to approve.');
//       return;
//     }
//     const result = await Swal.fire({
//       title: 'Confirm Rejection',
//       text: 'Are you sure you want to reject the selected transfer items?',
//       icon: 'warning',
//       showCancelButton: true,
//       confirmButtonText: 'Yes, Reject',
//       cancelButtonText: 'Cancel',
//       confirmButtonColor: '#d33',   // 🔴 red for reject action
//       cancelButtonColor: '#3085d6'  // 🔵 standard cancel
//     });

//     if (result.isConfirmed) {
//       const response = await this.amortizationService.rejectAmortizationDetails(selectedIds);
//       const { isSucceeded, message } = response;

//       if (isSucceeded) {
//         this.toastr.success(message || 'Transfers approved successfully');
//         this.getFilteredItems();
//       } else {
//         this.toastr.error(message || 'Error approving transfers');
//       }
//     }
//   }
//   //#endregion
//   async onFileSelected($event: Event, data: any) {
//     const input = $event.target as HTMLInputElement;

//     if (input.files && input.files.length > 0) {
//       const response = await this.amortizationService.uploadAmortizationDocument(
//         input.files,
//         data.id
//       );

//       if (response.isSucceeded) {
//         this.getFilteredItems();
//         this.toastr.success(response.message, 'Success');
//       } else {
//         this.toastr.error(response.message, 'Error');
//       }
//     }

//     // Reset file input
//     input.value = '';
//   }


//   deleteQuatationDocuments(detailId: number) {
//     Swal.fire({
//       title: 'Delete Document?',
//       text: 'Are you sure you want to delete this quotation document? This action cannot be undone.',
//       icon: 'warning',
//       showCancelButton: true,
//       confirmButtonText: 'Yes, delete it!',
//       cancelButtonColor: "#d33",
//       cancelButtonText: 'No, cancel',
//     }).then(async (result) => {
//       if (result.isConfirmed) {
//         const res = await this.amortizationService.deleteQuatationDocuments(detailId);
//         if (res.isSucceeded) {
//           this.toastr.success(res.message, 'Success!');
//           this.getFilteredItems();

//         }
//         else {
//           this.toastr.error(res.message, 'Error!');
//         }
//       }
//     });
//   }











//   onViewFiles(item: any) {
//     this.selectedRequestNumber = item.requestNumber;
//     console.log("Files:", item.quotationDocuments);
//     this.documents = item.amortizationQuotationDocuments;
//     this.showModal('documentModal');

//   }
//   showModal(id: string): void {
//     const modalEl = document.getElementById(id);
//     if (modalEl) new Modal(modalEl, { backdrop: true }).show();
//   }
//   openImagePreview(fileUrl: string): void {
//     this.previewImageUrl = fileUrl;
//     this.showModal('imagePreviewModal');
//   }
//   //#endregion
//   download(url: string) {
//     const a = document.createElement('a');
//     a.href = url;
//     a.download = url.split('/').pop()!;
//     a.click();
//   }
//   openPdf(url: string) {
//     window.open(url, '_blank');
//   }
// }
