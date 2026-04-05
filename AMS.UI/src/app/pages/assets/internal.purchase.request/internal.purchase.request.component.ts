import { ChangeDetectorRef, Component, OnInit, ViewChild } from '@angular/core';
import { ColDef, GridApi, GridOptions, GridReadyEvent, IDatasource, IGetRowsParams, themeBalham } from 'ag-grid-community';
import { IDepartment } from 'src/app/models/dto/department/department';
import { DepartmentService } from 'src/app/services/department/department.service';
import { ModalConfig } from 'src/app/_metronic/partials/layout/modals/modal.config';
import { ModalComponent } from 'src/app/_metronic/partials/layout/modals/modal/modal.component';
import { MastersService } from 'src/app/services/masters/masters.service';
import { InternalPurchaseRequestService } from 'src/app/services/internalPurchaseRequest/internal-purchase-request.service';
import { ToastrService } from 'ngx-toastr';
import { AuthUtilityService } from 'src/app/services/_utilities/auth-utility.service';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-internal.purchase.request',

  templateUrl: './internal.purchase.request.component.html',
  styleUrl: './internal.purchase.request.component.scss'
})
export class InternalPurchaseRequestComponent implements OnInit {
  @ViewChild('modalPurchaseRequest') private modalPurchaseRequest: ModalComponent;

  public isEditMode: boolean = false;
  public isEditorReady: boolean = true;

  public purchaseRequestModalConfig: ModalConfig = {
    modalTitle: 'Internal Purchase Request',
    size: 'xl',
    dismissButtonLabel: 'Submit Request',
    closeButtonLabel: 'Cancel',
    isShowFooter: true,
    shouldDismiss: async () => {
      return await this.submitPurchaseRequest();
    },
  };

  async submitPurchaseRequest(): Promise<boolean> {
    // Validation
    if (!this.purchaseRequest.departmentId || this.purchaseRequest.departmentId === 0) {
      this.tostr.error('Please select a Budgeted Department.', 'Validation Error');
      return false;
    }
    if (!this.purchaseRequest.description || this.purchaseRequest.description.trim() === '') {
      this.tostr.error('Please enter a Description.', 'Validation Error');
      return false;
    }
    if (!this.purchaseRequest.amount || this.purchaseRequest.amount <= 0) {
      this.tostr.error('Please enter a valid Amount.', 'Validation Error');
      return false;
    }
    if (!this.purchaseRequest.remark1 || this.purchaseRequest.remark1.trim() === '') {
      this.tostr.error('Please enter Remark 1.', 'Validation Error');
      return false;
    }

    // Confirmation
    const actionText = this.isEditMode ? 'update' : 'submit';
    const ActionText = this.isEditMode ? 'Update' : 'Submit';

    const confirm = await Swal.fire({
      title: `Confirm ${ActionText}`,
      text: `Are you sure you want to ${actionText} this Purchase Request?`,
      icon: 'question',
      showCancelButton: true,
      confirmButtonText: `Yes, ${ActionText}!`,
      cancelButtonText: 'No, Cancel',
      cancelButtonColor: '#d33',
    });

    if (!confirm.isConfirmed) {
      return false;
    }

    try {
      const response = await this.iprService.createPurchaseRequest(this.purchaseRequest);

      if (response.isSucceeded) {
        Swal.fire('Success', response.message || 'Purchase Request submitted successfully.', 'success');
        this.resetForm();
        this.reloadGridData();
        return true;
      } else {
        Swal.fire('Error', response.message || 'Failed to submit Purchase Request.', 'error');
        return false;
      }
    } catch (error) {
      console.error('Error submitting purchase request:', error);
      Swal.fire('Error', 'An unexpected error occurred. Please try again.', 'error');
      return false;
    }
  }

