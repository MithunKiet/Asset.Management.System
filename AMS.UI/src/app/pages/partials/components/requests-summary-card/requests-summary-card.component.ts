import { CommonModule, DatePipe } from '@angular/common';
import { ChangeDetectorRef, Component, Input, ViewChild } from '@angular/core';
import { RouterModule } from '@angular/router';
import { RaiesRequestHeader } from 'src/app/models/dto/raiseRequest/raies-request-header.dto';
import { RaiseRequestService } from 'src/app/services/transaction/raiseRequest/raise-request.service';
import { ModalComponent, ModalConfig, ModalsModule } from "src/app/_metronic/partials";
import { FormsModule } from '@angular/forms';   // ✅ Import this
import { RaiseRequestUpdate } from 'src/app/models/dto/raiseRequest/raies-request-update.dto';
import Swal from 'sweetalert2';
import { ToastrService } from 'ngx-toastr';
import { ItemType } from 'src/app/models/enums/item-type.enum';
import { AuthService } from 'src/app/modules/auth/services/auth.service';
import { UserRole } from 'src/app/models/enums/user-role.enum';
import { Modal } from 'bootstrap';

@Component({
  selector: 'app-requests-summary-card',
  standalone: true,
  imports: [DatePipe, RouterModule, CommonModule, ModalsModule, FormsModule],
  templateUrl: './requests-summary-card.component.html',
  styleUrl: './requests-summary-card.component.scss'
})
export class RequestsSummaryCardComponent {
  //#region 🔹 Inputs
  @Input() viewAllLink: string | any[] = ['/transaction/view-raise-request'];
  @Input() title: string = 'New Requests';
  //#endregion

  //#region 🔹 Properties
  requestHeaders: RaiesRequestHeader[] = [];
  requestDetails: any[] = [];
  requestHeaderId: number = 0;
  userDetails: RaiesRequestHeader | null = null;
  currentUser: any;
  requestUpdatePayload: RaiseRequestUpdate = new RaiseRequestUpdate();
  approvalRole: UserRole | null = null;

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
  //#endregion

  //#region 🔹 Constructor
  constructor(
    private authService: AuthService,
    private readonly raiseRequestService: RaiseRequestService,
    private readonly toastr: ToastrService,
    private readonly cdr: ChangeDetectorRef
  ) {
    this.approvalRole = this.authService.computeUserRole();
    console.log(this.approvalRole);
  }
  //#endregion

  //#region 🔹 Lifecycle
  async ngOnInit(): Promise<void> {
    await this.loadUserRaiseRequestHeaders();
  }
  //#endregion

  //#region 🔹 Data Loading
  private async loadUserRaiseRequestHeaders(): Promise<void> {
    this.raiseRequestService.fetchPendingRaiseRequestsByRole().subscribe({
      next: (response) => {
        this.requestHeaders = response.data;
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
        await this.loadUserRaiseRequestHeaders();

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
        s.remarks ? `User: ${s.remarks}` : '',
        s.deptRemark ? `Dept HOD: ${s.deptRemark}` : '',
        s.itHeadRemark ? `IT HOD: ${s.itHeadRemark}` : '',
        s.adminRemark ? `Admin: ${s.adminRemark}` : ''
      ].filter(r => r !== '').join(' || ');

      // Structured array
      s.allRemarksObj = [
        s.remarks ? { role: 'User', remark: s.remarks } : null,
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
  //#endregion
}
