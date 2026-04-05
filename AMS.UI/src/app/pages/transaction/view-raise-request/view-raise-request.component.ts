import { ChangeDetectorRef, Component, Input, ViewChild } from '@angular/core';
import { Modal } from 'bootstrap';

import { ToastrService } from 'ngx-toastr';
import { ModalComponent, ModalConfig } from 'src/app/_metronic/partials';
import { IDepartment } from 'src/app/models/dto/department/department';
import { RaiesRequestHeader } from 'src/app/models/dto/raiseRequest/raies-request-header.dto';
import { RaiseRequestUpdate } from 'src/app/models/dto/raiseRequest/raies-request-update.dto';
import { ItemType } from 'src/app/models/enums/item-type.enum';
import { UserRole } from 'src/app/models/enums/user-role.enum';
import { AuthService } from 'src/app/modules/auth/services/auth.service';
import { DepartmentService } from 'src/app/services/department/department.service';
import { MastersService } from 'src/app/services/masters/masters.service';
import { RaiseRequestService } from 'src/app/services/transaction/raiseRequest/raise-request.service';
import { UsersService } from 'src/app/services/users/Users.service';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-view-raise-request',
  templateUrl: './view-raise-request.component.html',
  styleUrl: './view-raise-request.component.scss'
})
export class ViewRaiseRequestComponent {


  //#region 🔹 Inputs
  @Input() viewAllLink: string | any[] = ['/transaction/view-raise-request'];
  @Input() title: string = 'New Requests';
  //#endregion

  //#region 🔹 Properties
  departments: IDepartment[] = [];
  statusObj: any[] = [];
  requestHeaders: RaiesRequestHeader[] = [];
  filteredRequestHeaders: RaiesRequestHeader[] = [];
  requestDetails: any[] = [];
  requestHeaderId: number = 0;
  userDetails: RaiesRequestHeader | null = null;
  currentUser: any;
  requestUpdatePayload: RaiseRequestUpdate = new RaiseRequestUpdate();
  approvalRole: UserRole | null = null;
  filters = {
    departmentId: 0,
    statusId: 3,
    dateFrom: new Date(new Date().setMonth(new Date().getMonth() - 1)),
    dateTo: new Date(),
    searchText: ''
  };
  @ViewChild('modalViewRequest') private modalViewRequest?: ModalComponent;
  isModalDismissed: boolean = false;

  modalConfig: ModalConfig = {
    id: 'viewRequestModal',
    isDraggable: true,
    modalTitle: 'View Request Details',
    dismissButtonLabel: 'Save',
    closeButtonLabel: 'Close',
    size: 'xl',
    shouldDismiss: async () => this.isModalDismissed,
    isShowFooter: false,
  };

  trackByIndex = (i: number) => i;
  userRole: string;
  //#endregion

  //#region 🔹 Constructor
  constructor(
    private authService: AuthService,
    private readonly raiseRequestService: RaiseRequestService,
    private readonly toastr: ToastrService,
    private readonly cdr: ChangeDetectorRef,
    private departmentService: DepartmentService,
    private mastersService: MastersService,
    private usersService: UsersService,

  ) {
    this.approvalRole = this.authService.computeUserRole();
    console.log(this.approvalRole);
  }
  //#endregion

  //#region 🔹 Lifecycle
  async ngOnInit(): Promise<void> {

    this.getDepartments();
    this.getStatus();
    await this.loadUserRaiseRequestHeaders(this.filters);
    console.log('Initial request headers:', this.userRole);
  }
  //#endregion


  //#region 🔹 Data Loading
  onFilter() {
    console.log("Filters:", this.filters);

    this.loadUserRaiseRequestHeaders(this.filters);
  }



  private async loadUserRaiseRequestHeaders(

    filters: any
  ): Promise<void> {
    this.raiseRequestService.getRaiseRequestHeadersAsync(filters.departmentId, filters.statusId, filters.searchText, filters.dateFrom.toISOString(), filters.dateTo.toISOString())
      .subscribe({
        next: (response) => {
          this.requestHeaders = response.data || [];
          this.filteredRequestHeaders = [...this.requestHeaders]
          this.cdr.detectChanges();
          console.log('Request headers:', this.requestHeaders);
        },
        error: (err) => {
          console.error('Error fetching raise request headers:', err);
        }
      });
  }


