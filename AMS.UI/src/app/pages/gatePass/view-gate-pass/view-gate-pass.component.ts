import { DatePipe } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit, ViewChild } from '@angular/core';
import { AllCommunityModule, ColDef, GridApi, GridOptions, GridReadyEvent, ICellRendererParams, IDatasource, IGetRowsParams, ModuleRegistry, RowSelectionModule, themeBalham } from 'ag-grid-community';
import { ToastrService } from 'ngx-toastr';
import { MultipleActionButtonComponent } from 'src/app/_metronic/partials/agGrid/multiple-action-button/multiple-action-button.component';
import { ModalConfig } from 'src/app/_metronic/partials/layout/modals/modal.config';
import { ModalComponent } from 'src/app/_metronic/partials/layout/modals/modal/modal.component';
import { IBranch } from 'src/app/models/dto/branch/branch';
import { ApproveGatePassRequest } from 'src/app/models/dto/gate-pass/approve-gate-pass.modal';
import { GatePassListDto } from 'src/app/models/dto/gate-pass/gate-pass.model';
import { IGatePassInventoryDto } from 'src/app/models/dto/gate-pass/gatePassInventoryDto';
import { IGatePassDetail } from 'src/app/models/dto/gate-pass/IGatePassDetails';
import { UserRole } from 'src/app/models/enums/user-role.enum';
import { AuthService } from 'src/app/modules/auth/services/auth.service';
import { AuthUtilityService } from 'src/app/services/_utilities/auth-utility.service';
import { BranchService } from 'src/app/services/branches/branch.service';
import { GatePassService } from 'src/app/services/gate-pass/gatePass.services';
import Swal from 'sweetalert2';

ModuleRegistry.registerModules([RowSelectionModule, AllCommunityModule]);

@Component({
  selector: 'app-view-gate-pass',
  templateUrl: './view-gate-pass.component.html',
  styleUrl: './view-gate-pass.component.scss'
})
export class ViewGatePassComponent implements OnInit {

  public theme = themeBalham;
  public gridApi!: GridApi;
  public gridHeight: string = '480px';
  public gatePassList: GatePassListDto[] = [];
  selectedGatePassData: any = null;
  selectedApprovalData: any = null;
  loggedInUserId: number = 0; // later replace with actual login user id
  approvalRemark: string = '';
  approvalRole: UserRole | null = null;
  selectedStatus: string = 'Pending';
  isConditionDropdownVisible: boolean = false;
  public editGatePass!: GatePassListDto;

  ReturnableDate: any;
  // public gatePassDto: GatePassListDto = new GatePassListDto();
  public isEditMode = false;
  public isReturnable = false;
  public dateError = false;
   public branches: IBranch[];
  selectedAsset: any = null;
  selectedItemsList: any[] = [];
loggedUserRole: string | null = null;
  public selectedDate: Date = new Date(); // default today
  public isModalDismissed = true;
  public gatePassDto: IGatePassInventoryDto = {
    id: 0,
    model: '',
    purchaseDate: null,
    vendorname: '',
    vendoraddress: '',
    through: '',
    purpose: '',
    fromlocationId:0,
    tolocationId:0,
    userId: 0,
    remark: '',
    pickupBy: '',
    pickupContactNo: 0,
    returnableDate: null,          // ✅ correct name
    selectedAssets: []
  };



  @ViewChild('modalApprovalDetails') private modalApprovalDetails?: ModalComponent;
  @ViewChild('modalGatePassDetails') private modalGatePassDetails?: ModalComponent;
  @ViewChild('modalNewGatePassEdit', { static: false }) private modalNewGatePassEdit?: ModalComponent;

  constructor(
    private gatePassService: GatePassService,
    private toastr: ToastrService,
    private cdr: ChangeDetectorRef,
    private datePipe: DatePipe,
    private authService: AuthService,private authUtilityService: AuthUtilityService,private branchService: BranchService
  ) {
    this.loggedInUserId = this.authService.getLoggedInUserId();
    this.approvalRole = this.authService.computeUserRole();
    this.loggedUserRole = this.authUtilityService.getUserRole();
  }

