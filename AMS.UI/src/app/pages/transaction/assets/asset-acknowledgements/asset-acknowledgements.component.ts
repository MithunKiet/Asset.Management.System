import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatNativeDateModule } from '@angular/material/core';
import { ToastrService } from 'ngx-toastr';
import { IDepartment } from 'src/app/models/dto/department/department';
import { DepartmentService } from 'src/app/services/department/department.service';
import { MastersService } from 'src/app/services/masters/masters.service';
import { TransactionService } from 'src/app/services/transaction/transaction.service';
import { AssetAcknowledgmentStatusRequest } from 'src/app/models/dto/assets/asset-acknowledgment-status-request.dto';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-asset-acknowledgements',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatDatepickerModule,
    MatFormFieldModule,
    MatInputModule,
    MatNativeDateModule,
  ],
  templateUrl: './asset-acknowledgements.component.html',
  styleUrl: './asset-acknowledgements.component.scss',
})
export class AssetAcknowledgementsComponent implements OnInit {

  //#region 🔹 Properties

  acknowledgedAssets: any[] = [];
  isLoading = false;
  approvalRole: string = '';
  departments: IDepartment[] = [];
  statusObj: any[] = [];
  approvalStatusRequests: any[];



  filters = {
    departmentId: 0,
    statusId: 3,
    dateFrom: new Date(new Date().setMonth(new Date().getMonth() - 1)),
    dateTo: new Date(),
    searchText: '',
  };

  //#endregion

  //#region 🔹 Constructor

  constructor(
    private transactionService: TransactionService,
    private cdr: ChangeDetectorRef,
    private toastr: ToastrService,
    private departmentService: DepartmentService,
    private mastersService: MastersService,
  ) { }

  //#endregion

  //#region 🔹 Lifecycle

  ngOnInit(): void {
    this.getApproverRole();
    this.getDepartments();
    this.getStatus();
    this.loadAcknowledgedAssets(this.filters);
  }

  //#endregion

  //#region 🔹 Data Loading

  private getApproverRole(): void {
    this.transactionService.fetchApproverRole().subscribe({
      next: (response: any) => {
        let role = response;
        if (typeof response === 'string') {
          try {
            const parsed = JSON.parse(response);
            role = parsed?.data ?? response.trim();
          } catch {
            role = response.trim();
          }
        } else if (response?.data !== undefined) {
          role = response.data;
        }
        this.approvalRole = role;
        this.cdr.detectChanges();
      },
      error: (err) => console.error('Error fetching approver role:', err),
    });
  }

  private getDepartments(): void {
    this.departmentService.fetchDepartmentsByUserContext().subscribe({
      next: ({ data }) => {
        this.departments = data || [];
        this.cdr.detectChanges();
      },
      error: (err) => console.error('Error fetching departments:', err),
    });
  }

  private getStatus(): void {
    this.mastersService.fatchStatus(1).subscribe({
      next: ({ data }) => {
        this.statusObj = data || [];
        this.cdr.detectChanges();
      },
      error: (err) => console.error('Error fetching statuses:', err),
    });
  }

  loadAcknowledgedAssets(filters: any): void {
    this.isLoading = true;
    this.transactionService
      .getAcknowledgedAssets(
        filters.departmentId,
        filters.statusId,
        filters.searchText,
        filters.dateFrom.toISOString(),
        filters.dateTo.toISOString()
      )
      .subscribe({
        next: (response) => {
          this.acknowledgedAssets = response.isSucceeded ? response.data : [];
          if (!response.isSucceeded) {
            this.toastr.error(response.message, 'Error');
          }
          this.isLoading = false;
          this.cdr.detectChanges();
        },
        error: (err) => {
          console.error('Error fetching acknowledged assets:', err);
          this.toastr.error('Failed to load data', 'Error');
          this.isLoading = false;
          this.cdr.detectChanges();
        },
      });
  }

  //#endregion

  //#region 🔹 Filter & Selection

  onFilter(): void {
    this.loadAcknowledgedAssets(this.filters);
  }



  isPending(asset: any): boolean {
    if (this.approvalRole === 'IT') {
      return !asset.itApprovalStatus || asset.itApprovalStatus === 'Pending';
    } else if (this.approvalRole === 'Admin') {
      return !asset.adminApprovalStatus || asset.adminApprovalStatus === 'Pending';
    } else if (this.approvalRole === 'HR') {
      return !asset.hrApprovalStatus || asset.hrApprovalStatus === 'Pending';
    } else {
      // Default: DEPTHead
      return false;
    }
  }

  isAllSelected(): boolean {
    const pending = this.acknowledgedAssets.filter(a => this.isPending(a));
    return pending.length > 0 && pending.every(a => a.selected);
  }

  toggleAll(event: any): void {
    const checked = event.target.checked;
    this.acknowledgedAssets
      .filter(a => this.isPending(a))
      .forEach(a => (a.selected = checked));
  }

  //#endregion

  //#region 🔹 Actions

  async processRequest(status: 'Approved' | 'Rejected'): Promise<void> {

    const selected = this.acknowledgedAssets.filter(a => a.selected);

    if (selected.length === 0) {
      this.toastr.warning(`Please select at least one request to ${status.toLowerCase()}.`, 'Warning');
      return;
    }

    const isApprove = status === 'Approved';

    const { value: remark, isConfirmed } = await Swal.fire({
      title: `${status} Request`,
      text: `Please enter a remark for ${status.toLowerCase()}.`,
      input: 'textarea',
      inputPlaceholder: `Enter ${status.toLowerCase()} remark...`,
      icon: isApprove ? 'question' : 'warning',
      showCancelButton: true,
      confirmButtonText: status,
      confirmButtonColor: isApprove ? '#28a745' : '#d33',
      cancelButtonText: 'Cancel',
      inputValidator: (value) => {
        if (!value || value.trim().length === 0) {
          return 'Remark is required';
        }
        return null;
      }
    });

    if (!isConfirmed) return;

    this.approvalStatusRequests = selected.map(asset => ({
      assetId: asset.id,
      serialNumber: asset.serialNumber,
      userAssetTransactionId: asset.userAssetTransactionId,
      targetUserId: asset.targetUserId,
      status: status,
      remarks: remark
    }));

    console.log(this.approvalStatusRequests);

    const response = await this.transactionService.submitAcknowledgmentStatusBulk(this.approvalStatusRequests);
    if (response.isSucceeded) {
      this.toastr.success('Asset allocation status updated successfully', 'Success');
      this.loadAcknowledgedAssets(this.filters);
    } else {
      this.toastr.error(response.message, 'Error');
    }

  }


  approveRequest(): void {
    this.processRequest('Approved');
  }

  rejectRequest(): void {
    this.processRequest('Rejected');
  }
  //#endregion


}
