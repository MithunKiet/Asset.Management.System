import { ChangeDetectorRef, Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Location } from "src/app/models/dto/location/location";
import { BranchRequestDto } from 'src/app/models/dto/branch/branchRequestDto';
import { RegionRequestDto } from 'src/app/models/dto/region/regionRequestDto';
import { DepartmentRequestDto } from 'src/app/models/dto/department/departmentRequestDto';
import { DesignationRequestDto } from 'src/app/models/dto/designation/designationRequestDto';
import { UsersRequestDto } from 'src/app/models/dto/users/userRequestDto';
import { Role } from 'src/app/models/login-response.model';
import { AuthUtilityService } from 'src/app/services/_utilities/auth-utility.service';

import { ToastrService } from 'ngx-toastr';
import { IAppUsers, ILicenseType } from 'src/app/models/dto/users/appUsers';
import { ModalComponent, ModalConfig } from 'src/app/_metronic/partials';
import {
  AllCommunityModule,
  ColDef,
  GridApi,
  GridOptions,
  GridReadyEvent,
  IGetRowsParams,
  ModuleRegistry,
  RowSelectionModule,
  IDatasource,
  themeBalham,
} from 'ag-grid-community';
import { IUsers } from 'src/app/models/dto/users/user';
import Swal from 'sweetalert2';


import { BranchService } from 'src/app/services/branches/branch.service';
import { StatusCheckBoxComponent } from 'src/app/_metronic/partials/agGrid/status-check-box/status-check-box.component';
import { UsersService } from 'src/app/services/users/Users.service';
import { DataEncryptionService } from 'src/app/services/shared/data-encryption.service';
import { UserGroupDto } from 'src/app/models/dto/users/usergroup';
import { MastersService } from 'src/app/services/masters/masters.service';
import { MultipleActionButtonComponent } from 'src/app/_metronic/partials/agGrid/multiple-action-button/multiple-action-button.component';
import { JwtPayload } from 'src/app/models/jwt-payload.model';
import { WarehouseService } from 'src/app/services/warehouse/warehouse.service';
import { Modal } from 'bootstrap';

// Register required AG Grid Modules
ModuleRegistry.registerModules([RowSelectionModule, AllCommunityModule]);

@Component({
  selector: 'app-users',
  templateUrl: './users.component.html',
  styleUrl: './users.component.scss'
})

export class UsersComponent implements OnInit {

  /**
 * AG Grid API reference, set after onGridReady.
 */
  isEditMode: boolean = false;
  public gridApi!: GridApi;
  public theme = themeBalham;
  public isModalDismissed = true;
  public warehouses: any;
  currentUserIdentity: JwtPayload | null = null;
  public isValidateSucceeded: boolean = false;
  public updateSapAdminCode: boolean = false;
  public showInvalidMastserBtn: boolean = false;
  invalidMasterList: any[] = [];
  selectedDepartmentIds: number[] = [];
  departmentList: any[] = [];
  public requestNumber: string = '';
  currentUserId!: number;
  @ViewChild('modalImportUser') private modalImportUser?: ModalComponent;
  @ViewChild('fileImport') fileInput!: ElementRef<HTMLInputElement>;
  constructor(
    private warehouseService: WarehouseService,
    private cdr: ChangeDetectorRef,
    private mastersService: MastersService,
    private authUtilityService: AuthUtilityService,
    private toastr: ToastrService,
    private userService: UsersService,
    private branchService: BranchService, private encryption: DataEncryptionService,
  ) {
    this.currentUserIdentity = this.authUtilityService.getCurrentUserIdentity();
    console.log('Current User Identity:', this.currentUserIdentity);
  }

  public defaultColDef: ColDef = {
    width: 150,
    suppressSizeToFit: true,
    filter: 'agTextColumnFilter',
    filterParams: { filterOptions: ['contains'], maxNumConditions: 1 },
    editable: true,
    floatingFilter: true,
  };