  ngOnInit(): void {
    this.setGridHeight();
  }

  // Resize Handler
  onResize() {
    this.setGridHeight();
    this.getBranch();
  }

  setGridHeight() {
    const screenHeight = window.screen.height;
    this.gridHeight = `${Math.floor(screenHeight * 0.7)}px`;
  }

      getBranch() {
    this.branches = []; // Clear existing models
    this.branchService.fetchActivateBranches().subscribe({
      next: (response) => {
        if (response?.data) {
          this.branches = response.data;
          this.cdr.detectChanges();
        } else {
          //console.warn("No models received for brand:", brandId, "asset:", assetId);
        }
      },
      error: (err) => console.error("Error fetching models:", err),
    });
  }
  // -----------------------------------------------------------
  // AG GRID DEFAULT SETTINGS
  // -----------------------------------------------------------
  public defaultColDef: ColDef = {
    editable: false,
    sortable: true,
    filter: true,
    resizable: true,
  };

  // -----------------------------------------------------------
  // COLUMN DEFINITIONS
  // -----------------------------------------------------------
  public columnDefs: ColDef[] = [
    {
      field: 'gatePassId',
      headerName: 'Actions',
      width: 120,
      pinned: 'left',
      cellRenderer: MultipleActionButtonComponent,
      cellRendererParams: (params: any) => ({
        //onEditModalOpen: this.openEditGatePass.bind(this),
    //      onEditModalOpen: () => {
    //   // ✅ INLINE ROLE CHECK
    //   if (this.loggedUserRole === "Admin" ) {
    //     this.toastr.warning(
    //       'Admin users are not allowed to edit Gate Pass',
    //       'Access Denied'
    //     );
    //     return;
    //   }

    //   this.openEditGatePass(params.data);
    // },

     onEditModalOpen:
      this.loggedUserRole === "Admin"
        ? null
        : this.openEditGatePass.bind(this),
        onViewClick: this.handleNavigateToViewPage.bind(this),
        onDelete: this.deleteGatePass.bind(this),
      }),
      filter: false
    },
    {
      field: 'myApprovalStatus',
      headerName: 'My Action',
      width: 130,
      filter: false,
      sortable: false,
      cellRenderer: (params: any) => {

        const val = params.value;

        if (!val) {
          return `<span class="badge bg-warning">No Action</span>`;
        }

        if (val === 'Approved') {
          return `<span class="badge bg-success">Approved</span>`;
        }

        if (val === 'Rejected') {
          return `<span class="badge bg-danger">Rejected</span>`;
        }

        return `<span class="badge bg-warning">Pending</span>`;
      }
    },

    {
      field: 'currentStatus',
      headerName: 'Overall Status',
      width: 120,

      cellRenderer: (params: ICellRendererParams) => {
        const val = params.value ?? '';

        let badgeClass = 'bg-secondary';
        if (val === 'Pending') badgeClass = 'bg-warning';
        if (val === 'Approved') badgeClass = 'bg-success';
        if (val === 'Rejected') badgeClass = 'bg-danger';

        return `
      <span class="status-link badge ${badgeClass}">
        ${val}
      </span>
    `;
      },

      onCellClicked: (params: any) => {
        if (!params.data) return;
        this.openApprovalPopup(params.data); // ➜ Modal open
      }
    },


    {
      field: 'gatePassNumber',
      headerName: 'Gate Pass No',
      pinned: 'left',
      width: 150,
      cellRenderer: (params: any) => {
        if (!params.value) return '';
        return `<span class="link-cell">${params.value}</span>`;
      },
      onCellClicked: (params: any) => {
        if (params.value) {
          this.openGatePassPopup(params.data);
        }
      }
    }
    ,
    { field: 'model', headerName: 'Model', width: 140 },
    { field: 'vendorName', headerName: 'Vendor Name', width: 170 },
    { field: 'vendorAddress', headerName: 'Vendor Address', width: 170 },
    { field: 'remark', headerName: 'Remark', width: 170 },
    { field: 'purpose', headerName: 'Purpose', width: 150 },
    { field: 'through', headerName: 'Through', width: 150 },
    { field: 'pickupBy', headerName: 'Pickup By', width: 150 },
    { field: 'pickupContactNo', headerName: 'Pickup Contact No', width: 150 },
    { field: 'fromlocationName', headerName: 'From Location', width: 150 },
    { field: 'tolocationName', headerName: 'To Location', width: 150 },
    {
      field: 'returnableDate',
      headerName: 'Return Date',
      cellRenderer: (params: any) => this.datePipe.transform(params.value, 'dd-MM-yyyy')
    },
    {
      field: 'createdDate',
      headerName: 'Created Date',
      cellRenderer: (params: any) => this.datePipe.transform(params.value, 'dd-MM-yyyy')
    },

    // { field: 'assetCount', headerName: 'Assets', width: 100 }
  ];

