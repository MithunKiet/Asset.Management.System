import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { ToastrService } from 'ngx-toastr';
import { InventoryService } from 'src/app/services/inventory/inventory.service';
import { AssetRepairMaintenanceService } from 'src/app/services/logistics/asset-repair-maintenance.service';
import { MastersService } from 'src/app/services/masters/masters.service';
import { MatInputModule } from '@angular/material/input';
import { MatNativeDateModule, MAT_DATE_LOCALE } from '@angular/material/core';
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import Swal from 'sweetalert2';
import { Modal } from 'bootstrap';
@Component({
  selector: 'app-repair-maintance-details',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatInputModule,
    MatDatepickerModule,
    MatNativeDateModule,
    BsDatepickerModule
  ],
  templateUrl: './repair-maintance-details.component.html',
  styleUrls: ['./repair-maintance-details.component.scss']
})
export class RepairMaintanceDetailsComponent implements OnInit {

  // ============================================================
  // Properties
  // ============================================================
  today: string = new Date().toISOString().split('T')[0];
  repairMaintanceDetails: any[] = [];
  filteredRMItems: any[] = [];
  selectedRequest: any;

  filters = {
    fromDate: null as Date | null,
    toDate: null as Date | null,
    status: 'Pending',
    searchTxt: ''
  };

  // ============================================================
  // Constructor
  // ============================================================
  constructor(
    private repairMaintenanceService: AssetRepairMaintenanceService,
    private toastr: ToastrService,
    private cdr: ChangeDetectorRef
  ) { }

  // ============================================================
  // Lifecycle Hooks
  // ============================================================
  ngOnInit(): void {
    this.initializeFilters();
    this.getRepairRequests();
  }

  // ============================================================
  // Helpers
  // ============================================================
  private initializeFilters(): void {
    const today = new Date();
    const lastMonth = new Date();
    lastMonth.setMonth(today.getMonth() - 1);

    this.filters.fromDate = lastMonth;
    this.filters.toDate = today;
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

  // ============================================================
  // API Calls
  // ============================================================
  getRepairRequests(): void {
    this.repairMaintenanceService.getRepairRequests(this.filters).subscribe({
      next: (response) => {
        this.repairMaintanceDetails = response.data ?? [];
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching repair requests:', err);
        this.toastr.error('Failed to fetch repair requests');
      }
    });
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


  openAllItemsDetails() {
    this.initializeFilters();

    this.applyFilteredItems();
    const modalEl = document.getElementById('requestAllItemsDetails');
    if (modalEl) {
      const modal = new Modal(modalEl, { backdrop: true });
      document.body.appendChild(modalEl);
      modal.show();
    }
    this.cdr.detectChanges();
  }


  openRequestDetails(data: any): void {
    this.selectedRequest = data;

    this.repairMaintenanceService.getByRequestNumberAsync(this.selectedRequest.requestNumber).subscribe({
      next: (response) => {
        if (response.isSucceeded) {
          this.selectedRequest.items = response.data.map((item: any) => ({
            ...item,
            repairDate: item.repairDate
              ? new Date(item.repairDate).toISOString().split('T')[0]
              : null,
            inspectionDate: item.inspectionDate
              ? new Date(item.inspectionDate).toISOString().split('T')[0]
              : null,
          }));

          console.log(this.selectedRequest.items);

          const modalEl = document.getElementById('requestItemsDetails');
          if (modalEl) {
            const modal = new Modal(modalEl, { backdrop: true });
            document.body.appendChild(modalEl);
            modal.show();
          }

          this.cdr.detectChanges();
        } else {
          this.toastr.error(response.message ?? 'Failed to fetch request details');
        }
      },
      error: (err) => {
        console.error('Error fetching request details:', err);
        this.toastr.error('Error fetching request details');
      }
    });
  }

  // ============================================================
  // Actions
  // ============================================================
  applyFilters(): void {
    this.getRepairRequests();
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
        this.filteredRMItems = []
        this.getFilteredItems();
      }
      this.cdr.detectChanges();
    }
  }


  async markCompleted(item: any, action: string): Promise<void> {
    if (!item.inspectionDate) {
      this.toastr.warning('Please provide an Inspection Date before proceeding.', 'Warning',{ timeOut: 3000, progressBar: true });
      return;
    }

    if (!item.isNonRepairable) {
      if (!item.repairDate) {
        this.toastr.warning('Please enter the Repair Date before marking this item as Completed.', 'Warning',{ timeOut: 3000, progressBar: true });
        return;
      }
      if (!item.part) {
        this.toastr.warning('Please specify the Parts used for this repair.', 'Warning',{ timeOut: 3000, progressBar: true });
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
          this.getRepairRequests();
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
  getButtonClass(item: any): string {
    if (item.status === 'Disposal') {
      return 'btn-danger'; // neutral look (unchanged)
    }
    return item.isNonRepairable ? 'btn-danger' : 'btn-success';
  }

  getButtonIcon(item: any): string {
    if (item.status === 'Disposal') {
      return 'bi bi-trash3 me-1';
    }
    return item.isNonRepairable ? 'bi bi-trash3 me-1' : 'bi bi-check-circle me-1';
  }

  getButtonText(item: any): string {
    if (item.status === 'Disposal') {
      return 'Disposed'; // fixed text when already disposal
    }
    return item.isNonRepairable ? 'To be Disposal' : 'Completed';
  }


  rollback(message: string): void {
    this.toastr.warning(message, '⚠️ Validation Failed', {
      timeOut: 3000,
      progressBar: true,
    });
  }
  onActionClick(item: any): void {
    if (item.status === 'Disposal') {
      // Prevent any click behavior for Disposal
      return;
    }

    if (!item.inspectionDate) {
      this.rollback('Inspection Date is required before marking as Non Repairable');
      return;
    }

    if (item.status === 'Completed') {
      this.rollback('Completed items cannot be marked as Non Repairable');
      return;
    }

    if (item.status === 'Disposal') {
      this.rollback('Disposal items cannot be marked as Repairable');
      return;
    }

    // ✅ Proceed with actual logic
    this.markCompleted(item, item.isNonRepairable ? 'Disposal' : 'Completed');
  }



  async onNonRepairableChange(item: any, chkBox: HTMLInputElement) {

    const rollback = (msg: string) => {
      item.isNonRepairable = false;
      chkBox.checked = !chkBox.checked;

      this.toastr.warning(msg, 'Warning', { timeOut: 3000, progressBar: true });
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
    if (!item.inspectionDate) return;

    // 🔹 Ensure RepairDate exists before comparing
    if (item.repairDate) {
      const inspection = new Date(item.inspectionDate);
      const repair = new Date(item.repairDate);

      if (inspection > repair) {
        this.toastr.error('Inspection Date must be less than Repair Date', 'Invalid Date');
        item.inspectionDate = null;
        this.cdr.detectChanges();
        return;
      }
    }

    // 🔹 Prepare and submit request
    const payload = this.prepareUpdateRequest(item);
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

  async onRepairDateChange(item: any) {
    if (!item.repairDate) return;

    // 🔹 Validate RepairDate > InspectionDate (if both are available)
    if (item.inspectionDate) {
      const inspection = new Date(item.inspectionDate);
      const repair = new Date(item.repairDate);

      if (repair < inspection) {
        this.toastr.error('Repair Date must be greater than Inspection Date', 'Invalid Date');
        item.repairDate = null;
        this.cdr.detectChanges();
        return;
      }
    }

    this.cdr.detectChanges();
  }


}


