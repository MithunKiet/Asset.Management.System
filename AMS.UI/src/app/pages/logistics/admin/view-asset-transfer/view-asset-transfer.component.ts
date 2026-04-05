import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatInputModule } from '@angular/material/input';
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';
import { ToastrService } from 'ngx-toastr';
import { TransferService } from 'src/app/services/logistics/transfer.service';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-view-asset-transfer',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatInputModule,
    MatDatepickerModule,
    MatNativeDateModule,
    BsDatepickerModule
  ],
  templateUrl: './view-asset-transfer.component.html',
  styleUrl: './view-asset-transfer.component.scss'
})
export class ViewAssetTransferComponent implements OnInit {

  //#region 🔹 Properties & Filters
  filteredDetails: any[] = [];
  today: string = new Date().toISOString().split('T')[0];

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
    private transferService: TransferService,
    private toastr: ToastrService
  ) { }
  //#endregion

  //#region 🔹 Lifecycle Hooks
  ngOnInit(): void {
    this.initializeFilters();
    this.getFilteredItems();
  }
  //#endregion

  //#region 🔹 Utility Methods
  /** Sets default date range (past 1 month to today) */
  private initializeFilters(): void {
    const today = new Date();
    const lastMonth = new Date();
    lastMonth.setMonth(today.getMonth() - 1);
    this.filters.fromDate = lastMonth;
    this.filters.toDate = today;
  }
  //#endregion

  //#region 🔹 Filtering & Selection
  toggleAll(event: Event): void {
    const checked = (event.target as HTMLInputElement).checked;
    this.filteredDetails.forEach(s => (s.selected = checked));
  }

  applyFilteredItems(): void {
    this.getFilteredItems();
  }

  getFilteredItems(): void {
    this.filteredDetails = [];
    this.transferService.getFilteredDetails(this.filters).subscribe({
      next: (response) => {
        if (response && response.data) {
          this.filteredDetails = response.data.map((item: any) => ({
            ...item,
            selected: false,
          }));
        }
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching transfer details:', err);
        this.toastr.error('Failed to fetch transfer details');
      },
    });
  }

  async reset(action: string = 'filteredItems'): Promise<void> {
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

      if (action === 'filteredItems') {
        this.filteredDetails = [];
        this.getFilteredItems();
      }

      this.cdr.detectChanges();
    }
  }
  //#endregion

  //#region 🔹 Export to Excel
  exportFilteredItems(): void {
    this.transferService.exportExcelFile(this.filters).subscribe({
      next: (data: Blob) => {
        const fileName = `TransferAssetDetails_${new Date().toISOString().slice(0, 10)}.xlsx`;

        const blobUrl = URL.createObjectURL(data);
        const link = document.createElement('a');
        link.href = blobUrl;
        link.download = fileName;
        link.click();
        URL.revokeObjectURL(blobUrl);

        this.toastr.success('Excel exported successfully');
      },
      error: (error) => {
        console.error('Error downloading Excel file:', error);
        this.toastr.error('Failed to download Excel');
      },
    });
  }
  //#endregion

  //#region 🔹 Submit / Approve Transfers
  async submitted(): Promise<void> {
    const selectedIds = this.filteredDetails
      .filter((item) => item.selected)
      .map((item) => item.id);

    if (selectedIds.length === 0) {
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
      const response = await this.transferService.approveTransfersDetails(selectedIds);
      const { isSucceeded, message } = response;

      if (isSucceeded) {
        this.toastr.success(message || 'Transfers approved successfully');
        this.getFilteredItems();
      } else {
        this.toastr.error(message || 'Error approving transfers');
      }
    }
  }
  //#endregion
  //#region 🔹 Submit / Approve Transfers
  async rejected(): Promise<void> {
    const selectedIds = this.filteredDetails
      .filter((item) => item.selected)
      .map((item) => item.id);

    if (selectedIds.length === 0) {
      this.toastr.warning('Please select at least one record to approve.');
      return;
    }
    const result = await Swal.fire({
      title: 'Confirm Rejection',
      text: 'Are you sure you want to reject the selected transfer items?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes, Reject',
      cancelButtonText: 'Cancel',
      confirmButtonColor: '#d33',   // 🔴 red for reject action
      cancelButtonColor: '#3085d6'  // 🔵 standard cancel
    });

    if (result.isConfirmed) {
      const response = await this.transferService.rejectTransfersDetails(selectedIds);
      const { isSucceeded, message } = response;

      if (isSucceeded) {
        this.toastr.success(message || 'Transfers approved successfully');
        this.getFilteredItems();
      } else {
        this.toastr.error(message || 'Error approving transfers');
      }
    }
  }
  //#endregion
}
// export class ViewAssetTransferComponent {
//   filteredDetails: any[] = [];
//   today: string = new Date().toISOString().split('T')[0];
//   filters = {
//     fromDate: null as Date | null,
//     toDate: null as Date | null,
//     status: 'Pending',
//     searchTxt: ''
//   };
//   constructor(
//     private cdr: ChangeDetectorRef,
//     private transferService: TransferService,
//     private toastr: ToastrService) {
//   }
//   ngOnInit(): void {
//     this.initializeFilters();
//     this.getFilteredItems();
//   }
//   toggleAll(event: Event): void {
//     const checked = (event.target as HTMLInputElement).checked;
//     this.filteredDetails.forEach((s) => (s.selected = checked));
//   }
//   private initializeFilters(): void {
//     const today = new Date();
//     const lastMonth = new Date();
//     lastMonth.setMonth(today.getMonth() - 1);

//     this.filters.fromDate = lastMonth;
//     this.filters.toDate = today;
//   }

//   applyFilteredItems(): void {

//     this.getFilteredItems();
//   }
//   getFilteredItems(): void {
//     this.filteredDetails = [];
//     this.transferService.getFilteredDetails(this.filters).subscribe({
//       next: (response) => {
//         this.filteredDetails = response.data.map((item: any) => ({
//           ...item,
//           selected: false,
//         }));
//         this.cdr.detectChanges();
//       },
//       error: (err) => {
//         console.error('Error fetching repair requests:', err);
//         this.toastr.error('Failed to fetch repair requests');
//       }
//     });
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


//   exportFilteredItems(): void {
//     this.transferService.exportExcelFile(this.filters).subscribe({
//       next: (data: Blob) => {
//         // Construct a name for the downloaded file
//         const fileName = `TransferAssetDetails_${new Date().getTime()}.xlsx`;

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
//   async submitted() {
//     const selectedIds = this.filteredDetails.filter((item) => item.selected).map(item => item.id);
//     console.log(selectedIds);
//     const response = await this.transferService.approveTransfersItems(selectedIds);
//     const { isSucceeded, message, data } = response;
//     this.getFilteredItems();
//     this.toastr.success(message, isSucceeded ? 'Success' : 'Error');
//   }
// }