  // -----------------------------------------------------------
  // GRID OPTIONS
  // -----------------------------------------------------------
  public gridOptions: GridOptions = {
    rowModelType: 'infinite',
    pagination: true,
    paginationPageSize: 100,
    paginationPageSizeSelector: [100, 200, 300, 400, 500],
    cacheBlockSize: 100,
    maxBlocksInCache: 100,
    headerHeight: 30, // ✅ Set header row height
    groupHeaderHeight: 40 // ✅ Set height for grouped headers (optional)
  };



  // -----------------------------------------------------------
  // GRID READY
  // -----------------------------------------------------------
  public onGridReady(params: GridReadyEvent): void {
    this.gridApi = params.api;
    this.applyStatusFilter(this.selectedStatus);
    this.gridApi.setGridOption('datasource', this.buildDatasource());
  }

  onStatusChange() {
    this.applyStatusFilter(this.selectedStatus);
  }

  applyStatusFilter(status: string) {

    if (!this.gridApi) return;

    // 🔹 Set filter model
    const filterModel: any = {};

    if (status) {
      filterModel.currentStatus = {
        filterType: 'text',
        type: 'equals',
        filter: status
      };
    }

    // 🔹 Apply filter
    this.gridApi.setFilterModel(filterModel);

    // 🔹 Reload backend data
    this.gridApi.setGridOption('datasource', this.buildDatasource());
    this.gridApi.refreshInfiniteCache();
  }



  // -----------------------------------------------------------
  // DATA SOURCE FOR SERVER SIDE PAGINATION
  // -----------------------------------------------------------
  private buildDatasource(): IDatasource {
    return {
      getRows: (params: IGetRowsParams) => {
        const pageIndex = params.startRow / (params.endRow - params.startRow);
        const pageSize = params.endRow - params.startRow;
        const filters = this.gridApi.getFilterModel();
        const sorting = this.gridApi.getColumnState().filter(col => col.sort).map(col => `${col.colId} ${col.sort}`).join(',');
        this.gatePassService.getGatePassList(pageIndex + 1, pageSize, sorting, filters).subscribe({
          next: response => {
            const totalItems = response.headers?.get('pagination') ? JSON.parse(response.headers.get('pagination')).totalItems : 0;
            params.successCallback(response.body, totalItems);
            console.log('Data fetch successfully', response.body);
          },
          error: () => {
            this.toastr.error('Failed to fetch models');
            params.failCallback();
          },
        });
      },
    };
  }

  public handleNavigateToViewPage(Purchase: GatePassListDto): void {
    const gatePassNumber = Purchase?.gatePassNumber;
    if (!gatePassNumber) {
      console.warn('Order Purchase Code missing');
      return;
    }
    this.gatePassService.generatePoInfoPdf(gatePassNumber).subscribe({

      next: (data: Blob) => {
        // Construct a name for the downloaded file
        // const fileName = `purchaseorderInfo_${new Date().getTime()}.pdf`;

        // Create a Blob URL from the response
        const blobUrl = URL.createObjectURL(data);

        window.open(blobUrl, '_blank');
        // Optional: Clean up memory after short delay
        setTimeout(() => URL.revokeObjectURL(blobUrl), 5000);
      },
      error: (err) => {
        console.error('Failed to open asset info PDF:', err);
      },
    });

    // if (orderPurchaseCode?.purchaseOrderNumber) {
    //   const encryptedId = this.encryption.encryptData(orderPurchaseCode.orderPurchaseCode);
    //   const baseUrl = window.location.origin;

    //   const targetUrl = `${baseUrl}/purchaseOrder/view-po?data=${encodeURIComponent(encryptedId)}`;

    //   // Open popup
    //   window.open(
    //     targetUrl,
    //     'ViewPOPopup',
    //     'width=1200,height=800,scrollbars=yes,resizable=yes'
    //   );
    // } else {
    //   console.warn('purchaseOrderNumber is missing!');
    // }
  }