  resetForm() {
    this.isEditMode = false;
    this.purchaseRequestModalConfig = {
      ...this.purchaseRequestModalConfig,
      modalTitle: 'Internal Purchase Request',
      dismissButtonLabel: 'Submit Request'
    };
    this.purchaseRequest = {
      id: 0,
      departmentId: 0,
      description: '',
      remark1: '',
      remark2: '',
      amount: 0,
      supplierTypeIds: []
    };
    this.cdr.detectChanges();
  }

  public theme = themeBalham;
  public rowHeight = 30;
  public gridHeight: string = '480px';
  public departments: IDepartment[];
  public supplierTypes: any[] = [];

  public approvalConfig: any[] = [];
  public currentUserId: number = 0;
  public isApprover: boolean = false;
  public approverLevel: number = 0;
  public isSuperAdmin: boolean = false;

  purchaseRequest: {
    id: number;
    departmentId: number;
    description: string;
    remark1: string;
    remark2: string;
    amount: number;
    supplierTypeIds: number[];
  } = {
      id: 0,
      departmentId: 0,
      description: '',
      remark1: '',
      remark2: '',
      amount: 0,
      supplierTypeIds: [] as number[]
    };

  onSupplierTypeChange(event: any) {
    const id = +event.target.value;

    if (event.target.checked) {
      this.purchaseRequest.supplierTypeIds.push(id);
    } else {
      const index = this.purchaseRequest.supplierTypeIds.indexOf(id);
      if (index > -1) {
        this.purchaseRequest.supplierTypeIds.splice(index, 1);
      }
    }
  }
  /**
   *
   */
  constructor(private departmentService: DepartmentService,
    private cdr: ChangeDetectorRef,
    private masterService: MastersService,
    private iprService: InternalPurchaseRequestService,
    private tostr: ToastrService,
    private authUtilityService: AuthUtilityService,
  ) {

  }
  ngOnInit(): void {
    const identity = this.authUtilityService.getCurrentUserIdentity();
    if (identity && identity.role) {
      // Role can come back as an array or a single string
      const userRoles = Array.isArray(identity.role) ? identity.role : [identity.role];
      this.isSuperAdmin = userRoles.includes('SuperAdmin');
    }

    this.getDepartment();
    this.getSupplierType();
    this.loadApprovalConfig();
  }

  //#region Approval Methods

  loadApprovalConfig() {
    const identity = this.authUtilityService.getCurrentUserIdentity();
    this.currentUserId = Number(identity?.nameid || 0);

    this.iprService.getApprovalConfig().subscribe({
      next: (response) => {
        if (response.isSucceeded && response.data) {
          this.approvalConfig = response.data;

          // Check if current user is an approver at any level
          const match = this.approvalConfig.find(c => c.approverUserId === this.currentUserId);
          if (match) {
            this.isApprover = true;
            this.approverLevel = match.approvalLevel;
          }
        }
        this.buildColumnDefs();
        this.reloadGridData();
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching approval config:', err);
        this.buildColumnDefs();
        this.reloadGridData();
      },
    });
  }

  canApproveRow(row: any): boolean {
    if (!this.isApprover || !row) return false;

    // Level 1 can only approve requests that are currently 'Pending'
    if (this.approverLevel === 1) {
      return row.statusName === 'Pending';
    }

    // Level 2 can only approve requests that are already 'L1 Approved'
    if (this.approverLevel === 2) {
      return row.statusName === 'L1 Approved';
    }

    return false;
  }

  async handleApprove(row: any) {
    const confirm = await Swal.fire({
      title: 'Approve Request',
      text: `Are you sure you want to approve request ${row.requestCode}?`,
      icon: 'question',
      showCancelButton: true,
      confirmButtonText: 'Yes, Approve',
      confirmButtonColor: '#28a745',
      cancelButtonText: 'Cancel',
    });

    if (!confirm.isConfirmed) return;

    try {
      const response = await this.iprService.approvePurchaseRequest(row.id);
      if (response.isSucceeded) {
        Swal.fire('Approved', response.message || 'Request approved successfully.', 'success');
        this.reloadGridData();
      } else {
        Swal.fire('Error', response.message || 'Failed to approve request.', 'error');
      }
    } catch (error) {
      console.error('Error approving request:', error);
      Swal.fire('Error', 'An unexpected error occurred.', 'error');
    }
  }