  public columnDefs: ColDef[] = [
    {
      field: 'id', headerName: 'Actions', width: 100,
      cellRenderer: MultipleActionButtonComponent,
      cellRendererParams: (params: any) => ({
        onEditModalOpen: this.handleOpenUpdateUserModal.bind(this),
        onItemDelete: this.handleDeleteUser.bind(this),
        onDepartmentMap: () => this.openDepartmentModal(params.data.id),
      }),
      pinned: 'left',
      filter: false,
      editable: false,

    },
    {
      field: 'id',
      headerName: 'Mappings',
      editable: false,
      filter: false,
      width: 70,
      pinned: 'left',
      cellRenderer: (params: any) => {
        const data = params.data;

        if (!data?.id) return '';

        const button = document.createElement('button');
        button.className = 'btn btn-icon cursor-pointer';
        button.title = 'User Mapping(SBU,BM)';

        const icon = document.createElement('i');
        icon.className = 'bi bi-diagram-3 text-warning fs-4';

        button.appendChild(icon);

        button.addEventListener('click', () => {
          this.openMappingModal(data);
        });

        return button;
      }
    },
    {
      field: 'isActive',
      headerName: 'Status',
      editable: false,
      sortable: false,
      filter: false,
      cellRenderer: StatusCheckBoxComponent,
      cellRendererParams: (params: any): {
        onStatusToggle: (id: any) => void;
      } => ({
        onStatusToggle: this.handleUpdateUserStatus.bind(this),
      }),
    },


    // status
    {
      field: 'employeeCode',
      headerName: 'Employee Code',
      filter: 'agTextColumnFilter',
      filterParams: { filterOptions: ['contains'], maxNumConditions: 1 },
      cellRenderer: (params: any) => {
        const { value, data } = params;
        if (!data?.id) return value || '';
        const encryptedId = this.encryption.encryptData(data.id + '#' + data.employeeCode);
        const baseUrl = window.location.origin;
        const targetUrl = `${baseUrl}/asset-detail?data=${encodeURIComponent(encryptedId)}`;
        // Return clickable anchor, actual open logic inside onclick
        return `
      <a 
        href="${targetUrl}" 
        target="_blank"
        rel="noopener noreferrer"
        style=" color: blue;"
      >
        ${value}
      </a>
    `;

      }
    },
    {
      field: 'workdayId',
      headerName: 'Work Day Id',
      filter: 'agTextColumnFilter',
      filterParams: { filterOptions: ['contains'], maxNumConditions: 1 },
    },
    {
      field: 'departmentName',
      headerName: 'Department',
      filter: 'agTextColumnFilter',
      filterParams: { filterOptions: ['contains'], maxNumConditions: 1 },
    },
    {
      field: 'fullName',
      headerName: 'Name',
      editable: true,

      filter: 'agTextColumnFilter',
      filterParams: { filterOptions: ['contains'], maxNumConditions: 1 },
    },
    {
      field: 'userName',
      headerName: 'Email Id',

      filter: 'agTextColumnFilter',
      filterParams: { filterOptions: ['contains'], maxNumConditions: 1 },
    },
    {
      field: 'branchName',
      headerName: 'Branch',
      filter: 'agTextColumnFilter',
      filterParams: { filterOptions: ['contains'], maxNumConditions: 1 },
    },
    {
      field: 'locationName',
      headerName: 'Location',
      filter: 'agTextColumnFilter',
      filterParams: { filterOptions: ['contains'], maxNumConditions: 1 },
    },

    {
      field: 'personalPhoneNumber',
      headerName: 'Phone Number',
      filter: 'agTextColumnFilter',
      filterParams: { filterOptions: ['contains'], maxNumConditions: 1 },
    },

    {
      field: 'designationName',
      headerName: 'Hr Position',
      filter: 'agTextColumnFilter',
      filterParams: { filterOptions: ['contains'], maxNumConditions: 1 },
    },

    {
      field: 'gender',
      headerName: 'Gender',
      filter: 'agTextColumnFilter',
      filterParams: { filterOptions: ['contains'], maxNumConditions: 1 },
    },

    {
      field: 'newExternalPositionText',
      headerName: 'External Position',
      filter: 'agTextColumnFilter',
      filterParams: { filterOptions: ['contains'], maxNumConditions: 1 },
    },
  ];

  public gridOptions: GridOptions = {
    rowModelType: 'infinite',
    pagination: true,
    paginationPageSize: 50,
    paginationPageSizeSelector: [50, 100, 150, 200, 250],
    cacheBlockSize: 50,
    maxBlocksInCache: 50,
    headerHeight: 20,
    groupHeaderHeight: 40,
  };

  isDismmissed = true;
  genderOptions = ['Male', 'Female'];
  mappingOptions = ['SBU', 'BM', 'BCM'];
  selectedMapping = 'SBU'; // ✅ default selected
  userPositions: { value: number; label: string }[] = [
    { value: 1, label: 'New' },
    { value: 0, label: 'Existing' }
  ];
  isGenderSelected = false;  // Track gender selection
  masterLocations: Location[] = [];
  masterBranch: BranchRequestDto[] = [];
  masterRegion: RegionRequestDto[] = [];
  masterDepartment: DepartmentRequestDto[] = [];
  masterusergroup: UserGroupDto[] = [];
  selectedUserGroups: string[] = [];
  showUserGroupDropdown = false;


  masterDesignation: DesignationRequestDto[] = [];
  masterRole: Role[] = [];
  userCreate: UsersRequestDto = new UsersRequestDto();
  masterReportingTo: IAppUsers[] = [];
  previouslyHeldBy: IAppUsers[] = [];
  licenseType: ILicenseType[] = [];

  imgSrc: string = 'assets/default-profile.png'; // Default Image
  @ViewChild('modalDepartment') modalDepartment!: ModalComponent;

  departmentModalConfig: ModalConfig = {
    modalTitle: 'Department List',
    size: 'md',
    isShowFooter: false,
    shouldDismiss: async () => true
  };
  clearAllFilters() {
    this.gridApi.setFilterModel(null);   // clears all filters
    this.gridApi.onFilterChanged();      // refresh grid after clearing
  }






  // ViewChild Reffrence
  @ViewChild('modalCreateUser') private modalCreateUser: ModalComponent | undefined;
  //@ViewChild('modalUpdateUser') private modalUpdateUser: ModalComponent | undefined;