  openGatePassPopup(row: GatePassListDto) {
    this.selectedGatePassData = row; // Access assets also
    this.modalGatePassDetails?.open();
    this.cdr.detectChanges();
  }

  public modalGatePassDetailsConfig: ModalConfig = {
    modalTitle: 'Details',
    closeButtonLabel: 'Close',
    size: 'xl',
    shouldDismiss: async () => true,
  };


  public modalApprovalDetailsConfig: ModalConfig = {
    modalTitle: 'Approval Details',
    closeButtonLabel: 'Close',
    size: 'lg',
    shouldDismiss: async () => true
  };

  openApprovalPopup(row: any) {
    console.log("Approval Data:", row.approvals);
    this.selectedApprovalData = row;
    this.modalApprovalDetails?.open();
    this.cdr.detectChanges();
  }

  // -----------------------------------------------------------
  // ACTION HANDLERS
  // -----------------------------------------------------------
  openViewGatePass(row: GatePassListDto) {
    window.open(`/view-gate-pass-details/${row.gatePassId}`, "_blank");
  }

  public modalNewGatePassEditModel: ModalConfig = {
    modalTitle: 'Update Gate pass',
    dismissButtonLabel: 'Add',
    closeButtonLabel: 'Cancel',
    size: 'xl',
    shouldDismiss: async () => {
      await this.updateGatePass();
      return this.isModalDismissed;
    },
  };

  async openEditGatePass(row: any): Promise<void> {

    this.isEditMode = true;
    await new Promise<void>((resolve) => {
    this.branchService.fetchActivateBranches().subscribe({
      next: (response) => {
        this.branches = response?.data ?? [];
        resolve();
      },
      error: () => resolve()
    });
  });
    this.gatePassDto = {
      id: row.gatePassId,
      model: row.model,
      purchaseDate: row.purchaseDate ? new Date(row.purchaseDate) : null,
      vendorname: row.vendorName,
      vendoraddress: row.vendorAddress,
      through: row.through,
      purpose: row.purpose,
      fromlocationId:row.fromlocationId,
      tolocationId:row.tolocationId,
      userId: row.userId ?? this.loggedInUserId,
      remark: row.remark,
      pickupBy: row.pickupBy,
      pickupContactNo: row.pickupContactNo,

      // ✅ IMPORTANT (capital R)
      returnableDate: row.returnableDate ? new Date(row.returnableDate) : null,

      // ✅ ASSETS
      selectedAssets: (row.assets ?? []).map((a: any) => ({
        assetInventoryId: a.assetInventoryId,
        adminAssetCode: a.adminAssetCode,
        serialNumber: a.serialNumber,
        asset: a.asset,
        assetType: a.assetType,
        model: a.model,
        originalValue: a.originalValue
      }))
    };

    this.selectedDate = new Date(row.createdDate);
    this.isReturnable = this.gatePassDto.model === 'Returnable';

    await this.modalNewGatePassEdit?.open();
  }




  async updateGatePass() {

    if (!this.gatePassDto.vendorname || !this.gatePassDto.purpose) {
      this.toastr.warning('Please fill required fields');
      return;
    }
    this.gatePassDto.returnableDate =
      this.isReturnable
        ? this.gatePassDto.returnableDate
        : null;

    try {
      const response = await this.gatePassService.createGatePass(this.gatePassDto);

      if (response?.message) {
        this.toastr.success(response.message);
      } else {
        this.toastr.success('Gate Pass Updated Successfully!');
      }

      // ✅ close modal
      //this.modalNewGatePassEdit?.dismiss();

      // ✅ refresh grid
      this.refreshGatePassList();

    } catch (error: any) {

      if (error?.error?.message) {
        this.toastr.error(error.error.message);
      } else {
        this.toastr.error('Something went wrong while updating Gate Pass');
      }
    }
  }