  async handleReject(row: any) {
    const { value: remark, isConfirmed } = await Swal.fire({
      title: 'Reject Request',
      text: `Rejecting request ${row.requestCode}`,
      input: 'textarea',
      inputLabel: 'Reason for rejection',
      inputPlaceholder: 'Enter rejection remark...',
      inputValidator: (value) => {
        if (!value || value.trim() === '') {
          return 'Please enter a rejection remark.';
        }
        return null;
      },
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes, Reject',
      confirmButtonColor: '#d33',
      cancelButtonText: 'Cancel',
    });

    if (!isConfirmed) return;

    try {
      const response = await this.iprService.rejectPurchaseRequest(row.id, remark);
      if (response.isSucceeded) {
        Swal.fire('Rejected', response.message || 'Request rejected successfully.', 'success');
        this.reloadGridData();
      } else {
        Swal.fire('Error', response.message || 'Failed to reject request.', 'error');
      }
    } catch (error) {
      console.error('Error rejecting request:', error);
      Swal.fire('Error', 'An unexpected error occurred.', 'error');
    }
  }

  //#endregion

  //#region Ag-Grid Methods
  public gridApi!: GridApi;
  public defaultColDef: ColDef = {
    editable: false,
    width: 120,
    suppressSizeToFit: true,
    filter: 'agTextColumnFilter',
    floatingFilter: true,
    filterParams: { filterOptions: ['contains', 'equals'], maxNumConditions: 1 },
  };
  public rowClassRules = {
    'row-expired': (params: any) => params.data?.endOfLifeStatusCode === 1
  };

  public columnDefs: ColDef[] = [];