  /**
    * Modal config for creating a Department.
    */
  createUserModalConfig: ModalConfig = {
    modalTitle: 'Create User',
    dismissButtonLabel: 'Add User',
    closeButtonLabel: 'Cancel',
    size: 'xl',
    shouldDismiss: async () => {
      await this.handleCreateUser();
      console.log('Checking if dismiss is allowed... for Users');
      return this.isDismmissed;
    },
  };

  public onGridReady(params: GridReadyEvent): void {
    this.gridApi = params.api;
    this.gridApi.setGridOption('datasource', this.buildDatasource());
  }


  private buildDatasource(): IDatasource {
    return {
      getRows: (params: IGetRowsParams) => {
        const pageIndex = params.startRow / (params.endRow - params.startRow);
        const pageSize = params.endRow - params.startRow;
        const filters = this.gridApi.getFilterModel();
        const sortModel = params.sortModel;

        const sort = sortModel
          .map(s => `${s.colId} ${s.sort}`)
          .join(',');


        this.userService
          .fetchPaginatedUsers(pageIndex + 1, pageSize, sort, filters)
          .subscribe({
            next: (response) => {
              console.log(response);
              const totalItems = response.headers?.get('pagination')
                ? JSON.parse(response.headers.get('pagination')).totalItems
                : 0;
              params.successCallback(response.body, totalItems);
            },
            error: (error) => {
              console.error('Error fetching paginated user:', error);
              this.toastr.error('Failed to fetch user');
              params.failCallback();
            },
          });
      },
    };
  }

  /**
* Rebuilds the datasource to reload the grid data.
*/
  private reloadGridData(): void {
    if (this.gridApi) {
      this.gridApi.setGridOption('datasource', this.buildDatasource());
    }
  }

  ngOnInit(): void {
    this.loadMasterBranch();
    this.loadMasterDepartments();
    this.loadMasterRole();
    this.loadPreviousHeldUsers();
    this.LoadLicenseType();
    this.LoadMasterUserGroup();
    console.log(this.userCreate)
  }

  // Trigger Hidden File Input
  triggerFileUpload() {
    const fileInput = document.getElementById('imgFileUpload') as HTMLInputElement;
    fileInput.click();
  }





  async loadMasterBranch(): Promise<void> {
    this.masterBranch = [];
    this.branchService.fetchBranches().subscribe({
      next: (response) => {
        this.masterBranch = response.data;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching branches:', err);
      }
    });
  }

  onBranchChange(): void {
    this.masterLocations = [];
    this.masterRegion = [];
    if (this.userCreate.branchId) {

      this.userService.fetchLocationsByBranch(this.userCreate.branchId).subscribe({
        next: (response) => {
          this.masterLocations = response.data;
          if (this.masterLocations.length > 0 && this.userCreate.branchId == 1) {
            this.userCreate.locationId = this.masterLocations[0].id;
          }
          this.cdr.detectChanges();
        },
        error: (err) => {
          console.error('Error fetching locations:', err);
        }
      });

      this.userService.fetchRegionsByBranch(this.userCreate.branchId).subscribe({
        next: (response) => {
          this.masterRegion = response.data;

          // Automatically select the first region if available
          if (this.masterRegion.length > 0) {
            this.userCreate.regionId = this.masterRegion[0].id;
            if (this.currentUserIdentity?.department === 'Logistics') {
              this.getActiveWarehousesByRegion(this.userCreate.regionId);
            }
          } else {
            this.userCreate.regionId = 0; // Reset if no region is available
          }
          this.cdr.detectChanges();
        },
        error: (err) => {
          console.error('Error fetching region:', err);
        }
      });

    } else {
      this.masterLocations = []; // Clear branches if no location selected  
      this.masterRegion = [];
    }
  }

  toggleUserGroupDropdown(): void {
    this.showUserGroupDropdown = !this.showUserGroupDropdown;
  }

  async loadMasterDepartments(): Promise<void> {

    this.userService.fetchDepartments().subscribe({
      next: (response) => {
        this.masterDepartment = response.data;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching masterDepartments:', err);
      },
    });
  }

  async LoadMasterUserGroup(): Promise<void> {

    this.mastersService.fetchUserGroup().subscribe({
      next: (response) => {
        this.masterusergroup = response.data;
        console.log("Master User Groups:", this.masterusergroup);
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching masterusergroups:', err);
      },
    });
  }


  onDepartmentChange(): void {
    this.masterDesignation = [];

    if (this.userCreate.departmentId) {
      this.userService.fetchDesignationByDepartment(this.userCreate.departmentId).subscribe({
        next: (response) => {
          this.masterDesignation = response.data;
          // this.masterDesignation.
          // this.userCreate.designationId=0;
          this.cdr.detectChanges();
        },
        error: (err) => {
          console.error('Error fetching region:', err);
        }
      });
    } else {
      this.masterDesignation = []; // Clear branches if no location selected  
    }
  }

  updateReportingManager(selectedId: number) {
    const selectedUser = this.masterReportingTo.find(user => user.id == selectedId);
    this.userCreate.reportingManager = selectedUser ? selectedUser.designationName : '';
  }

