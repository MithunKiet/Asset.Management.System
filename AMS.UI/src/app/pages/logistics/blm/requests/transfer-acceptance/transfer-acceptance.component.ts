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
  selector: 'app-transfer-acceptance',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatInputModule,
    MatDatepickerModule,
    MatNativeDateModule,
    BsDatepickerModule
  ],
  templateUrl: './transfer-acceptance.component.html',
  styleUrl: './transfer-acceptance.component.scss'
})
export class TransferAcceptanceComponent {
  //#region 🔹 Properties & Constructor
  filteredDetails: any[] = [];
  today: string = new Date().toISOString().split('T')[0];

  filters = {
    fromDate: null as Date | null,
    toDate: null as Date | null,
    status: 'In-Transit',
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
    this.transferService.getInTransitTransferDetails(this.filters).subscribe({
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

  async submitAcceptance() {
    const selectedIds = this.filteredDetails
      .filter((item) => item.selected)
      .map(item => item.id);
    if (selectedIds.length === 0) {
      this.toastr.warning("Please select at least one row!");
      return;
    }
    const result = await Swal.fire({
      title: 'Confirm Acceptance',
      text: 'Are you sure you want to mark this asset as Accepted?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes, Accept',
      cancelButtonText: 'Cancel'
    });
    if (result.isConfirmed) {
      const response = await this.transferService.acceptanceTransfersItems(selectedIds);
      const { isSucceeded, message } = response;

      if (isSucceeded) {
        this.toastr.success(message || "Asset accepted successfully!");
        this.getFilteredItems();
      } else {
        this.toastr.error(message || "Failed to accept asset!");
      }
    }

  }
  //#endregion

  //#region 🔹 File Upload & Dispatch Update
  onFileSelected($event: Event, data: any) {
    const input = $event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      const file = input.files[0];
      this.transferService.uploadTransferAssetFile(file, data.id);
    }
  }


  //#endregion
}