  buildColumnDefs() {
    this.columnDefs = [
      { headerName: 'Request Code', field: 'requestCode', width: 160 },
      { headerName: 'Department', field: 'department', width: 150 },
      { headerName: 'Amount', field: 'amount', width: 120, cellClass: 'text-end' },
      {
        headerName: 'Status', field: 'statusName', width: 130,
        cellRenderer: (params: any) => {
          if (!params.value) return '';
          const statusMap: any = {
            'Pending': 'badge badge-light-warning',
            'L1 Approved': 'badge badge-light-info',
            'Fully Approved': 'badge badge-light-success',
            'Rejected': 'badge badge-light-danger',
          };
          const cls = statusMap[params.value] || 'badge badge-light-secondary';
          return `<span class="${cls}">${params.value}</span>`;
        }
      },
      { headerName: 'Supplier Types', field: 'supplierTypes', width: 200 },
      { headerName: 'L1 Approved By', field: 'l1ApprovedByUser', width: 140 },
      { headerName: 'L2 Approved By', field: 'l2ApprovedByUser', width: 140 },
      { headerName: 'Created By', field: 'createdByUser', width: 140 },
      {
        headerName: 'Created Date', field: 'createdDate', width: 140,
        valueFormatter: (params: any) => {
          if (!params.value) return '';
          return new Date(params.value).toLocaleDateString('en-IN');
        }
      },
      {
        headerName: 'Actions',
        field: 'id',
        width: 200,
        filter: false,
        sortable: false,
        cellRenderer: (params: any) => {
          if (!params.data) return '';
          const row = params.data;
          let html = '<div class="d-flex align-items-center h-100 w-100" style="gap: 5px;">';

          // Show Edit button only if request is still Pending and User is the one who created it.
          if (row.statusName === 'Pending' && row.createdBy === this.currentUserId) {
            html += `<button class="btn btn-warning btn-edit d-flex align-items-center gap-1" style="padding: 4px 8px; font-size: 12px; line-height: 1;" title="Edit">
                        <i class="bi bi-pencil-square" style="font-size: 12px; margin-top: 1px;"></i> <span style="margin-top: 1px;">Edit</span>
                     </button>`;
          }

          // Show Approve/Reject buttons only if user is the approver for the next level
          if (this.canApproveRow(row)) {
            html += `<button class="btn btn-success btn-approve d-flex align-items-center gap-1" style="padding: 4px 8px; font-size: 12px; line-height: 1;" title="Approve">
                        <i class="bi bi-check-lg" style="font-size: 12px; margin-top: 1px;"></i> <span style="margin-top: 1px;">Approve</span>
                     </button>`;
            html += `<button class="btn btn-danger btn-reject d-flex align-items-center gap-1" style="padding: 4px 8px; font-size: 12px; line-height: 1;" title="Reject">
                        <i class="bi bi-x-lg" style="font-size: 12px; margin-top: 1px;"></i> <span style="margin-top: 1px;">Reject</span>
                     </button>`;
          }

          // Show rejection remark if rejected
          if (row.statusId === 3 && row.rejectionRemark) {

            const formattedDate = row.rejectedDate
              ? new Date(row.rejectedDate).toLocaleDateString('en-IN')
              : '';

            html += `<span class="text-danger ms-1" title="Remark: ${row.rejectionRemark}&#10;Date: ${formattedDate}">
                        <i class="bi bi-info-circle text-danger fs-5"></i>
                     </span>`;
          }

          // Print button (Always visible)
          html += `<button class="btn btn-secondary btn-print d-flex align-items-center gap-1" style="padding: 4px 8px; font-size: 12px; line-height: 1;" title="Print">
                      <i class="bi bi-printer" style="font-size: 12px; margin-top: 1px;"></i> <span style="margin-top: 1px;">Print</span>
                   </button>`;

          html += '</div>';
          return html;
        },
        onCellClicked: (params: any) => {
          const target = params.event?.target as HTMLElement;
          if (!target || !params.data) return;

          if (target.closest('.btn-edit')) {
            this.openEditPurchaseRequest(params.data);
          } else if (target.closest('.btn-approve')) {
            this.handleApprove(params.data);
          } else if (target.closest('.btn-reject')) {
            this.handleReject(params.data);
          } else if (target.closest('.btn-print')) {
            this.openPrintPreview(params.data);
          }
        }
      },
    ];
  }


  public gridOptions: GridOptions = {
    rowModelType: 'infinite',
    pagination: true,
    paginationPageSize: 100,
    paginationPageSizeSelector: [100, 200, 300, 400, 500],
    cacheBlockSize: 100,
    maxBlocksInCache: 100,
    headerHeight: 40,
    groupHeaderHeight: 40
  };


  public onGridReady(params: GridReadyEvent): void {
    this.gridApi = params.api;
    this.gridApi.setGridOption('datasource', this.buildDatasource());
  }

  isDisposedOnly: boolean = false;
  isEndOfLifeOnly: boolean = false;

  private buildDatasource(): IDatasource {
    return {
      getRows: (params: IGetRowsParams) => {
        const pageIndex = params.startRow / (params.endRow - params.startRow);
        const pageSize = params.endRow - params.startRow;
        const filters = this.gridApi.getFilterModel();
        const sorting = this.gridApi.getColumnState().filter(col => col.sort).map(col => `${col.colId} ${col.sort}`).join(',');

        this.iprService.fetchPaginatedRequests(pageIndex + 1, pageSize, sorting, filters).subscribe({
          next: (response: any) => {
            const totalItems = response.headers?.get('pagination')
              ? JSON.parse(response.headers.get('pagination')).totalItems
              : 0;
            params.successCallback(response.body, totalItems);
          },
          error: (err: any) => {
            console.error('Error fetching purchase requests:', err);
            params.failCallback();
          }
        });
      },
    };
  }


  private reloadGridData(): void {
    if (this.gridApi) {
      this.gridApi.setGridOption('datasource', this.buildDatasource());
    }
  }