  async loadMasterRole(): Promise<void> {
    this.userService.fetchRoles().subscribe({
      next: (response) => {
        this.masterRole = response.data;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching  masterRole:', err);
      },
    });
  }

  async loadReportingToUsers(): Promise<void> {
    this.masterReportingTo = [];
    if (this.userCreate.departmentId) {
      this.userService.fetchReportingTo(this.userCreate.departmentId).subscribe({
        next: (response) => {
          this.masterReportingTo = response.data;
          this.cdr.detectChanges();
        },
        error: (err) => {
          console.error('Error fetching reporting users:', err);
        },
      });
    }
    else {
      this.masterReportingTo = [];
    }
  }

  async loadPreviousHeldUsers(): Promise<void> {
    this.previouslyHeldBy = [];
    this.userService.fetchPreviouslyHeldBy().subscribe({
      next: (response) => {
        this.previouslyHeldBy = response.data;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching previous users:', err);
      },
    });
  }

  async LoadLicenseType(): Promise<void> {
    this.licenseType = [];
    this.userService.fetchLicenseType().subscribe({
      next: (response) => {

        this.licenseType = response.data;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching license type:', err);
      },
    });
  }

  autoResize(event: Event): void {
    const textarea = event.target as HTMLTextAreaElement;
    textarea.style.height = 'auto';
    textarea.style.height = textarea.scrollHeight + 'px';
  }


  restrictNumericInput(event: KeyboardEvent) {
    const charCode = event.which ? event.which : event.keyCode;
    if (charCode < 48 || charCode > 57) {
      event.preventDefault(); // Prevent non-numeric characters
    }
  }
  updateEmail() {
    const { firstName, lastName, payRoleType } = this.userCreate;

    if (!firstName || !lastName) {
      this.userCreate.personalEmail = '';
      return;
    }

    const cleanFirstName = firstName.toLowerCase().trim().replace(/\s+/g, '');
    const cleanLastName = lastName.toLowerCase().trim().replace(/\s+/g, '');

    let domain = '';

    if (payRoleType == 1) {
      domain = '@haierindia.com';
    } else if (payRoleType == 0) {
      domain = '@ex.haierindia.com';
    }

    this.userCreate.personalEmail = `${cleanFirstName}.${cleanLastName}${domain}`;
  }


  async loadOffRoleEmployeeCode(): Promise<void> {
    this.userService.fetchOffRoleEmployeeCode().subscribe({
      next: (response) => {
        this.userCreate.employeeCode = response.data.toString();
        console.log(this.userCreate.employeeCode);
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching reporting users:', err);
      },
    });
  }

  clearEmployeeCode() {
    console.log("Clearing employeeCode...");
    this.userCreate.employeeCode = "";
    this.cdr.detectChanges();
  }

  async openAddUserModal() {
    this.isEditMode = false;
    this.userCreate = new UsersRequestDto();
    this.userCreate.newExternalPosition = 0;
    this.userCreate.doj = new Date();
    this.userCreate.grouping = [];
    this.cdr.detectChanges();

    if (this.modalCreateUser) {
      return await this.modalCreateUser.open();
    } else {
      console.error('Modal User is not available.');
    }
  }

  //#region Start Crete,Update,Delete New User

  public async handleCreateUser(): Promise<void> {

    this.isDismmissed = false;

    if (!this.userCreate.gender) {
      this.toastr.error('Please select Gender.', 'Validation Error');
      return;
    }

    if (!Number(this.userCreate.branchId)) {
      this.toastr.error('Please select branch.', 'Validation Error');
      return;
    }

    if (!Number(this.userCreate.locationId)) {
      this.toastr.error('Please select Location.', 'Validation Error');
      return;
    }

    if (!Number(this.userCreate.regionId)) {
      this.toastr.error('Please select region.', 'Validation Error');
      return;
    }

    if (this.currentUserIdentity?.department === 'Logistics') {
      if (!Number(this.userCreate.warehouseId)) {
        this.toastr.error('Please select warehouse.', 'Validation Error');
        return;
      }
    }

    if (!this.userCreate.employeeCode) {
      this.toastr.error('Please enter employeeCode.', 'Validation Error');
      return;
    }

    if (!this.userCreate.workdayId) {
      this.toastr.error('Please enter workId.', 'Validation Error');
      return;
    }

    if (!this.userCreate.firstName) {
      this.toastr.error('Please select First Name.', 'Validation Error');
      return;
    }

    if (!this.userCreate.lastName) {
      this.toastr.error('Please enter last Name.', 'Validation Error');
      return;
    }
    if (!Number(this.userCreate.departmentId)) {
      this.toastr.error('Please select department.', 'Validation Error');
      return;
    }

    if (!Number(this.userCreate.designationId)) {
      this.toastr.error('Please select designation.', 'Validation Error');
      return;
    }

    if (!this.userCreate.personalPhoneNumber) {
      this.toastr.error('Please Enter  Phone Number.', 'Validation Error');
      return;
    }


    if (this.userCreate.payRoleType == 1) {
      if (this.userCreate.licenseTypeId == 0) {
        this.toastr.error('Please Select License Type.', 'Validation Error');
        return;
      }
    }

    if (this.userCreate.payRoleType == 1) {
      if (!this.userCreate.grouping || this.userCreate.grouping.length === 0) {
        this.toastr.error('Please Select User Grouping.', 'Validation Error');
        return;
      }
    }

    // if (!Number(this.userCreate.reportingUserId)) {
    //   this.toastr.error('Please Select Reporting To.', 'Validation Error');
    //   return;
    // }
    console.log(this.userCreate);
    const result = await Swal.fire({
      title: 'Are you sure?',
      text: this.userCreate.id === 0 ? 'Do you want to add user?' : 'Do you want to update user?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes',
      cancelButtonText: 'Cancel',
    });
    if (result.isConfirmed) {
      const response = await this.userService.createUsers(this.userCreate);
      this.isDismmissed = response.isSucceeded;
      if (response.isSucceeded) {
        this.toastr.success(response.message, 'Success!');
        this.reloadGridData();
        this.userCreate = new UsersRequestDto();
      } else {
        this.toastr.error(response.message, 'Error!');
      }
    }


  }