  deleteGatePass(row: GatePassListDto) {
    this.toastr.warning("Delete API not implemented", "Warning");
  }




  canTakeAction(): boolean {

    const loggedUserId = this.authService.getLoggedInUserId();
    const approvals = this.selectedGatePassData.approvals;

    const myRow = approvals.find((x: any) => x.approverUserId === loggedUserId);
    if (!myRow) return false;

    // If my approval already done → no button
    if (myRow.status !== "Pending") return false;

    // If my level > 1 → previous level must be approved
    const previousLevel = approvals.find((x: any) => x.levelOrder === (myRow.levelOrder - 1));

    if (previousLevel && previousLevel.status !== "Approved") {
      return false;
    }

    return true;
  }

  async approveGatePass() {

    const payload: ApproveGatePassRequest = {
      gatePassId: this.selectedGatePassData.gatePassId,
      remark: this.approvalRemark,
      action: 'Approved'
    };

    try {
      const response: string = await this.gatePassService.approveGatePassAsync(payload);

      switch (response) {

        case 'Success':
          this.toastr.success("Gate Pass Approved Successfully!");

          // 🟢 APPROVAL REMARK CLEAR
          this.approvalRemark = '';
          this.modalGatePassDetails?.close();
          // 🟢 GRID REFRESH
          setTimeout(() => {
            this.refreshGatePassList();
          }, 300);


          return;

        case 'AlreadyActionDone':
          this.toastr.warning("You have already taken action for this Gate Pass.");
          return;

        case 'NotAuthorized':
          this.toastr.error("You are not authorized to approve this Gate Pass.");
          return;

        default:
          this.toastr.info(response);
          return;
      }

    } catch (error) {
      console.error("Approve Error:", error);
      this.toastr.error("Something went wrong!", "Error");
    }
  }


  async rejectGatePass() {

    const payload: ApproveGatePassRequest = {
      gatePassId: this.selectedGatePassData.gatePassId,
      remark: this.approvalRemark,
      action: 'Rejected'
    };

    try {
      const response: string = await this.gatePassService.approveGatePassAsync(payload);

      switch (response) {

        case 'GatePassRejected':
        case 'Rejected':
          this.toastr.success("Gate Pass Rejected Successfully!");

          this.approvalRemark = "";
          this.modalGatePassDetails?.close();

          setTimeout(() => {
            this.refreshGatePassList();
          }, 300);

          return;

        case 'AlreadyActionDone':
          this.toastr.warning("Action already taken.");
          return;

        case 'NotAuthorized':
          this.toastr.error("Not authorized");
          return;

        default:
          this.toastr.info(response);
          return;
          this.toastr.info(response);
      }

    } catch (error) {
      console.error("Reject Error:", error);
      this.toastr.error("Something went wrong!", "Error");
    }
  }


  refreshGatePassList() {

    // 1️⃣ Grid datasource reset → यह सबसे ज़रूरी है
    if (this.gridApi) {
      this.gridApi.setGridOption('datasource', this.buildDatasource());
    }

    // 2️⃣ UI redraw
    this.gridApi.refreshInfiniteCache();
    this.gridApi.redrawRows();

    // 3️⃣ Angular change detection
    this.cdr.detectChanges();
  }

  onModelChange() {
    this.isReturnable = this.gatePassDto.model === 'Returnable';

    if (!this.isReturnable) {
      this.gatePassDto.returnableDate = null;
      this.dateError = false;
    }
  }


  enforceMaxLength(event: any) {
    const v = event.target.value;
    if (v.length > 10) {
      event.target.value = v.slice(0, 10);
      this.gatePassDto.pickupContactNo = Number(v.slice(0, 10));
    }
  }


}
