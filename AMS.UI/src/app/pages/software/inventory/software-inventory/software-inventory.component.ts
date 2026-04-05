import { DatePipe } from '@angular/common';
import { ChangeDetectorRef, Component, ElementRef, ViewChild } from '@angular/core';
import {
  AllCommunityModule, ColDef,
  GridApi, GridOptions, GridReadyEvent,
  IDatasource, IGetRowsParams, ModuleRegistry, RowSelectionModule, themeBalham
} from 'ag-grid-community';
import { ToastrService } from 'ngx-toastr';
import { ModalComponent, ModalConfig } from 'src/app/_metronic/partials';
import { SoftwareInventoriesService } from 'src/app/services/softwareInventories/softwareInventories.service';

import { OrganizationDepartment } from 'src/app/models/dto/organization/OrganizationDepartment';
import { Organization } from 'src/app/models/dto/organization/organization';
import { SoftwareInventories } from 'src/app/models/dto/softwareInventories/swInventories';
import { SoftwareInventoriesRequestDto, SoftwareLicenseDataDto } from 'src/app/models/dto/softwareInventories/swInventoriesRequestDto';
import { ISoftwareMaster } from 'src/app/models/dto/softwareInventories/ISoftwareMaster';
import { swMasterRequestDto } from 'src/app/models/dto/softwareInventories/swMasterRequestDto';
import { DataEncryptionService } from 'src/app/services/shared/data-encryption.service';
import { LicenceActionButtonComponent } from 'src/app/_metronic/partials/agGrid/licence-action-button/licence-action-button.component';
import { VendorService } from 'src/app/services/vendors/vendor.service';
import { VendorMasterReqDto } from 'src/app/models/dto/vendors/vendorMasterReqDto';
import { MultipleActionButtonComponent } from 'src/app/_metronic/partials/agGrid/multiple-action-button/multiple-action-button.component';
import { environment } from 'src/environments/environment';
import { ColorUtility } from 'src/app/services/_utilities/color-utility';
import Swal from 'sweetalert2';
import { StatusCheckBoxComponent } from 'src/app/_metronic/partials/agGrid/status-check-box/status-check-box.component';



ModuleRegistry.registerModules([RowSelectionModule, AllCommunityModule]);

@Component({
  selector: 'app-software-inventory',
  templateUrl: './software-inventory.component.html',
  styleUrl: './software-inventory.component.scss'
})
export class SoftwareInventoryComponent {
  isEditMode = false;
  isEditMode_softwaretype = true;
  public theme = themeBalham;
  public rowHeight = 35;
  public isModalDismissed = true;


  licenceTypes = [
    { id: 1, label: 'Perpetual' },
    { id: 2, label: 'Subscription' },
    { id: 3, label: 'AMC' },
    { id: 4, label: 'Other' }

  ];

  softwareTypes = [
    { id: 1, label: 'Bulk' },
    { id: 2, label: 'Single' },
    { id: 3, label: 'Other' }

  ];

  private idCounter = 1;
  softwareLicenseDataDto: SoftwareLicenseDataDto[] = [];
  public departments: OrganizationDepartment[];
  public organizations: Organization[];
  public softwareMasters: ISoftwareMaster[];
  public softwareInventories: SoftwareInventories[];
  public vendorMaster: VendorMasterReqDto[];
  minToDate: string;
  selectedFile: File | null = null;

  //#region request
  swinventoryRequest: SoftwareInventoriesRequestDto = new SoftwareInventoriesRequestDto();
  swMasterRequest: swMasterRequestDto = new swMasterRequestDto();
  //#endregion
  @ViewChild('fileImport') fileImport!: ElementRef<HTMLInputElement>;
  constructor(
    private tostr: ToastrService,
    private datePipe: DatePipe,
    private cdr: ChangeDetectorRef,
    private softwareinventoryServices: SoftwareInventoriesService,
    private encryption: DataEncryptionService,
    private vendorService: VendorService,
  ) { }