  public async handleOpenUpdateUserModal(createUser: IUsers): Promise<void> {
    console.log('Opening update modal for user:', createUser);
    this.isEditMode = true;
    // Assign all fields from createUser to userCreate

    this.userCreate = new UsersRequestDto({
      id: createUser.id ?? 0,
      workdayId: createUser.workdayId ?? '',
      employeeCode: createUser.employeeCode ?? '',

      // Basic Info
      firstName: createUser.firstName ?? '',
      lastName: createUser.lastName ?? '',
      gender: createUser.gender ?? 'Male',

      // Contact
      personalPhoneNumber: createUser.personalPhoneNumber ?? '',
      personalEmail: createUser.userName ?? '', // assuming personalEmail stored as userName

      // Employment
      doj: createUser.doj ?? null,
      newExternalPosition: createUser.newExternalPosition ?? 1,
      //positionType: createUser.positionType ?? 1,
      payRoleType: createUser.payRoleType ?? 1,
      previouslyHeldBy: createUser.previouslyHeldBy ?? 0,

      // Hierarchy
      regionId: createUser.regionId ?? 0,
      branchId: createUser.branchId ?? 0,
      divisionId: createUser.divisionId ?? 0,
      departmentId: createUser.departmentId ?? 0,
      designationId: createUser.designationId ?? 0,
      reportingUserId: createUser.reportingUserId ?? 0,
      //reportingManager: createUser.reportingManager ?? '',
      locationId: createUser.locationId ?? 0,
      warehouseId: createUser.warehouseId ?? 0,

      // // Access Control
      grouping: createUser.userGroups.map(item => item.userGroupDirectoryId),
      applicationUserRole: createUser?.roles?.[0]?.name ?? 'BasicUser',
      licenseTypeId: createUser.licenseTypeId ?? 0,
    });
    console.log('Opening update modal for user:', this.userCreate);

    // Fire any dependent logic
    this.getActiveWarehousesByRegion(createUser.regionId ?? 0);

    this.onBranchChange();
    this.onDepartmentChange();
    this.loadPreviousHeldUsers();
    this.loadReportingToUsers();
    console.log(this.userCreate);
    // Open modal with updated labels
    if (this.modalCreateUser) {
      this.modalCreateUser.modalConfig.modalTitle = 'Update User';
      this.modalCreateUser.modalConfig.dismissButtonLabel = 'Update User';
      this.modalCreateUser.modalConfig.closeButtonLabel = 'Cancel';
      await this.modalCreateUser.open();
    } else {
      console.error('Modal User is not available.');
    }

    this.cdr.detectChanges();
  }




  public async handleDeleteUser(createUser: IUsers): Promise<void> {

    const result = await Swal.fire({
      title: 'Confirm Deletion',
      text: 'This action will permanently delete the item. Are you sure you want to proceed?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes!',
      cancelButtonColor: '#d33',
      cancelButtonText: 'No, cancel!',
    });

    if (result.isConfirmed) {
      try {
        const response = await this.userService.deleteUser(createUser.id);
        if (response.isSucceeded) {
          this.toastr.success(response.message, 'Success!');
          // Refresh grid data
          this.reloadGridData();
        } else {
          this.toastr.error(response.message, 'Error!');
        }
      } catch (error) {
        this.toastr.error('Failed to delete user', 'Error!');
        console.error('Error deleting user:', error);
      }
    }
  }

  //#endregion End Crete,Update,Delete New User


