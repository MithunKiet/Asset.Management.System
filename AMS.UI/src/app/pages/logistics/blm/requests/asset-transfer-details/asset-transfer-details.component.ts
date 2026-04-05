import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatInputModule } from '@angular/material/input';
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';
import { ToastrService } from 'ngx-toastr';
import { TransferService } from 'src/app/services/logistics/transfer.service';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-asset-transfer-details',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatInputModule,
    MatDatepickerModule,
    MatNativeDateModule,
    BsDatepickerModule
  ],
  templateUrl: './asset-transfer-details.component.html',
  styleUrl: './asset-transfer-details.component.scss'
})
export class AssetTransferDetailsComponent {
  submitBulkDispatchUpdate() {
    throw new Error('Method not implemented.');
  }
  //#region 🔹 Properties & Constructor
  filteredDetails: any[] = [];
  today: string = new Date().toISOString().split('T')[0];

  filters = {
    fromDate: null as Date | null,
    toDate: null as Date | null,
    status: 'Approved',
    searchTxt: ''
  };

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

  //#region 🔹 Filter Handling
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

      if (action === 'filteredRMItems') { // ✅ fixed assignment bug
        this.filteredDetails = [];
        this.getFilteredItems();
      }
      this.cdr.detectChanges();
    }
  }
  //#endregion

  //#region 🔹 Data Fetch & Export
  getFilteredItems(): void {
    this.filteredDetails = [];
    this.transferService.getApprovedTransferDetails(this.filters).subscribe({
      next: (response) => {
        this.filteredDetails = response.data.map((item: any) => ({
          ...item,
          formatedLRDate: item.lrDate
            ? new Date(item.lrDate).toISOString().split('T')[0]
            : null,
          selected: false,
        }));
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching transfer details:', err);
        this.toastr.error('Failed to fetch transfer details');
      }
    });
  }

  exportFilteredItems(): void {
    this.transferService.exportExcelFile(this.filters).subscribe({
      next: (data: Blob) => {
        const fileName = `TransferAssetDetails_${new Date().getTime()}.xlsx`;
        const blobUrl = URL.createObjectURL(data);
        const link = document.createElement('a');
        link.href = blobUrl;
        link.download = fileName;
        link.click();
        URL.revokeObjectURL(blobUrl);
      },
      error: (error) => {
        console.error('Error downloading Excel file:', error);
      },
    });
  }
  //#endregion

  //#region 🔹 Selection & Submission
  toggleAll(event: Event): void {
    const checked = (event.target as HTMLInputElement).checked;
    this.filteredDetails.forEach((s) => (s.selected = checked));
  }



  async updateBulkDispatchDetails(): Promise<void> {
    const selectedRows = this.filteredDetails.filter(x => x.selected);

    if (selectedRows.length === 0) {
      this.toastr.warning("Please select at least one record!");
      return;
    }

    for (let i = 0; i < selectedRows.length; i++) {
      const row = selectedRows[i];
      const rowNo = i + 1; // ✅ Human readable row number (1-based index)

      if (!row.lrNumber || row.lrNumber.trim().length < 3) {
        this.toastr.warning(`Row ${rowNo}: LR Number is required.`);
        return;
      }
      if (!row.formatedLRDate || isNaN(Date.parse(row.formatedLRDate))) {
        this.toastr.warning(`Row ${rowNo}: LR Date is invalid.`);
        return;
      }
      if (!row.invoiceOrChallanNo || row.invoiceOrChallanNo.trim().length < 3) {
        this.toastr.warning(`Row ${rowNo}: Invoice/Challan No is required.`);
        return;
      }
    }

    const payload = selectedRows.map(row => ({
      transferDetailId: row.id,
      lrNumber: row.lrNumber.trim(),
      lrDate: new Date(row.formatedLRDate).toISOString(),
      invoiceOrChallanNo: row.invoiceOrChallanNo.trim()
    }));

    console.log("Payload =>", payload);
    const result = await Swal.fire({
      title: 'Confirm Update',
      text: 'Are you sure? Once updated, this asset will be moved to In-Transit status.',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes, Update',
      cancelButtonText: 'No'
    });

    if (result.isConfirmed) {
      const response = await this.transferService.bulkUpdateDispatchDetails(payload);
      const { isSucceeded, message } = response;

      if (isSucceeded) {
        this.toastr.success(message || "Dispatch details updated successfully!");
        this.getFilteredItems();
      } else {
        this.toastr.error(message || "Failed to update dispatch details!");
      }
    }
  }

  //#endregion

  //#region 🔹 File Upload & Dispatch Update
  async onFileSelected($event: Event, data: any) {
    const input = $event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      const file = input.files[0];
      const response = await this.transferService.uploadTransferAssetFile(file, data.id);
      const { isSucceeded, message } = response;
      if (isSucceeded) {
        this.getFilteredItems();
        this.toastr.success(message, 'Success');
      } else {
        this.toastr.error(message, 'Error');
      }
    }
    input.value = '';
  }

  async updateDispatchDetails(rowData: any) {
    const formattedDate = rowData.formatedLRDate
      ? new Date(rowData.formatedLRDate).toISOString()
      : null;

    if (!rowData.lrNumber) {
      this.toastr.warning('Please enter LR Number.', 'Validation');
      return;
    }
    if (!formattedDate) {
      this.toastr.warning('Please select LR Date.', 'Validation');
      return;
    }
    if (!rowData.invoiceOrChallanNo) {
      this.toastr.warning('Please enter Invoice/Challan Number.', 'Validation');
      return;
    }

    const payload = {
      transferDetailId: rowData.id,
      lrNumber: rowData.lrNumber?.trim() || null,
      lrDate: formattedDate,
      invoiceOrChallanNo: rowData.invoiceOrChallanNo?.trim() || null
    };

    const result = await Swal.fire({
      title: 'Confirm Update',
      text: 'Are you sure? Once updated, this asset will be moved to In-Transit status.',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes, Update',
      cancelButtonText: 'No'
    });

    if (result.isConfirmed) {
      const response = await this.transferService.updateDispatchDetails(payload);
      const { isSucceeded, message } = response;
      this.getFilteredItems();
      if (isSucceeded) {
        this.toastr.success(message, 'Success');
      } else {
        this.toastr.error(message, 'Error');
      }
    }
  }
  //#endregion
}