  private async loadRequestDetailsByHeaderId(headerId: number): Promise<void> {
    this.raiseRequestService.fetchRaiesRequestDetailsByHeaderId(headerId).subscribe({
      next: (response) => {
        this.requestDetails = response.data;
        this.requestUpdatePayload.id = headerId;

        if (this.approvalRole === 'SuperAdmin') {
          this.requestDetails.forEach((s: any) => s.statusId = 4);
        }

        this.getLoggedUserRemarks();
        this.cdr.detectChanges();
        console.log('Request details:', this.requestDetails);
      },
      error: (err) => {
        console.error('Error fetching request details:', err);
      }
    });
  }
  private getDepartments(): void {
    this.departmentService.fetchDepartmentsByUserContext().subscribe({
      next: ({ data }) => {
        this.departments = data || [];
        this.cdr.detectChanges();
      },
      error: (err) => console.error('Error fetching departments:', err)
    });
  }

  private getStatus(): void {
    this.mastersService.fatchStatus(1).subscribe({
      next: ({ data }) => {
        this.statusObj = data || [];
        this.cdr.detectChanges();
      },
      error: (err) => console.error('Error fetching departments:', err)
    });
  }
  //#endregion

  //#region 🔹 Modal Handling
  async openRequest(header: RaiesRequestHeader): Promise<void> {
    await this.loadRequestDetailsByHeaderId(header.id);
    this.userDetails = header;
    if (this.modalViewRequest) {
      this.modalViewRequest.open();
      this.cdr.detectChanges();
    } else {
      console.error('Modal component "modalViewRequest" is not available.');
    }
  }
  //#endregion

  //#region 🔹 Submit Request
  async submitRequest(): Promise<void> {
    if (this.requestUpdatePayload.statusId === 0) {
      this.toastr.error('Please select a status', 'Error');
      return;
    }

    const updatePayload = new RaiseRequestUpdate({
      id: this.requestUpdatePayload.id,
      statusId: this.requestUpdatePayload.statusId,
      remarks: this.requestUpdatePayload.remarks,
      RaiesRequestDetails: this.requestDetails.map(detail => ({
        id: detail?.id ?? 0,
        statusId: detail.statusId,
        itemType: ItemType[detail?.itemType],
        quantity: detail?.quantity ?? 0,
        remarks: detail?.remarks?.trim() ?? ''
      }))
    });
    console.log('Update Payload:', updatePayload);

    const confirmation = await Swal.fire({
      title: 'Submit Request?',
      text: 'Are you sure you want to submit this request for the selected items?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes',
      cancelButtonText: 'No'
    });

    if (confirmation.isConfirmed) {
      const response = await this.raiseRequestService.updateRaiseRequestByRoleAsync(updatePayload);
      this.isModalDismissed = response.isSucceeded;

      if (response.isSucceeded) {
        this.loadUserRaiseRequestHeaders(this.filters);
        this.toastr.success(response.message, 'Success');
        if (this.modalViewRequest) {
          this.modalViewRequest.close();
          this.cdr.detectChanges();
        }
      } else {
        this.toastr.error(response.message, 'Error');
      }

      this.cdr.detectChanges();
    }
  }
  //#endregion

  //#region 🔹 Approval Action Change
  onActionChange(row: any, action: string): void {
    // Example: set remarks automatically if rejected
    // if (action === 'Reject' && !row.remarks) {
    //   row.remarks = 'Rejected by approver';
    // }
  }
  //#endregion

  //#region 🔹 Role/Remarks Helpers
  determineRoleBasedStatusId(requestDetails: any) {
    if (this.approvalRole === 'SuperAdmin') {
      return requestDetails.adminStatusId;
    } else if (this.approvalRole === 'ITDepartmentHead') {
      return requestDetails.itHeadStatusId;
    } else {
      return requestDetails.deptStatusId;
    }
  }