  downloadUserExcel() {
    const filters = this.gridApi.getFilterModel();
    const sorting = this.gridApi.getColumnState().filter(col => col.sort).map(col => `${col.colId} ${col.sort}`).join(',');

    this.userService.exportExcelFile(sorting, filters).subscribe({
      next: (data: Blob) => {
        // Construct a name for the downloaded file
        const fileName = `Users_${new Date().getTime()}.xlsx`;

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

  public async handleUpdateUserStatus(id: number): Promise<void> {
    try {
      const response = await this.userService.updateStatus(id);
      if (response.isSucceeded) {
        this.toastr.success('User status updated successfully!');
      } else {
        this.toastr.error(response.message, 'Error!');
      }
    } catch (error) {
      this.toastr.error('Failed to update user status');
      console.error('Error updating user status:', error);
    }
  }

  onFirstNameChange(value: string) {
    this.userCreate.firstName = value.trim();
    console.log('First Name:', this.userCreate.firstName);
  }
  onLastNameChange(value: string) {
    this.userCreate.lastName = value.trim();
    console.log('Last Name:', this.userCreate.lastName);
  }


  selectRole(applicationRole: string) {
    this.userCreate.applicationUserRole = applicationRole;

  }
  async getActiveWarehousesByRegion(regionId: number): Promise<void> {
    this.warehouses = [];
    this.warehouseService.fatchActiveWarehousesByRegion(regionId).subscribe({
      next: (response) => {
        this.warehouses = response.data; // Assuming ApiResponse has a `data` field.
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching organizations:', err);
      }
    });
  }
  async onRegionChange(event: Event): Promise<void> {
    const selectedRegionId = Number((event.target as HTMLSelectElement).value);
    this.getActiveWarehousesByRegion(selectedRegionId);
    this.userCreate.warehouseId = 0
  }

  //#region User Template
  downloadUserTemplate() {
    this.userService.exportUserTemplate().subscribe({
      next: (data: Blob) => {
        // Construct a name for the downloaded file
        const fileName = `User_${new Date().getTime()}.xlsx`;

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
  //#endregion

  async openUserImport() {
    if (this.modalImportUser) {

      this.updateSapAdminCode = false;
      if (this.fileInput) {
        this.fileInput.nativeElement.value = '';
      }
      this.cdr.detectChanges();
      await this.modalImportUser.open();

    } else {
      console.error('Create Import modal is not available.');
    }
  }

  public importUserModalConfig: ModalConfig = {
    modalTitle: 'Import data card',
    dismissButtonLabel: 'Import',
    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      await this.importUserAsync()
      return this.isModalDismissed;
    },
  };

  selectedFile: File | null = null;
  async importUserAsync(): Promise<void> {
    // console.log(this.requestNumber)
    this.isModalDismissed = false;
    if (!this.isValidateSucceeded) {
      this.toastr.error('Please validate file first.', 'Validation Error');
      return;
    }
    if (!this.selectedFile) {
      this.toastr.error('Please select a file before uploading.', 'Validation Error');
      return;
    }

    try {
      const result = await Swal.fire({
        title: 'Are you sure?',
        text: 'Do you want to import the Asset Inventory?',
        icon: 'warning',
        showCancelButton: true,
        confirmButtonText: 'Yes, Import',
        cancelButtonText: 'Cancel',
      });
      if (result.isConfirmed) {


        this.userService.triggerUserDataImport(this.requestNumber, this.updateSapAdminCode).subscribe({
          next: (response: any) => {
            if (response.isSucceeded) {
              this.toastr.success(response.message);
              this.reloadGridData();
            } else {
              this.toastr.error(response.message, "Error");
            }
            this.cdr.detectChanges();
            //console.log(this.assetDashboard);
          },
          error: (err: any) => {
            console.error('Error fetching organizations:', err);
          }
        });

      }

    } catch (error) {
      this.toastr.error('File upload failed. Please try again.', 'Error');
    }
  }

  async validateFile() {
    await this.validateUserFile();

    console.log(this.selectedFile)

  }

  async validateUserFile(): Promise<void> {

    this.isModalDismissed = false;
    if (!this.selectedFile) {
      this.toastr.error('Please select a file before validate.', 'Validation Error');
      return;
    }

    try {
      const result = await Swal.fire({
        title: 'Are you sure?',
        text: 'Do you want to import the User Data?',
        icon: 'warning',
        showCancelButton: true,
        confirmButtonText: 'Yes, Import',
        cancelButtonText: 'Cancel',
      });
      if (result.isConfirmed) {
        const response = await this.userService.validateUserFile(this.selectedFile);

        const { isSucceeded, message, data } = response;

        this.isValidateSucceeded = isSucceeded;

        // Show invalid master button only if invalid entries are found
        this.showInvalidMastserBtn = !!data?.invalidEntries?.length;
        this.invalidMasterList = data?.invalidEntries || [];
        if (isSucceeded) {
          this.requestNumber = data?.requestId || '';
          this.toastr.success(message);
          this.reloadGridData();
        } else {
          this.toastr.error(message, "Error");
        }

        this.cdr.detectChanges();

      }

    } catch (error) {
      this.toastr.error('File upload failed. Please try again.', 'Error');
    }
  }

  @ViewChild('modalInvalidMaster') private modalInvalidMaster?: ModalComponent;
  async showInvalidMaster() {

    if (this.modalInvalidMaster) {
      await this.modalInvalidMaster.open();
    } else {
      console.error('Create model modal is not available.');
    }
  }

  onFileSelected(event: Event): void {
    const inputElement = event.target as HTMLInputElement;
    const file = inputElement.files?.[0];

    if (!file) return;

    if (!this.isValidFileType(file.type)) {
      this.showError('Invalid file type! Please upload an Excel file (.xlsx or .xls).', inputElement);
      return;
    }

    if (!this.isValidFileSize(file.size)) {
      this.showError('File size exceeds the 5MB limit.', inputElement);
      return;
    }
    this.showInvalidMastserBtn = false;
    this.selectedFile = file;
  }

  private isValidFileType(fileType: string): boolean {
    const allowedTypes = [
      'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',
      'application/vnd.ms-excel'
    ];
    return allowedTypes.includes(fileType);
  }

  private isValidFileSize(fileSize: number): boolean {
    const MAX_SIZE = 50 * 1024 * 1024; // 5MB
    return fileSize <= MAX_SIZE;
  }

  private showError(message: string, inputElement: HTMLInputElement): void {
    this.toastr.error(message, 'Validation Error');
    this.selectedFile = null;
    inputElement.value = ''; // Clear the file input field
  }

  public invalidMasterModalConfig: ModalConfig = {
    modalTitle: 'Invalid Master',
    hideDismissButton: () => true,

    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      await this.importUserAsync()
      return this.isModalDismissed;
    },
  };



  //#region User Mapping
  filterSbu = { name: '' };
  filterBm = { branch: '', state: '', region: '' };
  filterBcm = { location: '', code: '', branch: '', state: '' };

  displayedSbuList: any[] = [];
  displayedBmList: any[] = [];
  displayedBcmList: any[] = [];

  onSearchMapping() {
    this.displayedSbuList = this.sbuDepartmentList.filter(x =>
      (this.filterSbu.name ? x.name?.toLowerCase().includes(this.filterSbu.name.toLowerCase()) : true)
    );
    this.displayedBmList = this.bmBranchList.filter(x =>
      (this.filterBm.branch ? x.name?.toLowerCase().includes(this.filterBm.branch.toLowerCase()) : true) &&
      (this.filterBm.state ? x.state?.toLowerCase().includes(this.filterBm.state.toLowerCase()) : true) &&
      (this.filterBm.region ? x.region?.toLowerCase().includes(this.filterBm.region.toLowerCase()) : true)
    );
    this.displayedBcmList = this.bcmLocationList.filter(x =>
      (this.filterBcm.location ? x.name?.toLowerCase().includes(this.filterBcm.location.toLowerCase()) : true)
      //(this.filterBcm.code ? x.code?.toLowerCase().includes(this.filterBcm.code.toLowerCase()) : true) &&
      //(this.filterBcm.branch ? x.branch?.toLowerCase().includes(this.filterBcm.branch.toLowerCase()) : true) &&
      //(this.filterBcm.state ? x.state?.toLowerCase().includes(this.filterBcm.state.toLowerCase()) : true)
    );
  }

  openDepartmentModal(id: number) {
    this.currentUserId = id;
    this.userService.getDepartmentList(id).subscribe({
      next: (res) => {
        this.departmentList = res.map(d => ({
          ...d,
          selected: Boolean(d.isMapped)
        }));

        this.cdr.detectChanges();
        this.modalDepartment.open();
      },
      error: err => console.error(err)
    });


  }





  // Checkbox toggle
  toggleAllDepartments(event: any) {
    const checked = event.target.checked;
    this.departmentList.forEach(d => d.selected = checked);
  }

  // SAVE
  saveSelectedDepartments() {

    const selectedIds = this.departmentList
      .filter(d => d.selected)
      .map(d => d.id);

    if (selectedIds.length === 0) {
      this.toastr.warning('Please select at least one department');
      return;
    }
    const payload = {
      userId: this.currentUserId,          // 🔹 use stored userId
      departmentIds: selectedIds
    };
    this.userService.saveSelectedDepartments(payload)
      .subscribe({
        next: res => {
          if (res.isSucceeded) {
            this.toastr.success(res.message);

            // 🔹 IMPORTANT: reset selections after save
            this.departmentList.forEach(d => d.selected = false);

            this.modalDepartment.close();
          } else {
            this.toastr.error(res.message);
          }
        },
        error: err => {
          this.toastr.error(err?.error?.message || 'Something went wrong');
        }
      });
  }



  mappingUserId: number;
  mappingUser: any;
  openMappingModal(user: any): void {
    this.sbuDepartmentList = [];
    this.bmBranchList = [];
    this.bcmLocationList = [];
    this.filterSbu = { name: '' };
    this.filterBm = { branch: '', state: '', region: '' };
    this.filterBcm = { location: '', code: '', branch: '', state: '' };
    this.displayedSbuList = [];
    this.displayedBmList = [];
    this.displayedBcmList = [];
    this.selectedMapping = 'SBU';
    this.mappingUser = user;
    this.mappingUserId = user.id;
    this.getSBUDepartmentMappings();
    this.cdr.detectChanges();
    const modalEl = document.getElementById('userMappings');
    if (modalEl) {
      const modal = new Modal(modalEl, { backdrop: true });
      document.body.appendChild(modalEl);
      modal.show();
    }

  }



  sbuDepartmentList: any[] = [];
  getSBUDepartmentMappings() {
    this.userService.getSBUDepartmentMappings(this.mappingUserId).subscribe({
      next: (res) => {
        this.sbuDepartmentList = res.map(d => ({
          ...d,
          selected: Boolean(d.isMapped)
        }));
        this.onSearchMapping();
        this.cdr.detectChanges();
        console.table(this.sbuDepartmentList);
      },
      error: err => console.error(err)
    });
  }

  bmBranchList: any[] = [];
  getBMBranchMappings() {
    this.userService.getBCMBranchMappings(this.mappingUserId).subscribe({
      next: (res) => {
        this.bmBranchList = res.map(d => ({
          ...d,
          selected: Boolean(d.isMapped)
        }));
        this.onSearchMapping();
        this.cdr.detectChanges();
        console.table(this.bmBranchList);
      },
      error: err => console.error(err)
    });
  }

  bcmLocationList: any[] = [];
  getBCMLocationMappings() {
    this.userService.getBCMLocationMappings(this.mappingUserId).subscribe({
      next: (res) => {
        this.bcmLocationList = res.map(d => ({
          ...d,
          selected: Boolean(d.isMapped)
        }));
        this.onSearchMapping();
        this.cdr.detectChanges();
        console.table(this.bcmLocationList);
      },
      error: err => console.error(err)
    });
  }

  onMappingChange(value: string) {
    console.log('Selected:', value);
    if (value == 'SBU') {
      this.getSBUDepartmentMappings();
    } else if (value == 'BM') {
      this.getBMBranchMappings();
    } else if (value == 'BCM') {
      this.getBCMLocationMappings();
    }
  }

  isAllSbuSelected(): boolean {
    return this.displayedSbuList.length > 0 && this.displayedSbuList.every(d => d.selected);
  }

  toggleAllSbu(event: any): void {
    const isChecked = event.target.checked;
    this.displayedSbuList.forEach(d => d.selected = isChecked);
  }

  isAllBMSelected(): boolean {
    return this.displayedBmList.length > 0 && this.displayedBmList.every(b => b.selected);
  }

  toggleAllBM(event: any): void {
    const isChecked = event.target.checked;
    this.displayedBmList.forEach(b => b.selected = isChecked);
  }

  isAllBCMSelected(): boolean {
    return this.displayedBcmList.length > 0 && this.displayedBcmList.every(l => l.selected);
  }

  toggleAllBCM(event: any): void {
    const isChecked = event.target.checked;
    this.displayedBcmList.forEach(l => l.selected = isChecked);
  }

  async saveMappings(): Promise<void> {
    const isSBU = this.selectedMapping === 'SBU';
    const isBM = this.selectedMapping === 'BM';
    const isBCM = this.selectedMapping === 'BCM';

    let activeList: any[] = [];
    if (isSBU) activeList = this.sbuDepartmentList;
    else if (isBM) activeList = this.bmBranchList;
    else if (isBCM) activeList = this.bcmLocationList;

    const selectedIds = activeList.filter(item => item.selected).map(item => item.id);

    if (selectedIds.length === 0) {
      let typeName = 'department';
      if (isBM) typeName = 'branch';
      if (isBCM) typeName = 'location';

      this.toastr.warning(`Please select at least one ${typeName}`);
      return;
    }

    const result = await Swal.fire({
      title: 'Are you sure?',
      text: `Do you want to save ${this.selectedMapping} Mappings?`,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes',
      cancelButtonText: 'Cancel',
    });

    if (!result.isConfirmed) return;

    if (isSBU) {
      const payload = { userId: this.mappingUserId, departmentIds: selectedIds };

      this.userService.saveSBUMappings(payload).subscribe({
        next: (res) => {
          if (res.isSucceeded) {
            this.toastr.success(res.message || 'SBU Mappings saved successfully.');
            const modalEl = document.getElementById('userMappings');
            if (modalEl) {
              const modal = Modal.getInstance(modalEl);
              if (modal) modal.hide();
            }
          } else {
            this.toastr.error(res.message || 'Failed to save SBU Mappings.');
          }
        },
        error: (err) => this.toastr.error(err?.error?.message || 'Something went wrong')
      });
    } else if (isBM) {
      const payload = { userId: this.mappingUserId, branchIds: selectedIds };
      this.userService.saveBMBranchMappings(payload).subscribe({
        next: (res) => {
          if (res.isSucceeded) {
            this.toastr.success(res.message || 'BM Mappings saved successfully.');
            const modalEl = document.getElementById('userMappings');
            if (modalEl) {
              const modal = Modal.getInstance(modalEl);
              if (modal) modal.hide();
            }
          } else {
            this.toastr.error(res.message || 'Failed to save BM Mappings.');
          }
        },
        error: (err) => this.toastr.error(err?.error?.message || 'Something went wrong')
      });
    } else if (isBCM) {
      const payload = { userId: this.mappingUserId, locationIds: selectedIds };
      this.userService.saveBCMLocationMappings(payload).subscribe({
        next: (res) => {
          if (res.isSucceeded) {
            this.toastr.success(res.message || 'BCM Mappings saved successfully.');
            const modalEl = document.getElementById('userMappings');
            if (modalEl) {
              const modal = Modal.getInstance(modalEl);
              if (modal) modal.hide();
            }
          } else {
            this.toastr.error(res.message || 'Failed to save BCM Mappings.');
          }
        },
        error: (err) => this.toastr.error(err?.error?.message || 'Something went wrong')
      });
    }
  }
  //#endregion
}


