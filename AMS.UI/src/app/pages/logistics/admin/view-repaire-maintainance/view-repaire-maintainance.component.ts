import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatInputModule } from '@angular/material/input';
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';
import { ToastrService } from 'ngx-toastr';
import { AssetRepairMaintenanceService } from 'src/app/services/logistics/asset-repair-maintenance.service';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-view-repaire-maintainance',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatInputModule,
    MatDatepickerModule,
    MatNativeDateModule,
    BsDatepickerModule
  ],
  templateUrl: './view-repaire-maintainance.component.html',
  styleUrl: './view-repaire-maintainance.component.scss'
})
export class ViewRepaireMaintainanceComponent implements OnInit {
  filteredRMItems: any[] = [];
  today: string = new Date().toISOString().split('T')[0];
  filters = {
    fromDate: null as Date | null,
    toDate: null as Date | null,
    status: 'Pending',
    searchTxt: ''
  };
  
  constructor(private cdr: ChangeDetectorRef,
    private repairMaintenanceService: AssetRepairMaintenanceService,
    private toastr: ToastrService) {
  }
  ngOnInit(): void {
    this.initializeFilters();
    this.getFilteredItems();
  }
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
      this.filters.status = 'Pending';
      if (action = 'filteredRMItems') {
        this.filteredRMItems = []
        this.getFilteredItems();
      }
      this.cdr.detectChanges();
    }
  }
  applyFilteredItems(): void {

    this.getFilteredItems();
  }
  getFilteredItems(): void {
    this.filteredRMItems = [];
    this.repairMaintenanceService.getFilteredItems(this.filters).subscribe({
      next: (response) => {
        this.filteredRMItems = response.data.map((item: any) => ({
          ...item,
          repairDate: item.repairDate
            ? new Date(item.repairDate).toISOString().split('T')[0]
            : null,
          inspectionDate: item.inspectionDate
            ? new Date(item.inspectionDate).toISOString().split('T')[0]
            : null,
        }));
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching repair requests:', err);
        this.toastr.error('Failed to fetch repair requests');
      }
    });
  }
  async markCompleted(item: any, action: string): Promise<void> {
    if (!item.inspectionDate) {
      this.toastr.warning('Please provide an Inspection Date before proceeding.', 'Warning');
      return;
    }

    if (!item.isNonRepairable) {
      if (!item.repairDate) {
        this.toastr.warning('Please enter the Repair Date before marking this item as Completed.', 'Warning');
        return;
      }
      if (!item.part) {
        this.toastr.warning('Please specify the Parts used for this repair.', 'Warning');
        return;
      }
    }

    const isoDate = new Date(item.repairDate).toISOString();
    const request = {
      assetRepairMaintenanceItemId: item.id,
      status: action,
      repairDate: isoDate,
      repairCost: item.repairCost ?? 0,
      part: item.part ?? null,
      remarks: item.remarks ?? null
    };

    const result = await Swal.fire({
      title: action === 'Disposal' ? 'Mark as To Be Disposal?' : 'Mark as Completed?',
      text: action === 'Disposal'
        ? 'This item will be marked as Non-Repairable and moved for disposal. Do you want to continue?'
        : 'Are you sure you want to mark this repair item as Completed?',
      icon: action === 'Disposal' ? 'warning' : 'question',
      showCancelButton: true,
      confirmButtonText: 'Yes, proceed',
      cancelButtonColor: '#d33',
      cancelButtonText: 'No, cancel'
    });

    if (result.isConfirmed) {
      try {
        const response = await this.repairMaintenanceService.updateRequestStatusAsync(request);
        const { isSucceeded, message } = response;

        if (isSucceeded) {
          item.status = action;
          this.toastr.success(message, 'Success');

        } else {
          this.toastr.error(message ?? 'Submission failed', 'Error');
        }
      } catch (error) {
        console.error('Error updating request status:', error);
        this.toastr.error('Error updating request status');
      }
      this.cdr.detectChanges();
    }
  }

  async onNonRepairableChange(item: any, chkBox: HTMLInputElement) {
    const rollback = (msg: string) => {
      item.isNonRepairable = false;
      chkBox.checked = !chkBox.checked;
      this.cdr.detectChanges();
      this.toastr.warning(msg, 'Warning');
    };

    if (!item.inspectionDate) {
      rollback('Inspection Date is required before marking as Non Repairable');
      return;
    }

    if (item.status === 'Completed') {
      rollback('Completed items cannot be marked as Non Repairable');
      return;
    }
    if (item.status === 'Disposal') {
      rollback('Disposal items cannot be marked as Repairable');
      return;
    }

    const payload = this.prepareUpdateRequest(item);
    try {
      const response = await this.repairMaintenanceService.updateNonRepairable(payload);
      const { isSucceeded, message } = response;

      if (isSucceeded) {
        this.toastr.success(message, 'Success');
      } else {
        this.toastr.error(message ?? 'Submission failed', 'Error');
      }
    } catch (err) {
      this.toastr.error('Unexpected error occurred', 'Error');
      item.isNonRepairable = false;
      this.cdr.detectChanges();
    }
  }

  async onInspectionDateChange(item: any) {
    let payload = this.prepareUpdateRequest(item);
    const response = await this.repairMaintenanceService.updateInspectionDate(payload);
    const { isSucceeded, message } = response;

    if (isSucceeded) {
      this.toastr.success(message, 'Success');
    } else {
      item.inspectionDate = null;
      this.toastr.error(message ?? 'Submission failed', 'Error');
    }
    this.cdr.detectChanges();
  }
  private getIsoDate(date?: string | Date): string | null {
    if (!date) return null;
    const parsedDate = new Date(date);
    return isNaN(parsedDate.getTime()) ? null : parsedDate.toISOString();
  }
  prepareUpdateRequest(item: any, status: string = 'Completed') {
    const isoDate = item.repairDate
      ? new Date(item.repairDate).toISOString()
      : new Date().toISOString();

    return {
      assetRepairMaintenanceItemId: item.id,
      status,
      inspectionDate: this.getIsoDate(item.inspectionDate),
      isNonRepairable: item.isNonRepairable,
      repairDate: isoDate,
      repairCost: item.repairCost ?? 0,
      part: item.part ?? null,
      remarks: item.remarks ?? null
    };
  }
  exportFilteredItems(): void {
    this.repairMaintenanceService.exportExcelFile(this.filters).subscribe({
      next: (data: Blob) => {
        // Construct a name for the downloaded file
        const fileName = `RepaireMaintaince_${new Date().getTime()}.xlsx`;

        // Create a Blob URL from the response
        const blobUrl = URL.createObjectURL(data);

        // Create a hidden anchor element and trigger the download
        const link = document.createElement('a');
        link.href = blobUrl;
        link.download = fileName;
        link.click();

        // Clean up memory
        URL.revokeObjectURL(blobUrl);
      },
      error: (error) => {
        console.error('Error downloading Excel file:', error);
      },
    });
  }

}