  openPurchaseRequest() {
    this.resetForm();
    this.isEditorReady = false;
    setTimeout(() => {
      this.isEditorReady = true;
      this.cdr.detectChanges();
    }, 50);
    this.modalPurchaseRequest.open();
  }

  openEditPurchaseRequest(row: any) {
    this.resetForm();
    this.isEditMode = true;
    this.purchaseRequestModalConfig = {
      ...this.purchaseRequestModalConfig,
      modalTitle: 'Edit Purchase Request',
      dismissButtonLabel: 'Update Request'
    };

    // Extract supplier type IDs from the comma-separated string
    let parsedSupplierTypeIds: number[] = [];
    const rawIds = row.supplierTypeIds || row.SupplierTypeIds;
    if (rawIds) {
      if (typeof rawIds === 'string') {
        parsedSupplierTypeIds = [...rawIds.split(',').map((id: string) => parseInt(id.trim(), 10)).filter((id: number) => !isNaN(id))];
      } else if (Array.isArray(rawIds)) {
        parsedSupplierTypeIds = [...rawIds.map(id => typeof id === 'string' ? parseInt(id, 10) : id)];
      }
    }
    this.purchaseRequest = {
      id: row.id,
      departmentId: row.departmentId,
      description: row.description || '',
      remark1: row.remark1 || '',
      remark2: row.remark2 || '',
      amount: row.amount || 0,
      supplierTypeIds: parsedSupplierTypeIds
    };

    // Force CKEditor to re-initialize with the populated description
    this.isEditorReady = false;
    setTimeout(() => {
      this.isEditorReady = true;
      this.cdr.detectChanges();
    }, 50);

    this.cdr.detectChanges();
    this.modalPurchaseRequest.open();
  }