// export class AssetTransferDetailsComponent {

//   filteredDetails: any[] = [];
//   today: string = new Date().toISOString().split('T')[0];
//   filters = {
//     fromDate: null as Date | null,
//     toDate: null as Date | null,
//     status: 'Approved',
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
//     this.transferService.getApprovedTransferDetails(this.filters).subscribe({
//       next: (response) => {
//         this.filteredDetails = response.data.map((item: any) => ({
//           ...item,
//           formatedLRDate: item.lrDate
//             ? new Date(item.lrDate).toISOString().split('T')[0]
//             : null,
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
//   async submitted() {
//     const selectedIds = this.filteredDetails.filter((item) => item.selected).map(item => item.id);
//     console.log(selectedIds);
//     const response = await this.transferService.approveTransfersItems(selectedIds);
//     const { isSucceeded, message, data } = response;
//     this.getFilteredItems();
//     this.toastr.success(message, isSucceeded ? 'Success' : 'Error');
//   }

//   onFileSelected($event: Event, data: any) {
//     const input = $event.target as HTMLInputElement;
//     if (input.files && input.files.length > 0) {
//       const file = input.files[0];
//       console.log('Selected file:', file.name, 'for row:', data);

//       this.transferService.uploadTransferAssetFile(file, data.id);
//     }
//   }

//   async updateDispatchDetails(rowData: any) {
//  const formattedDate = rowData.formatedLRDate
//       ? new Date(rowData.formatedLRDate).toISOString()
//       : null;

//     if (!rowData.lrNumber) {
//       this.toastr.warning('Please enter LR Number.', 'Validation');
//       return;
//     }

//     if (!formattedDate) {
//       this.toastr.warning('Please select LR Date.', 'Validation');
//       return;
//     }

//     if (!rowData.invoiceOrChallanNo) {
//       this.toastr.warning('Please enter Invoice/Challan Number.', 'Validation');
//       return;
//     }
//     const payload = {
//       transferDetailId: rowData.id,
//       lrNumber: rowData.lrNumber?.trim() || null,
//       lrDate: formattedDate,
//       invoiceOrChallanNo: rowData.invoiceOrChallanNo?.trim() || null
//     };

//     const result = await Swal.fire({
//     title: 'Confirm Update',
//     text: 'Are you sure? Once updated, this asset will be moved to In-Transit status.',
//     icon: 'warning',
//     showCancelButton: true,
//     confirmButtonText: 'Yes, Update',
//     cancelButtonText: 'No'
//   });

//     if (result.isConfirmed) {
//       const response = await this.transferService.updateDispatchDetails(payload);
//       const { isSucceeded, message, data } = response;
//       this.getFilteredItems();
//       this.toastr.success(message, isSucceeded ? 'Success' : 'Error');
//     }
//   }
// }