  getLoggedUserRemarks() {
    let sourceField = '';

    if (this.approvalRole === 'NonITDepartmentHead') {
      sourceField = 'deptRemark';
    } else if (this.approvalRole === 'ITDepartmentHead') {
      sourceField = 'itHeadRemark';
    } else {
      sourceField = 'adminRemark';
    }

    this.requestDetails.forEach((s: any) => {

      // New combined allRemarks (skip empty/null ones)
      s.allRemarks = [
        s.remarks ? `Requester: ${s.remarks}` : '',
        s.deptRemark ? `Dept HOD: ${s.deptRemark}` : '',
        s.itHeadRemark ? `IT HOD: ${s.itHeadRemark}` : '',
        s.adminRemark ? `Admin: ${s.adminRemark}` : ''
      ].filter(r => r !== '').join(' || ');

      // Structured array
      s.allRemarksObj = [
        s.remarks ? { role: 'Requester', remark: s.remarks } : null,
        s.deptRemark ? { role: 'Dept HOD', remark: s.deptRemark } : null,
        s.itHeadRemark ? { role: 'IT HOD', remark: s.itHeadRemark } : null,
        s.adminRemark ? { role: 'Admin', remark: s.adminRemark } : null
      ].filter(r => r !== null);

      s.remarks = s[sourceField];

    });
  }
  //#endregion

  //#region 🔹 Remarks Modal
  selectedRemark: any[];

  openRemarkModal(allRemarks: any[]) {
    this.selectedRemark = allRemarks;

    const modalEl = document.getElementById('remarkModal');
    if (modalEl) {
      const modal = new Modal(modalEl, { backdrop: true });
      document.body.appendChild(modalEl); // ✅ ensure it's on top-level
      modal.show();
    }
  }



  isPending(h: RaiesRequestHeader): boolean {
    if (this.approvalRole === 'NonITDepartmentHead') {
      return !h.departmentalApprovalStatus || h.departmentalApprovalStatus === 'Pending';
    } else if (this.approvalRole === 'ITDepartmentHead') {
      return !h.itDepartmentHODApprovalStatus || h.itDepartmentHODApprovalStatus === 'Pending';
    } else if (this.approvalRole === 'SuperAdmin') {
      return !h.adminApprovalStatus || h.adminApprovalStatus === 'Pending';
    }
    return false;
  }

  isAllSelected(): boolean {
    const pending = this.filteredRequestHeaders?.filter(h => this.isPending(h));
    return pending && pending.length > 0 && pending.every(h => h.selected);
  }

  toggleAll(event: any): void {
    const checked = event.target.checked;
    this.filteredRequestHeaders?.filter(h => this.isPending(h)).forEach(h => h.selected = checked);
  }
  //#endregion

  private async processRequestAction(action: 'Approve' | 'Reject', status: number, confirmColor: string, icon: any, validatorMsg: string) {
    const selectedHeaders = this.filteredRequestHeaders?.filter(h => h.selected) || [];

    if (selectedHeaders.length === 0) {
      this.toastr.warning('No requests selected.', 'Warning');
      return;
    }

    const { value: remark, isConfirmed } = await Swal.fire({
      title: `${action} Request`,
      text: `Please enter ${action === 'Approve' ? 'a remark for accepting' : 'the reason for rejecting'} the selected request.`,
      input: 'textarea',
      inputPlaceholder: `Enter ${action === 'Approve' ? 'acceptance remark' : 'rejection reason'}...`,
      icon: icon,
      showCancelButton: true,
      confirmButtonText: action,
      confirmButtonColor: confirmColor,
      cancelButtonText: 'Cancel',
      inputValidator: (value) => {
        if (!value || value.trim().length === 0) {
          return validatorMsg;
        }
        return null;
      }
    });

    if (!isConfirmed) return;

    const payload = selectedHeaders.map(h => ({
      Id: h.id,
      HeaderId: h.raiesRequestHeaderId,
      Status: status,
      ItemType: 1,
      Quantity: h.quantity, // Defaulting to 1 as Quantity is not in Header
      Remark: remark
    }));

    try {
      const response = await this.raiseRequestService.updateRaiseRequestByRoleV2Async(payload);
      this.isModalDismissed = response?.isSucceeded || false;

      if (response?.isSucceeded) {
        this.loadUserRaiseRequestHeaders(this.filters);
        this.toastr.success(response.message, 'Success');
        if (this.modalViewRequest) {
          this.modalViewRequest.close();
        }
      } else {
        this.toastr.error(response?.message || 'Failed to process request', 'Error');
      }
    } catch (error) {
      console.error(`Error during ${action.toLowerCase()} request:`, error);
      this.toastr.error('An unexpected error occurred.', 'Error');
    } finally {
      this.cdr.detectChanges();
    }
  }

  async approveRequest() {
    await this.processRequestAction('Approve', 4, '#50CD89', 'question', 'Approve remark is required');
  }

  async rejectRequest() {
    await this.processRequestAction('Reject', 5, '#F1416C', 'warning', 'Rejection reason is required');
  }
}