  openPrintPreview(row: any) {
    const printWindow = window.open('', '_blank');
    if (!printWindow) {
      this.tostr.error('Please allow popups for this site to print', 'Popup Blocked');
      return;
    }

    const formattedDate = row.createdDate ? new Date(row.createdDate).toLocaleDateString('en-GB') : '';
    const amountStr = row.amount ? row.amount.toLocaleString('en-IN') : '0';

    const st = row.supplierTypes || '';
    const isManufacturer = st.includes('Manufacturer') ? 'checked' : '';
    const isOEM = st.includes('OEM') ? 'checked' : '';
    const isITDev = st.includes('IT Development') ? 'checked' : '';
    const isConsulting = st.includes('Consulting') ? 'checked' : '';
    const isSIPartner = st.includes('SI Partner') ? 'checked' : '';
    const isInfra = st.includes('Infra') ? 'checked' : '';
    const isOthers = st.includes('Others') ? 'checked' : '';

    const htmlContent = `
      <html>
        <head>
          <title>Purchase Request - ${row.requestCode}</title>
          <style>
            @page { size: A4; margin: 10mm; }
            body { font-family: Arial, sans-serif; font-size: 13px; color: #000; line-height: 1.4; }
            .logo-container { text-align: right; margin-bottom: 20px; }
            .logo { color: #005a9c; font-size: 32px; font-weight: bold; font-family: Arial, sans-serif; }
            
            .header-line { display: flex; justify-content: space-between; align-items: flex-end; border-bottom: 2px solid #005a9c; padding-bottom: 2px; margin-bottom: 10px; }
            .title { font-size: 14px; font-weight: bold; text-transform: uppercase; margin: 0; }
            .subtitle { font-size: 11px; font-style: italic; margin: 0; }
            .instruction { font-size: 11px; margin-bottom: 15px; color: #333; }
            
            table { width: 100%; border-collapse: collapse; margin-bottom: 20px; font-size: 12px; }
            th, td { border: 1px solid #000; padding: 6px 8px; }
            .table-top th { text-align: left; font-weight: normal; }
            .table-top td:first-child { width: 35%; }
            .table-top td:last-child { width: 65%; font-weight: bold; }
            
            .table-items th { text-align: center; background-color: #f6f6f6; font-weight: normal; font-size: 11px; }
            .table-items td { text-align: center; }
            .table-items td:nth-child(4) { text-align: left; }
            
            .justification-box { border: 1px solid #000; min-height: 120px;  margin-bottom: 20px; font-size: 13px; overflow: hidden; width: 100%; max-width: 100%; box-sizing: border-box; }
            .justification-box * { max-width: 100% !important; overflow-wrap: break-word !important; word-wrap: break-word !important; white-space: normal !important; }
            .justification-box table, .justification-box tbody, .justification-box tr { width: 100% !important; max-width: 100% !important; table-layout: fixed !important; border-collapse: collapse !important; margin: 0 !important; }
            .justification-box td, .justification-box th { word-break: break-all !important; white-space: pre-wrap !important; overflow-wrap: break-word !important; padding: 4px !important; }
            .justification-box img { max-width: 100% !important; height: auto !important; }
            .vendor-box { border: 1px solid #000; min-height: 80px; padding: 10px; margin-bottom: 30px; font-size: 13px; }
            
            .footer-area { display: flex; justify-content: space-between; margin-top: 20px; }
            .signatures { width: 60%; }
            .signature-block { margin-bottom: 30px; }
            .signature-block p { margin: 5px 0; font-size: 12px; }
            .signature-line { display: inline-block; border-bottom: 1px solid #000; }
            
            .supplier-box { border: 1px solid #000; padding: 10px; width: 30%; font-size: 11px; }
            .st-title { text-decoration: underline; margin-bottom: 10px; font-size: 11px; }
            .supplier-list { list-style: none; padding: 0; margin: 0; }
            .supplier-list li { margin-bottom: 6px; display: flex; align-items: center; }
            .supplier-list li input { margin-right: 8px; margin-top: 0; }
            
            .note { font-size: 11px; font-style: italic; margin-top: 20px; }
            .print-timestamp { text-align: right; font-size: 10px; color: #555; margin-top: 30px; border-top: 1px solid #ddd; padding-top: 5px; }
          </style>
        </head>
        <body>
          <div class="logo-container">
            <span class="logo">Haier</span>
          </div>
          
          <div class="header-line">
            <div class="title">Internal Purchase Request</div>
            <div class="subtitle">Haier Appliances Pvt Ltd.</div>
          </div>
          
          <div class="instruction">
            This form should be used for items that are not available from the Stockroom. This is an IT Purchase for goods/services relating to software and/or computers.
          </div>
          
          <table class="table-top">
            <tbody>
              <tr>
                <td>Department Name</td>
                <td>${row.department || ''}</td>
              </tr>
              <tr>
                <td>Requested by (Person Name)</td>
                <td>${row.createdByUser || ''}</td>
              </tr>
              <tr>
                <td>Estimated Amount</td>
                <td><strong>${amountStr}</strong></td>
              </tr>
            </tbody>
          </table>
          
          <div class="justification-box">
            <span style="font-weight: normal;">Justification:</span> ${row.description || ''}
          </div>
          
          <div class="vendor-box">
            <div style="font-weight: normal; margin-bottom: 5px;">Remarks:</div> 
            <div><strong>1:</strong> ${row.remark1 || ''}</div>
            <div style="margin-top: 5px;"><strong>2:</strong> ${row.remark2 || ''}</div>
          </div>
          
          <div class="footer-area">
            <div class="signatures">
              <div class="signature-block">
                <p>Name & Signature</p>
                <p>Created By - <strong>${row.createdByUser || ''}</strong></p>
                <p>Date : ${formattedDate}</p>
              </div>
              
              <div class="signature-block" style="margin-top: 20px;">
                <p>Name & Signature</p>
                <p>Approved By (L1) - <strong>${row.l1ApprovedByUser || 'Pending'}</strong></p>
                <p>Date : ${row.l1ApprovedDate ? new Date(row.l1ApprovedDate).toLocaleDateString('en-GB') : '(Pending)'}</p>
              </div>

              <div class="signature-block" style="margin-top: 20px;">
                <p>Name & Signature</p>
                <p>Approved By (L2) - <strong>${row.l2ApprovedByUser || 'Pending'}</strong></p>
                <p>Date : ${row.l2ApprovedDate ? new Date(row.l2ApprovedDate).toLocaleDateString('en-GB') : '(Pending)'}</p>
              </div>
              
              <div class="note">
                ****Attach approved specialized supplier list
              </div>
            </div>
            
            <div class="supplier-box">
              <div class="st-title">Supplier Type</div>
              <ul class="supplier-list">
                <li><input type="checkbox" ${isManufacturer}> Manufacturer</li>
                <li><input type="checkbox" ${isOEM}> OEM</li>
                <li><input type="checkbox" ${isITDev}> IT Development</li>
                <li><input type="checkbox" ${isConsulting}> Consulting</li>
                <li><input type="checkbox" ${isSIPartner}> SI Partner</li>
                <li><input type="checkbox" ${isInfra}> Infra & Networking</li>
                <li><input type="checkbox" ${isOthers}> Others</li>
              </ul>
            </div>
          </div>
          
          <div class="print-timestamp">
             Printed on: ${new Date().toLocaleString('en-IN', { hour12: true, day: '2-digit', month: 'short', year: 'numeric', hour: '2-digit', minute: '2-digit' })}
          </div>

          <script>
            window.onload = function() {
              setTimeout(function() {
                window.print();
                window.onafterprint = function() { window.close(); }
              }, 500);
            }
          </script>
        </body>
      </html>
    `;

    printWindow.document.open();
    printWindow.document.write(htmlContent);
    printWindow.document.close();
  }