  ngOnInit(): void {

    this.loadOrgnizationMaster();
    this.loadVendorMaster();
    this.onOrganizationChange();
  }


  public gridApi!: GridApi;

  public defaultColDef: ColDef = {
    width: 150,
    suppressSizeToFit: true,
    filter: 'agTextColumnFilter',
    filterParams: { filterOptions: ['contains'], maxNumConditions: 1 }
  };

  public columnDefs: ColDef[] = [
    {
      field: 'id', headerName: 'Actions', width: 80,
      cellRenderer: MultipleActionButtonComponent,
      cellRendererParams: (params: any) => ({
        onEditModalOpen: this.handleOpenUpdateSWInventoryModal.bind(this),
        onViewClick: this.handleNavigateToViewPage.bind(this),
        onAllocation: this.handleAllocateLicenceClick.bind(this)
        // onReturn: this.handleReturnClick.bind(this),

      }),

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
        onStatusToggle: this.deleteSoftwareLicense.bind(this),
      }),
    },
    {
      field: 'softwareStatus',
      headerName: 'Software Status',
      cellRenderer: (params: any) => ColorUtility.getConditionBadge(params.value)
    },
    { field: 'softwareCode', headerName: 'IT Asset Code', editable: true, width: 150 },
    { field: 'softwareName', headerName: 'Software Name', editable: true, width: 150 },
    // { field: 'licenseKey', editable: true, width: 150 },
    {
      field: 'licenseKey', headerName: 'License Key', width: 180, editable: params => !!params.data?._showKey,
      cellClassRules: { cloak: p => !p.data?._showKey, revealed: p => !!p.data?._showKey }
    },
    { field: 'aboutSoftware', headerName: 'About Software', width: 150 },
    { field: 'vendorName', editable: true, width: 150 },
    { field: 'invoiceNumber', editable: true, width: 150 },
    { field: 'departmentName', headerName: 'Budget Department', editable: true, width: 150 },
    { field: 'organizationName', editable: true, width: 150 },
    { field: 'oasCode', headerName: 'OAS Code', editable: true, width: 150 },
    { field: 'sapCode', headerName: 'SAP Code', editable: true, width: 150 },
    { field: 'cost', headerName: 'Purchase Cost', editable: true, width: 150 },
    { field: 'invoiceDate', editable: true, width: 150, cellRenderer: (params: any) => this.datePipe.transform(params.value, 'dd-MM-yyyy') },
    { field: 'fromDate', editable: true, width: 150, cellRenderer: (params: any) => this.datePipe.transform(params.value, 'dd-MM-yyyy') },
    { field: 'toDate', headerName: 'To Date (Expiry Date)', editable: true, width: 150, cellRenderer: (params: any) => this.datePipe.transform(params.value, 'dd-MM-yyyy') },
    { field: 'remark', headerName: 'Remark', editable: true, width: 150 },
    { field: 'lastAssignedUser', headerName: 'Current User' },
    { field: 'serialNumber', headerName: 'Serial Number', editable: true, width: 150 },

    { field: 'email' },
    { field: 'branch' },
    { field: 'location' },
    { field: 'department' },
    { field: 'hrPosition' },
    { field: 'contactNumber' },
    {
      field: 'allocatedDate', headerName: 'Date of Issue',
      filter: false,
      editable: false,
      cellRenderer: (params: any) => {
        return params.value ? this.datePipe.transform(params.value, 'dd-MM-yyyy') : '-';
      }
    },
    { field: 'previouslyUser' },
  ];


  handleNavigateToViewPage(row: any): void {
    if (!row?.docPath) {
      this.tostr.warning('No document available to view.', 'Info');
      return;
    }
    window.open((row.docPath), '_blank');
  }

  onCellClicked(e: any) {
    if (e.colDef.field !== 'licenseKey') return;

    e.data._showKey = !e.data._showKey; // toggle flag

    // force repaint of this cell so blur class updates
    e.api.refreshCells({
      rowNodes: [e.node],
      columns: ['licenseKey'],
      force: true
    });
  }




  public async deleteSoftwareLicense(data: any): Promise<void> {
    const result = await Swal.fire({
      title: 'Confirm Deletion',
      text: 'This action will permanently inActive the item. Are you sure you want to proceed?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes!',
      cancelButtonColor: '#d33',
      cancelButtonText: 'No, cancel!',
    });

    if (result.isConfirmed) {
      try {
        const response = await this.softwareinventoryServices.deleteSoftwareLicense(data);
        if (response.isSucceeded) {
          this.tostr.success(response.message, 'Success!');
          // Refresh grid data
          this.reloadGridData();
        } else {
          this.tostr.error(response.message, 'Error!');
        }
      } catch (error) {
        this.tostr.error('Failed to inActive location', 'Error!');
        console.error('Error inActive location:', error);
      }
    }
  }


  handleReturnClick(softwareid: SoftwareInventoriesRequestDto) {
    const encryptedId = this.encryption.encryptData(softwareid.id);
    console.log('Return Clicked', softwareid);
    const url = `/transaction/assetreturn`;
    window.open(url, '_blank');
  }

  public gridOptions: GridOptions = {
    rowModelType: 'infinite',
    pagination: true,
    paginationPageSize: 100,
    paginationPageSizeSelector: [100, 200, 300, 400, 500],
    cacheBlockSize: 100,
    maxBlocksInCache: 100,
    headerHeight: 30,
    groupHeaderHeight: 40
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
        // const sorting = this.gridApi.getColumnState().filter(col => col.sort).map(col => `${col.colId} ${col.sort}`).join(',');

        this.softwareinventoryServices
          .fetchPaginatedLicenceInventories(pageIndex + 1, pageSize, '', filters)
          .subscribe({
            next: (response) => {
              const totalItems = response.headers?.get('pagination')
                ? JSON.parse(response.headers.get('pagination')).totalItems
                : 0;
              params.successCallback(response.body, totalItems);
              console.log('Software data', response.body);
            },
            error: (error) => {
              console.error('Error fetching paginated licence Inventory:', error);
              this.tostr.error('Failed to fetch user');
              params.failCallback();
            },
          });
      }
    };
  }

  private reloadGridData(): void {
    if (this.gridApi) {
      this.gridApi.setGridOption('datasource', this.buildDatasource());
    }
  }


  //#region Model
  @ViewChild('modalNewSoftwareInventory') private modalNewSoftwareInventory?: ModalComponent;
  @ViewChild('modalNewSoftwareMaster') private modalNewSoftwareMaster?: ModalComponent;
  @ViewChild('modalUpdateNewSoftwareInventory') private modalUpdateNewSoftwareInventory?: ModalComponent;




  public createLicenceInventoryModalConfig: ModalConfig = {
    modalTitle: 'New Licence Inventry',
    dismissButtonLabel: 'Add',
    closeButtonLabel: 'Cancel',
    size: 'xl',
    shouldDismiss: async () => {
      await this.addLicenceInventory();
      return this.isModalDismissed;
    },
  };

  public updateSoftwareInventoryModalConfig: ModalConfig = {
    modalTitle: 'Update Licence Inventry',
    dismissButtonLabel: 'Update',
    closeButtonLabel: 'Cancel',
    size: 'xl',
    shouldDismiss: async () => {
      await this.addLicenceInventory();
      return this.isModalDismissed;
    },
  };

  public createSoftwareMasterModalConfig: ModalConfig = {

    modalTitle: 'New Licence Master',
    dismissButtonLabel: 'Add',
    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      await this.addSoftwareMaster();
      return this.isModalDismissed;
    },

  };


  async openCreateSWInventory() {
    this.isEditMode = false;
    this.isEditMode_softwaretype = true;

    this.loadSoftwareModel();
    this.swinventoryRequest = new SoftwareInventoriesRequestDto();
    this.swinventoryRequest.softwareModelId = 0;
    this.swinventoryRequest.organizationId = 0;
    this.swinventoryRequest.departmentId = 0;
    this.swinventoryRequest.invoiceDate = new Date();
    this.swinventoryRequest.purchaseDate = new Date();
    this.swinventoryRequest.fromDate = new Date();
    this.swinventoryRequest.toDate = new Date();
    this.swinventoryRequest.renewalDate = null as any;
    this.swinventoryRequest.licenceTypeId = null as any;
    this.swinventoryRequest.softwareTypeId = null as any;
    this.swinventoryRequest.licenceType = undefined as any;
    if (this.modalNewSoftwareInventory) {
      await this.modalNewSoftwareInventory.open();

    } else {
      console.error('Create Asset modal is not available.');
    }
  }

  async openNewSoftwareMaster() {
    if (this.modalNewSoftwareMaster) {
      await this.modalNewSoftwareMaster.open();
    } else {
      console.error('Create Master modal is not available.');
    }
  }

  public async addLicenceInventory(): Promise<boolean> {
    this.isModalDismissed = false;

    if (this.isEditMode && this.swinventoryRequest.renewalDate) {
      const today = this.normalizeDate(new Date());
      if (this.swinventoryRequest.renewalDate) {
        this.swinventoryRequest.renewalDate = this.datePipe.transform(
          this.swinventoryRequest.renewalDate,
          "yyyy-MM-dd'T'HH:mm:ss.SSS",
          '+0530'    // ensure IST when formatting
        ) as any;     // if your DTO types `Date`, keep `as any`/string
      }
      const renw = this.swinventoryRequest.renewalDate;

      this.swinventoryRequest.fromDate = today!;
      this.swinventoryRequest.toDate = renw!;
    }

    if (!this.swinventoryRequest.softwareModelId) {
      this.tostr.error('Please select Software Name.', 'Validation Error');
      return false;
    }

    if (!this.swinventoryRequest.departmentId) {
      this.tostr.error('Department Name can not be blank.', 'Validation Error');
      return false;
    }

    if (!this.swinventoryRequest.invoiceNumber) {
      this.tostr.error('Invoice Number can not be blank.', 'Validation Error');
      return false;
    }

    if (!this.swinventoryRequest.quantity) {
      this.tostr.error('Quantity  can not be null.', 'Validation Error');
      return false;
    }

    if (!this.swinventoryRequest.vendorId || this.swinventoryRequest.vendorId == 0) {
      this.tostr.error('Vendor Name can not be blank.', 'Validation Error');
      return false;
    }
    // if (!this.swinventoryRequest.oasCode) {
    //   this.tostr.error('OAS Code can not be blank.', 'Validation Error');
    //   return false;
    // }


    const ltId = Number(this.swinventoryRequest.licenceTypeId);
    if (ltId !== 1 && ltId !== 2 && ltId !== 3) {
      this.tostr.error('Licence Type cannot be blank.', 'Validation Error');
      return false;
    }

    if (this.swinventoryRequest.fromDate && this.swinventoryRequest.toDate && new Date(this.swinventoryRequest.toDate) <= new Date(this.swinventoryRequest.fromDate)
    ) {
      this.tostr.error("To Date must be greater than From Date", 'Validation Error');
      return false;
    }

    if (!this.swinventoryRequest.cost) {
      this.tostr.error('Purchase cost  can not be blank.', 'Validation Error');
      return false;
    }

    if (!this.swinventoryRequest.aboutSoftware) {
      this.tostr.error('About Software  can not be blank.', 'Validation Error');
      return false;
    }

    const qty = Number(this.swinventoryRequest.quantity) || 0;
    const type = Number(this.swinventoryRequest.softwareTypeId) || 0;
    if (type === 0 && this.isEditMode_softwaretype == true) {
      this.tostr.error('Software Type can not be blank.', 'Validation Error');
      return false;
    }
    // TYPE 1: auto-sync rows to quantity
    if (type === 1) {
      const expected = qty;

      // trim extras
      this.softwareLicenseDataDto.splice(expected);

      // add missing
      while (this.softwareLicenseDataDto.length < expected) {
        this.softwareLicenseDataDto.push({
          id: this.idCounter++,
          softwareModelId: this.swinventoryRequest.softwareModelId || 0,
          licensekey: this.swinventoryRequest.licenseKey || ''
        });
      }
    }

    // TYPE 2: only validate (qty - 1), do NOT auto-adjust
    if (type === 2) {
      const rowCount = this.softwareLicenseDataDto.length;
      const expected = Math.max(qty - 1, 0);

      if (rowCount !== expected) {
        this.tostr.error(`License rows must be ${expected} for quantity ${qty}.`, 'Validation Error');
        return false; // stop submit
      }
    }
    if (!this.isEditMode && !this.selectedFile) {
      this.tostr.error('Please attach a document.', 'Validation Error');
      return false;
    }


    const parentSoftwareId = Number(this.swinventoryRequest.softwareModelId);
    const mismatchedRows = (this.softwareLicenseDataDto || [])
      .map((r, idx) => ({ idx: idx + 1, ok: Number(r.softwareModelId) === parentSoftwareId }))
      .filter(x => !x.ok)
      .map(x => x.idx);

    if (mismatchedRows.length) {
      this.tostr.error(
        `Software in license row(s) ${mismatchedRows.join(', ')} must match the selected Software.`,
        'Validation Error'
      );
      return false;
    }


    this.swinventoryRequest.softwareLicenseDataDto = this.softwareLicenseDataDto;
    try {
      const licenceInventoryDto = new FormData();
      licenceInventoryDto.append('metadataJson', JSON.stringify(this.swinventoryRequest));
      if (this.selectedFile) {
        licenceInventoryDto.append('fileImport', this.selectedFile, this.selectedFile.name);
      }

      const response = await this.softwareinventoryServices.createLicenceInventory(licenceInventoryDto);
      this.isModalDismissed = response.isSucceeded;

      if (response.isSucceeded) {
        this.reset();
        this.loadSoftwareModel();

        this.swMasterRequest = new swMasterRequestDto();
        this.reloadGridData();
        return true;
      } else {
        this.tostr.error(response.message, 'Error');
        return false;
      }
    } catch (error) {
      console.error('Error creating/updating user:', error);
      this.tostr.error('Failed to create/update software', 'Error!');
      return false;
    }
  }




  reset() {
    this.swinventoryRequest = new SoftwareInventoriesRequestDto();
    this.softwareLicenseDataDto = [];
    this.swinventoryRequest.fileImport = null;
    this.selectedFile = null;
    this.fileImport.nativeElement.value = '';
    this.cdr.detectChanges();
  }

  async addSoftwareMaster(): Promise<boolean> {
    this.isModalDismissed = false;

    if (!this.swMasterRequest.softwareName) {
      this.tostr.error('Please enter Software Name.', 'Validation Error');
      return false;
    }

    if (!this.swMasterRequest.version) {
      this.tostr.error('Please enter Version.', 'Validation Error');
      return false;
    }

    // if (!this.swMasterRequest.softwareCode) {
    //   this.tostr.error('Please enter licence code.', 'Validation Error');
    //   return false;
    // }

    console.log(this.swMasterRequest);

    try {
      const response = await this.softwareinventoryServices.createLicenceMaster(this.swMasterRequest);
      this.isModalDismissed = response.isSucceeded;

      if (response.isSucceeded) {
        this.tostr.success(response.message, 'Success!');

        this.loadSoftwareModel();

        this.swMasterRequest = new swMasterRequestDto();
        return true;

      } else {
        this.tostr.error(response.message, 'Error');
        return false;
      }
    } catch (error) {
      console.error('Error creating/updating user:', error);
      this.tostr.error('Failed to create/update software', 'Error!');
      return false;
    }
  }

  async loadOrgnizationMaster(): Promise<void> {
    this.organizations = [];
    this.softwareinventoryServices.getOrganizations().subscribe({
      next: (response) => {
        this.organizations = response.data;
        console.log('load organisation ' + this.organizations)
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching organization Master:', err);
      },
    });
  }

  async loadVendorMaster(): Promise<void> {
    this.vendorMaster = [];
    this.vendorService.fatchActiveVendors().subscribe({
      next: (response) => {
        this.vendorMaster = response.data;
        this.swinventoryRequest.vendorId = 0;
        console.log(this.vendorMaster)
        this.cdr.detectChanges();
        //this.swinventoryRequest.vendorId=0;
      },
      error: (err) => {
        console.error('Error fetching vendors Master:', err);
      },
    });
  }

  onOrganizationChange(): void {
    this.departments = [];
    this.swinventoryRequest.departmentId = 0;
    this.softwareinventoryServices.fatchDepartmentsByOrganization().subscribe({
      next: (response) => {
        this.departments = response.data;
        console.log('department' + this.organizations)
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching department Master:', err);
      },
    });

  }

  onIsActiveChange(event: Event) {
    const checked = (event.target as HTMLInputElement).checked;
    this.swinventoryRequest.statusId = checked ? 1 : 0;
  }

  async loadSoftwareModel(): Promise<void> {
    this.softwareMasters = [];
    this.softwareinventoryServices.fetchLicenceMaster().subscribe({
      next: (response) => {
        this.softwareMasters = response.data;
        console.log(this.softwareMasters)
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching licence Master:', err);
      },
    });
  }

  addSoftwareWithlicense() {
    this.softwareLicenseDataDto.push({
      id: this.idCounter++,
      softwareModelId: 0,
      licensekey: ''
    });
  }

  removeSoftwareWithlicense(indexitem: number) {
    this.softwareLicenseDataDto.splice(indexitem, 1);
  }

  onSoftwareChange(event: Event): void {
    const selectedAssetId = Number((event.target as HTMLSelectElement).value);

    // if (isNaN(selectedAssetId) || selectedAssetId <= 0) {
    //   console.warn("Invalid asset selection. Resetting model data.");
    //   this.resetModelSelection();
    //   return;
    // }

    // if (this.assetInventryFormData.assetId === selectedAssetId) return; // Avoid redundant calls
    // this.assetInventryFormData.assetId = selectedAssetId;
    // this.resetModelSelection();
    this.getDepartmentSoftwareCode(selectedAssetId);
    // this.getBrandByAsset(selectedAssetId);
  }

  getDepartmentSoftwareCode(assetId: number): void {
    if (!assetId || assetId <= 0) {
      console.warn("Invalid assetId:", assetId);
      return;
    }

    this.softwareinventoryServices.fatchDepartmentLicenceCode(assetId).subscribe({
      next: (response) => {
        if (response?.data) {

          this.swinventoryRequest.softwareCode = response.data;
          this.cdr.detectChanges()
        } else {
          console.warn(`No department licence code found for licenceId: ${assetId}`);
        }
      },
      error: (err) => console.error("Error fetching department licence code:", err),
    });
  }

  private normalizeDate(d: Date | string | null | undefined): Date | null {
    if (!d) return null;
    const dt = new Date(d);
    dt.setHours(0, 0, 0, 0);
    return dt;
  }

  public async handleOpenUpdateSWInventoryModal(updateSWInventories: SoftwareInventories): Promise<void> {
    this.isEditMode = true;
    this.isEditMode_softwaretype = false;

    this.loadSoftwareModel();
    this.swinventoryRequest.renewalDate = new Date();
    console.log('Opening update modal for softwareInventories:', updateSWInventories);
    this.swinventoryRequest = { ...updateSWInventories };

    console.log(this.swinventoryRequest);

    if (this.swinventoryRequest.licenceTypeId === 1) {
      this.swinventoryRequest.licenceType = 'Perpetual';
    } else if (this.swinventoryRequest.licenceTypeId === 2) {
      this.swinventoryRequest.licenceType = 'Subscription';
    } else {
      this.swinventoryRequest.licenceType = undefined as any;
    }
    this.onOrganizationChange();

    this.swinventoryRequest.departmentId = updateSWInventories.departmentId;

    console.log(this.swinventoryRequest);
    if (this.modalNewSoftwareInventory) {
      this.modalNewSoftwareInventory.modalConfig.modalTitle = 'Update Software';
      this.modalNewSoftwareInventory.modalConfig.dismissButtonLabel = 'Update Software';
      this.modalNewSoftwareInventory.modalConfig.closeButtonLabel = 'Cancel';
      await this.modalNewSoftwareInventory.open();
    } else {
      console.error('Update modal is not available.');
    }
    this.cdr.detectChanges();
  }

  downloadSoftwareInventoryExcel(): void {
    const filters = this.gridApi.getFilterModel();
    const sorting = this.gridApi.getColumnState().filter(col => col.sort).map(col => `${col.colId} ${col.sort}`).join(',');
    this.softwareinventoryServices.exportLicenceInventoryExcelFile(sorting, filters).subscribe({
      next: (data: Blob) => {
        // Construct a name for the downloaded file
        const fileName = `LicenceInventory_${new Date().getTime()}.xlsx`;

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

  restrictNumericInput(event: KeyboardEvent) {
    const charCode = event.which ? event.which : event.keyCode;
    if (charCode < 48 || charCode > 57) {
      event.preventDefault(); // Prevent non-numeric characters
    }
  }

  handleAllocateLicenceClick(software: SoftwareInventoriesRequestDto) {
    const encryptedId = this.encryption.encryptData(software.id);
    console.log('Allocate Clicked', software);

    // Construct URL with query parameter
    // const url = `/assets/assetallocation?id=${encodeURIComponent(encryptedId)}`;

    const url = `/license/licenseallocation?id=${encodeURIComponent(encryptedId)}`;

    // Open new tab with query string
    window.open(url, '_blank');
  }

  onFileSelected(event: Event): void {
    const inputElement = event.target as HTMLInputElement;
    const file = inputElement.files?.[0];
    this.selectedFile = inputElement.files && inputElement.files.length ? inputElement.files[0] : null;
    if (!file) return;

    if (!this.isValidFileType(file.type)) {
      this.showError('Invalid file type! Please upload Word (.doc/.docx), Excel (.xls/.xlsx), or PDF (.pdf).', inputElement);
    }

    if (!this.isValidFileSize(file.size)) {
      this.showError('File size exceeds the 5MB limit.', inputElement);
      return;
    }
  }

  private isValidFileType(fileType: string): boolean {
    const allowedTypes = [
      // Word
      'application/msword',
      'application/vnd.openxmlformats-officedocument.wordprocessingml.document',

      // Excel
      'application/vnd.ms-excel',
      'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',

      // PDF
      'application/pdf'
    ];
    return allowedTypes.includes(fileType);
  }


  private showError(message: string, inputElement: HTMLInputElement): void {
    this.tostr.error(message, 'Validation Error');
    this.selectedFile = null;
    inputElement.value = ''; // Clear the file input field
  }

  private isValidFileSize(fileSize: number): boolean {
    const MAX_SIZE = 50 * 1024 * 1024; // 5MB
    return fileSize <= MAX_SIZE;
  }
}