  clearAllFilters() {
    if (this.gridApi) {
      this.gridApi.setFilterModel(null);
    }
  }

  public editorConfig = {
    height: 300,
    versionCheck: false,
    extraPlugins: 'colorbutton,font,justify,print,tableresize,uploadimage,uploadfile,pastefromword,scayt,autogrow,div,showblocks',
    removePlugins: 'notification',
    scayt_autoStartup: true,
    allowedContent: true,
    toolbar: [
      { name: 'document', items: ['Source', '-', 'Cut', 'Copy', 'Paste', 'PasteText', 'PasteFromWord', '-', 'Undo', 'Redo'] },
      { name: 'clipboard', items: ['Find', 'Replace', '-', 'SelectAll', 'RemoveFormat'] },
      { name: 'editing', items: ['Scayt'] },
      { name: 'styles', items: ['Styles', 'Format', 'Font', 'FontSize'] },
      { name: 'basicstyles', items: ['Bold', 'Italic', 'Underline', 'Strike', 'Subscript', 'Superscript'] },
      { name: 'colors', items: ['TextColor', 'BGColor'] },
      { name: 'paragraph', items: ['NumberedList', 'BulletedList', '-', 'Outdent', 'Indent', '-', 'Blockquote', 'CreateDiv'] },
      { name: 'align', items: ['JustifyLeft', 'JustifyCenter', 'JustifyRight', 'JustifyBlock'] },
      { name: 'insert', items: ['Image', 'ImageEnhanced', 'Table', 'HorizontalRule', 'Smiley', 'SpecialChar'] },
      { name: 'tools', items: ['Maximize', 'ShowBlocks'] }
    ],
  };
  getDepartment() {
    this.departments = [];
    this.departmentService.fetchDepartmentsByUserContext().subscribe({
      next: (response) => {
        this.departments = response.data;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching brands:', err);
      },
    });

  }
  getSupplierType() {
    this.masterService.fetchSupplierType().subscribe({
      next: (response) => {
        this.supplierTypes = response.data;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching brands:', err);
      },
    });

  }
}
