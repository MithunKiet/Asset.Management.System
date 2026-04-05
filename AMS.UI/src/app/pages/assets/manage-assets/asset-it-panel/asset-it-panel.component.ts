import { DatePipe } from '@angular/common';
import { ChangeDetectorRef, Component, ElementRef, HostListener, Input, ViewChild } from '@angular/core';

import {
  AllCommunityModule, ColDef,
  GridApi, GridOptions, GridReadyEvent,
  ICellRendererParams,
  IDatasource, IGetRowsParams, ModuleRegistry, RowSelectionModule, themeBalham
} from 'ag-grid-community';

import { ToastrService } from 'ngx-toastr';
import { ModalComponent, ModalConfig, ModalsModule } from 'src/app/_metronic/partials';
import { IAsset } from 'src/app/models/dto/assets/asset';
import { IAssetCategory } from 'src/app/models/dto/assets/assetCategory';
import { AssetInventoryReqDto } from 'src/app/models/dto/assets/assetInventoryReqDto';
import { Brand } from 'src/app/models/dto/brands/brand';
import { IAssetBrand } from 'src/app/models/dto/brands/IAssetBrand';
import { IModel } from 'src/app/models/dto/model/model';
import { AssetService } from 'src/app/services/assets/asset.service';
import { BrandService } from 'src/app/services/brand/brand.service';
import { MappingService } from 'src/app/services/mapping/mapping.service';
import { ModelService } from 'src/app/services/model/model.service';
import { BsModalRef } from 'ngx-bootstrap/modal';
import { BranchService } from 'src/app/services/branches/branch.service';
import { IBranch } from 'src/app/models/dto/branch/branch';
import { LocationService } from 'src/app/services/locations/location.service';
import { IBranchLocationDto } from 'src/app/models/dto/branch/branchLocationDto';
import { DepartmentService } from 'src/app/services/department/department.service';
import { IDepartment } from 'src/app/models/dto/department/department';
import { Type as IType } from 'src/app/models/dto/types/type';
import { AssetRequestDto } from 'src/app/models/dto/assets/assetRequestDto';
import { Category } from 'src/app/models/dto/categories/category';
import { MasterCategory } from 'src/app/models/dto/masterCategories/masterCategories';
import { TypesService } from 'src/app/services/types/types.service';
import { CategoryService } from 'src/app/services/category/category.service';
import { MasterCategoryService } from 'src/app/services/masterCategory/masterCategory.service';
import { BrandRequestDto } from 'src/app/models/dto/brands/brandRequestDto';
import { AssetBrandRequestDto } from 'src/app/models/dto/brands/AssetBrandRequestDto';
import { ModelRequestDto } from 'src/app/models/dto/model/modelRequestDto';
import { InventoryService } from 'src/app/services/inventory/inventory.service';
import Swal from 'sweetalert2';
import { LocationCreateDto } from 'src/app/models/dto/location/locationCreateDto';
import { OwnershipService } from 'src/app/services/ownership/ownership.service';
import { Ownership } from 'src/app/models/dto/ownership/ownership';
import { AuthService } from 'src/app/modules/auth';
import { AppSetting } from 'src/app/modules/auth/models/appSettings';
import { MultipleActionButtonComponent } from 'src/app/_metronic/partials/agGrid/multiple-action-button/multiple-action-button.component';
import { DataEncryptionService } from 'src/app/services/shared/data-encryption.service';
import { AssetsReportService } from 'src/app/services/reports/assets-report.service';
import { TransactionService } from 'src/app/services/transaction/transaction.service';
import { UserAssetTransactionHistory } from 'src/app/models/dto/transaction/user-asset-transaction-history.dto';
import { AssetStatus, ConditionMaster } from 'src/app/models/dto/masterData/condition-master.dto';
import { MasterDataService } from 'src/app/services/shared/master-data.service';
import { ColorUtility } from 'src/app/services/_utilities/color-utility';
import { AuthUtilityService } from 'src/app/services/_utilities/auth-utility.service';
import { SharedModule } from "src/app/_metronic/shared/shared.module";
import { AgGridAngular } from "ag-grid-angular";
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatFormField } from "@angular/material/form-field";
import { MatDatepicker, MatDatepickerToggle } from "@angular/material/datepicker";
import { NgxMaskDirective } from 'ngx-mask';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatInputModule } from '@angular/material/input';
import { MatNativeDateModule } from '@angular/material/core';
import { NgbTooltipModule } from '@ng-bootstrap/ng-bootstrap';

ModuleRegistry.registerModules([RowSelectionModule, AllCommunityModule]);

@Component({
  selector: 'app-asset-it-panel',
  standalone: true,
  imports: [ModalsModule, SharedModule, AgGridAngular, CommonModule, FormsModule, MatFormField, MatDatepicker, MatDatepickerToggle, MatNativeDateModule, NgxMaskDirective, MatInputModule, MatDatepickerModule, NgbTooltipModule],
  templateUrl: './asset-it-panel.component.html',
  styleUrl: './asset-it-panel.component.scss'
})
export class AssetItPanelComponent {

  @Input() userRole: string | null = null;

  // UI-related variables
  public theme = themeBalham;
  public rowHeight = 30;
  public isModalDismissed = true;
  public selectedDate: Date = new Date();
  public endOfLifeselectedDate: Date = new Date();
  public disposedDate: Date = new Date();
  public oasCodeValid: boolean = true;
  public bsModalRef?: BsModalRef;
  public updateSapAdminCode: boolean = false;
  public isShowOwnership: boolean = false;
  public isShowWarehouse: boolean = false;
  public isValidateSucceeded: boolean = false;
  public showInvalidMastserBtn: boolean = false;
  isNewAsset = true; // ✅ Track mode
  maxDate: Date = new Date();
  loggedUserRole: string | null = null;
  public requestNumber: string = '';
  invalidMasterList: any[] = [];
  duplicateSerialNumbers: any[] = [];
  assetstatus: AssetStatus[] = [];

  userAssetTransactionHistory: UserAssetTransactionHistory[] = [];
  isConditionDropdownVisible: boolean = false;
  conditionObj: ConditionMaster[];
  //#region Request
  public assetInventoryFormData: AssetInventoryReqDto = new AssetInventoryReqDto();
  public assetBrandRequest: AssetBrandRequestDto = new AssetBrandRequestDto();
  public assetFormData: AssetRequestDto = new AssetRequestDto();
  public brandFormData: BrandRequestDto = new BrandRequestDto();
  public modelFormData: ModelRequestDto = new ModelRequestDto();
  public newLocationFormData: LocationCreateDto = new LocationCreateDto();


  //#endregion
  //#region Data sources

  public assets: IAsset[];
  public brands: IAssetBrand[];
  public branches: IBranch[];
  public departments: IDepartment[];
  public models: IModel[]
  public locations: IBranchLocationDto[]
  public assetCategory: IAssetCategory[];
  public activeBrands: Brand[];
  public departmentAssetCode: string;
  public types: IType[];
  public categories: Category[];
  public masterCategory: MasterCategory[];
  public ownerships: Ownership[];
  public appSettings: AppSetting[] = [];
  public gridHeight: string = '480px';

  //#endregion 

  //#region constructor
  constructor(
    private authService: AuthService,
    private tostr: ToastrService,
    private datePipe: DatePipe,
    private assetService: AssetService,
    private locationService: LocationService,
    private brandService: BrandService,
    private modelService: ModelService,
    private branchService: BranchService,
    private departmentService: DepartmentService,
    private typeService: TypesService,
    private category: CategoryService,
    private masterCategoryService: MasterCategoryService,
    private toastr: ToastrService,
    private _mappingService: MappingService,
    private inventory: InventoryService,
    private ownership: OwnershipService,
    private cdr: ChangeDetectorRef,
    private encryption: DataEncryptionService,
    private assetReport: AssetsReportService,
    private transactionService: TransactionService,
    private masterDataService: MasterDataService,
    private authUtilityService: AuthUtilityService
  ) {
    const settings = this.authService.getAppsettingsFromLocalStorage();
    this.appSettings = Array.isArray(settings) ? settings : settings ? [settings] : [];
    this.isShowOwnership = this.getValueByKey(this.appSettings, "isShowOwnership") ?? false;
    this.isShowWarehouse = this.getValueByKey(this.appSettings, "isShowWarehouse") ?? false;

  }

  //#endregion
  getValueByKey(settings: AppSetting[], searchKey: string): boolean | undefined {
    return settings.find(item => item.key.toLowerCase() === searchKey.toLowerCase())?.value;
  }
  //#region ngOnInit
  async ngOnInit(): Promise<void> {
    this.loggedUserRole = this.authUtilityService.getUserRole();
    this.setGridHeight();
    this.getAssetsByUserContext();
    this.getBranch();
    this.getAssetStatus();
    this.getDepartment();
    await this.loadTypes();
    await this.loadCategories();
    await this.loadMasterCategories();
    this.getOwnership();
    this.getConditionMaster();

  }



  @HostListener('window:resize', ['$event'])
  onResize(event: any) {
    this.setGridHeight();
  }

  setGridHeight() {
    const screenHeight = window.screen.height;
    // Use 70% of the screen height
    const dynamicHeight = Math.floor(screenHeight * 0.7) - 60; // Subtracting 150px for header and other UI elements
    this.gridHeight = `${dynamicHeight}px`;
  }
  //#endregion

  //#region Ag-Grid Methods
  public gridApi!: GridApi;
  public defaultColDef: ColDef = {
    editable: true,
    width: 120, // Default width for all columns
    suppressSizeToFit: true, // Prevents auto-resizing
    floatingFilter: true,
    filter: 'agTextColumnFilter', // Default filter type
    filterParams: { filterOptions: ['contains', 'equals'], maxNumConditions: 1 }, // Default filter settings

  };
  public rowClassRules = {
    'row-expired': (params: any) => params.data?.endOfLifeStatusCode === 1
  };

  public columnDefs: ColDef[] = [
    {
      field: 'id', headerName: 'Actions', width: 100,
      cellRenderer: MultipleActionButtonComponent,
      cellRendererParams: (params: any) => ({
        onEditModalOpen: this.handleOpenUpdateModelModal.bind(this),
        onAllocation: this.handleAllocateClick.bind(this),
        //onReturn: this.handleReturnClick.bind(this),
        //onBarcode: this.handleBarcodeClick.bind(this),
        onHistoryClick: this.showHistory.bind(this),
      }),
      pinned: 'left',
      filter: false,

    },

    {
      field: 'departmentAssetCode', headerName: 'IT Asset Code', width: 100, editable: true,
      cellRenderer: this.downloadRenderer,
      pinned: 'left'
    },
    {
      field: 'serialNumber',
      headerName: 'Serial Number',
      editable: true,
      pinned: 'left',
      cellRenderer: (params: any) => {
        const { value, data } = params;

        if (!data?.isAssigned) {
          return value || '';
        }

        if (value == 'na' || value == 'N/A' || value == 'NA' || value == 'n/a' || null == value || value == undefined) {
          return value || '';
        }

        // Encrypt the serial number properly
        const encryptedId = this.encryption.encryptData(data.userAssetTransactionId + '#' + data.serialNumber);
        // Construct target URL with encrypted query param
        const baseUrl = window.location.origin;
        const targetUrl = `${baseUrl}/allocated-summary?data=${encodeURIComponent(encryptedId)}`;

        // Return clickable anchor that opens in a new tab/window
        return `
      <a 
        href="${targetUrl}" 
        target="_blank" 
        onclick="window.open('${targetUrl}', 'AssetAllocationPopup', 'width=1200,height=800,scrollbars=yes,resizable=yes'); return false;">
        ${value}
      </a>
    `;
      }
    },
    {
      field: 'assetStatus',
      headerName: 'Asset Status',
      cellRenderer: (params: any) => ColorUtility.getConditionBadge(params.value)
    },
    {
      field: 'assetCondition',
      headerName: 'Condition',
      cellRenderer: (params: any) => ColorUtility.getConditionBadge(params.value)
    },
    { field: 'asset', headerName: 'Asset Name' },
    { field: 'branch' },
    { field: 'location' },
    { field: 'department' },
    {
      field: 'workdayId',
      headerName: 'Workday Id',
      valueFormatter: params => params.value == null || params.value === '' ? '-' : params.value
    },
    {
      field: 'employeeCode',
      headerName: 'Employee Code',
      valueFormatter: params => params.value == null || params.value === '' ? '-' : params.value
    },
    {
      field: 'lastAssignedUser',
      headerName: 'Current User',
      valueFormatter: params => params.value == null || params.value === '' ? '-' : params.value
    },
    {
      field: 'email',
      headerName: 'Email',
      valueFormatter: params => params.value == null || params.value === '' ? '-' : params.value
    },
    {
      field: 'hrPosition',
      headerName: 'HR Position',
      valueFormatter: params => params.value == null || params.value === '' ? '-' : params.value
    },
    {
      field: 'contactNumber',
      headerName: 'Contact Number',
      cellStyle: { textAlign: 'right' },
      valueFormatter: params => params.value == null || params.value === '' ? '-' : params.value
    },
    {
      field: 'allocatedDate',
      filter: false,
      editable: false,
      cellRenderer: (params: any) => {
        return params.value ? this.datePipe.transform(params.value, 'dd-MM-yyyy HH:mm') : '-';
      }
    },
    { field: 'previouslyUser' },
    { field: 'brand', headerName: 'Make' },
    { field: 'model' },
    {
      field: 'purchaseDate', filter: false,
      cellRenderer: (params: any) => this.datePipe.transform(params.value, 'dd-MM-yyyy')
    },
    {
      field: 'endOfLifeDate',
      headerName: 'EOL Date',
      filter: false,
      sortable: true,
      minWidth: 100,
      cellRenderer: (params: ICellRendererParams) => this.datePipe.transform(params.value, 'dd-MM-yyyy') || '',
    },
    {
      field: 'endOfLifeStatus',
      headerName: 'EOL Status',
      filter: false,
      sortable: true,
      minWidth: 100,
    },
    {
      field: 'warranty',
      cellStyle: { textAlign: 'right' },
      width: 70,
    },
    {
      field: 'originalValue', headerName: 'Orig Value', width: 80,
      cellStyle: { textAlign: 'right' },
      valueFormatter: params => params.value ? Number(params.value).toFixed(2) : '0.00'
    },

    { field: 'remark' },
    { field: 'sapCode', editable: true },
    { field: 'adminAssetCode', editable: true },
    { field: 'oasCode', headerName: 'OAS Code', editable: true, width: 150 },
    {
      field: 'assetConfigurationId',
      headerName: 'Configured',
      width: 80,
      valueGetter: (params: any) => {
        const value = params.data?.assetConfigurationId;
        return typeof value !== 'undefined' ? (value ? 'Yes' : 'No') : '';
      },
      cellStyle: (params: any) => {
        const value = params.data?.assetConfigurationId;
        return {
          textAlign: 'right',
          color: value ? 'green' : 'red'
        };
      }
    },

    {
      field: 'createdDate', filter: false, headerName: 'Created Date',
      cellRenderer: (params: any) => this.datePipe.transform(params.value, 'dd-MM-yyyy')
    }
  ];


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
        filters['isDisposedOnly'] = {
          filterType: 'text',
          type: 'equals',
          filter: this.isDisposedOnly ? 'true' : 'false'
        };
        filters['isEndOfLifeOnly'] = {
          filterType: 'text',
          type: 'equals',
          filter: this.isEndOfLifeOnly ? 'true' : 'false'
        };
        this.inventory.fetchPaginatedInventories(pageIndex + 1, pageSize, sorting, filters).subscribe({
          next: response => {
            const totalItems = response.headers?.get('pagination') ? JSON.parse(response.headers.get('pagination')).totalItems : 0;
            params.successCallback(response.body, totalItems);
          },
          error: () => {
            this.tostr.error('Failed to fetch models');
            params.failCallback();
          },
        });
      },
    };
  }


  private reloadGridData(): void {
    if (this.gridApi) {
      this.gridApi.setGridOption('datasource', this.buildDatasource());
    }
  }

  onEndOfLifeToggle() {
    this.reloadGridData();
  }

  onDisposedToggle() {
    this.reloadGridData();
  }


  public async handleOpenUpdateModelModal(asset: AssetInventoryReqDto): Promise<void> {
    this.getBrandByAsset(asset.assetId);
    this.getModelsByBrandAndAsset(asset.brandId, asset.assetId);
    this.getLocationByBranch(asset.branchId);
    this.isNewAsset = false; // ✅ Track mode

    //this.assetInventryFormData = { ...asset };
    this.assetInventoryFormData = Object.keys(this.assetInventoryFormData).reduce((acc, key) => {
      if (asset.hasOwnProperty(key)) {
        (acc as any)[key] = (asset as any)[key]; // Assign only matching keys
      }
      return acc;
    }, {} as any);
    this.oasCodeValue = asset.oasCode;
    this.isConditionDropdownVisible = true;
    this.selectedDate = new Date(asset.purchaseDate);

    if (this.modalNewAssetInventory) {
      this.modalNewAssetInventory.modalConfig.modalTitle = 'Update Inventory';
      this.modalNewAssetInventory.modalConfig.dismissButtonLabel = 'Update';
      await this.modalNewAssetInventory.open();
      this.cdr.detectChanges();
    } else {
      console.error('Update modal is not available.');
    }
  }



  //#endregion





  //#region Model
  @ViewChild('modalNewAssetInventory') private modalNewAssetInventory?: ModalComponent;
  @ViewChild('modalNewAsset') private modalNewAsset?: ModalComponent;
  @ViewChild('modalNewBrand') private modalNewBrand?: ModalComponent;
  @ViewChild('modalNewModel') private modalNewModel?: ModalComponent;
  @ViewChild('modalImportInventory') private modalImportInventory?: ModalComponent;
  @ViewChild('modalNewLocation') private modalNewLocation?: ModalComponent;

  //#region File
  @ViewChild('fileImport') fileInput!: ElementRef<HTMLInputElement>;
  @ViewChild('fileOas') fileOas!: ElementRef<HTMLInputElement>;
  //#endregion


  //#region Model config

  public createAssetModalConfig: ModalConfig = {
    modalTitle: 'New Asset Inventry',
    dismissButtonLabel: 'Add',
    closeButtonLabel: 'Cancel',
    size: 'xl',
    shouldDismiss: async () => {
      await this.addAssetInventory();
      return this.isModalDismissed;
    },
  };
  public assetModalConfig: ModalConfig = {
    modalTitle: 'New Asset',
    dismissButtonLabel: 'Add',
    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      this.addAsset();
      return this.isModalDismissed;
    },
  };
  public newBrandModalConfig: ModalConfig = {
    modalTitle: 'New Brand',
    dismissButtonLabel: 'Add',
    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      await this.handleCreateBrand();
      return this.isModalDismissed;
    },
  };
  public newModelModalConfig: ModalConfig = {
    modalTitle: 'New Model',
    dismissButtonLabel: 'Add',
    closeButtonLabel: 'Cancel',
    size: 'sm',
    shouldDismiss: async () => {
      await this.handleAddModel();
      return this.isModalDismissed;
    },
  };


  public importInventoryModalConfig: ModalConfig = {
    modalTitle: 'Import Inventory',
    dismissButtonLabel: 'Import',
    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      await this.importAssetInventoryAsync()
      return this.isModalDismissed;
    },
  };
  public newLocationModalConfig: ModalConfig = {
    modalTitle: 'New Location',
    dismissButtonLabel: 'Add',
    closeButtonLabel: 'Cancel',
    size: 'sm',
    shouldDismiss: async () => {
      await this.handleAddLocation();
      return this.isModalDismissed;
    },
  };
  //#endregion
  downloadRenderer(params: any): string {
    if (!params.data || !params.data.oasFile) {
      return params.value || ''; // Return value if file is not available
    }
    return `
        <a href="${params.data.oasFile}" target="_blank" download>
            ${params.value}
        </a>
    `;
  }


  //#region open Model pop Method

  async openCreateAsset() {
    this.assetInventoryFormData = new AssetInventoryReqDto();
    this.oasCodeValue = 'HIL-H-'
    this.isConditionDropdownVisible = false;
    this.isNewAsset = true; // ✅ Track mode


    this.cdr.detectChanges();
    if (this.modalNewAssetInventory) {
      this.modalNewAssetInventory.modalConfig.modalTitle = 'New Inventory';
      this.modalNewAssetInventory.modalConfig.dismissButtonLabel = 'Add';
      await this.modalNewAssetInventory.open();
      this.cdr.detectChanges();

    } else {
      console.error('Create Asset modal is not available.');
    }
  }


  async openImport() {
    if (this.modalImportInventory) {

      this.updateSapAdminCode = false;
      if (this.fileInput) {
        this.fileInput.nativeElement.value = '';
      }
      this.cdr.detectChanges();
      await this.modalImportInventory.open();

    } else {
      console.error('Create Import modal is not available.');
    }
  }



  //#endregion end Model

  //#region update OAS Code

  oasCodeValue: string = 'HIL-H-'; // Ensure the prefix is always included

  updateOasCode(value: string) {
    if (!value.startsWith('HIL-H-')) {
      value = 'HIL-H-' + value.replace(/[^0-9]/g, ''); // Remove non-numeric characters
    }

    // Ensure the value keeps the dash at the correct position
    const numericPart = value.replace(/^HIL-H-/, '').replace(/[^0-9]/g, ''); // Remove prefix and non-numeric characters
    if (numericPart.length >= 4) {
      const formattedValue = `HIL-H-${numericPart.substring(0, 4)}-${numericPart.substring(4, 12)}`;
      this.oasCodeValue = formattedValue;
    } else {
      this.oasCodeValue = `HIL-H-${numericPart}`;
    }

    // Save the correctly formatted value
    this.assetInventoryFormData.oasCode = this.oasCodeValue;
  }
  //#endregion end Model



  //#region Data Fetching
  async getAssetsByUserContext() {
    this.assets = [];
    this.assetService.fetchAssetsByUserContext().subscribe({
      next: (response) => {
        this.assets = response.data;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching brands:', err);
      },
    });


  }
  getDepartmentAssetCode(assetId: number): void {
    if (!assetId || assetId <= 0) {
      console.warn("Invalid assetId:", assetId);
      return;
    }

    this.assetService.fatchDepartmentAssetCode(1, assetId).subscribe({
      next: (response) => {
        if (response?.data) {
          this.assetInventoryFormData.departmentAssetCode = response.data;
          this.cdr.detectChanges()
        } else {
          console.warn(`No department asset code found for assetId: ${assetId}`);
        }
      },
      error: (err) => console.error("Error fetching department asset code:", err),
    });
  }

  getBrandByAsset(assetId: number) {
    this.brands = []; // Clear existing models
    this.brandService.fetchBrandsByAssset(assetId).subscribe({
      next: (response) => {
        if (response?.data) {
          this.brands = response.data;
          this.cdr.detectChanges();
        } else {
          //console.warn("No models received for brand:", brandId, "asset:", assetId);
        }
      },
      error: (err) => console.error("Error fetching models:", err),
    });
  }


  getModelsByBrandAndAsset(brandId: number, assetId: number): void {
    if (brandId <= 0 || assetId <= 0) return; // Validate input
    this.models = []; // Clear existing models
    this.modelService.fetchModelsByBrandAndAsset(brandId, assetId).subscribe({
      next: (response) => {
        if (response?.data) {
          this.models = response.data;
          this.cdr.detectChanges();
        } else {
          console.warn("No models received for brand:", brandId, "asset:", assetId);
        }
      },
      error: (err) => console.error("Error fetching models:", err),
    });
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

  getLocationByBranch(branchId: number) {
    this.locations = [];
    this.locationService.fetchLocationByBranch(branchId).subscribe({
      next: (response) => {
        this.locations = response.data;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching brands:', err);
      },
    });

  }
  getAssetStatus(): void {
    this.masterDataService.fetchAssetStatus().subscribe({
      next: (response) => {
        if (response?.data) {
          this.assetstatus = response.data;
          console.log(this.assetstatus)
          this.cdr.detectChanges();
        }
      },
      error: (err) => console.error('Error fetching asset status:', err),
    });
  }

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

  getOwnership() {
    this.ownerships = [];
    this.ownership.fatchOwnerships().subscribe({
      next: (response) => {
        this.ownerships = response.data;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching brands:', err);
      },
    });

  }


  //#endregion





  //#region change events
  onAssetChange(event: Event): void {
    const selectedAssetId = Number((event.target as HTMLSelectElement).value);

    if (isNaN(selectedAssetId) || selectedAssetId <= 0) {
      console.warn("Invalid asset selection. Resetting model data.");
      this.resetModelSelection();
      return;
    }

    if (this.assetInventoryFormData.assetId === selectedAssetId) return; // Avoid redundant calls
    this.assetInventoryFormData.assetId = selectedAssetId;
    this.resetModelSelection();
    this.getDepartmentAssetCode(selectedAssetId);
    this.getBrandByAsset(selectedAssetId);
  }

  onBrandChange(event: Event): void {
    const selectedBrandId = Number((event.target as HTMLSelectElement).value);

    this.assetInventoryFormData.modelId = 0;
    if (selectedBrandId > 0) {
      this.getModelsByBrandAndAsset(selectedBrandId, this.assetInventoryFormData.assetId);
    }
  }

  private resetModelSelection(): void {
    this.assetInventoryFormData.modelId = 0; // Reset selected model
    this.assetInventoryFormData.brandId = 0;
    this.models = []; // Clear existing models
  }


  onBranchChange(event: Event): void {
    const target = event.target as HTMLSelectElement;
    const selectedBranchId = Number(target?.value);
    if (!selectedBranchId || selectedBranchId <= 0) {
      console.warn("Invalid selection. Resetting model data.");
      this.resetModelSelection();
      return;
    }

    if (this.assetInventoryFormData.branchId === selectedBranchId) return; // Avoid redundant updates

    this.assetInventoryFormData.branchId = selectedBranchId;
    this.getLocationByBranch(selectedBranchId);
  }

  //#endregion



  downloadAssetInventoryExcel() {
    const filters = this.gridApi.getFilterModel();
    filters['isDisposedOnly'] = {
      filterType: 'text',
      type: 'equals',
      filter: this.isDisposedOnly ? 'true' : 'false'
    };
    filters['isEndOfLifeOnly'] = {
      filterType: 'text',
      type: 'equals',
      filter: this.isEndOfLifeOnly ? 'true' : 'false'
    };
    const sorting = this.gridApi.getColumnState().filter(col => col.sort).map(col => `${col.colId} ${col.sort}`).join(',');

    this.inventory.exportExcelFile(sorting, filters).subscribe({
      next: (data: Blob) => {
        // Construct a name for the downloaded file
        const fileName = `AssetInventories_${new Date().getTime()}.xlsx`;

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


  formatOASCode() {
    let value = this.assetInventoryFormData.oasCode.toUpperCase().replace(/[^A-Z0-9-]/g, '');

    // Enforce "HIL-H-" prefix
    if (!value.startsWith('HIL-H-')) {
      value = 'HIL-H-';
    }

    // Ensure correct format
    const parts = value.split('-');
    if (parts.length >= 3) {
      parts[2] = parts[2].replace(/\D/g, '').substring(0, 4); // Restrict to 4 digits
    }
    if (parts.length >= 4) {
      parts[3] = parts[3].replace(/\D/g, '').substring(0, 5); // Restrict to 5 digits
    }

    this.assetInventoryFormData.oasCode = parts.join('-');

    // Validate the final value
    const pattern = /^HIL-H-\d{4}-\d{5}$/;
    this.oasCodeValid = pattern.test(this.assetInventoryFormData.oasCode);
  }




  //#region Add new Asset

  async openNewAsset() {
    this.assetFormData = new AssetRequestDto();
    if (this.modalNewAsset) {
      await this.modalNewAsset.open();
    } else {
      console.error('Create model modal is not available.');
    }
  }
  async loadTypes(): Promise<void> {
    this.typeService.fatchTypes().subscribe({
      next: (response) => {
        this.types = response.data;
      },
      error: (err) => {
        console.error('Error fetching type:', err);
      },
    });
  }

  async loadCategories(): Promise<void> {
    this.category.fatchCategories().subscribe({
      next: (response) => {
        this.categories = response.data;
      },
      error: (err) => {
        console.error('Error fetching categories:', err);
      },
    });
  }

  async loadMasterCategories(): Promise<void> {

    this.masterCategoryService.fetchMasterCategorys().subscribe({
      next: (response) => {
        this.masterCategory = response.data;
      },
      error: (err) => {
        console.error('Error fetching mastercategories:', err);
      },
    });
  }
  async addAsset() {
    this.isModalDismissed == false

    if (this.assetFormData.typeId === 0) {
      this.toastr.error('Please select a valid type.', 'Validation Error');
      return false;
    }
    if (this.assetFormData.categoryId === 0) {
      this.toastr.error('Please select a valid category.', 'Validation Error');
      return false;
    }
    if (this.assetFormData.assetCategoryId === 0) {
      this.toastr.error('Please select an asset category.', 'Validation Error');
      return false;
    }
    // if (!this.assetFormData.code || this.assetFormData.code.trim().length < 2) {
    //   this.toastr.error(
    //     'Asset code must be at least 2 characters long.',
    //     'Validation Error'
    //   );
    //   return false;
    // }
    if (!this.assetFormData.name || this.assetFormData.name.trim().length < 2) {
      this.toastr.error(
        'Asset name must be at least 2 characters long.',
        'Validation Error'
      );
      return false;
    }

    const response = await this.assetService.addAsset(this.assetFormData);
    this.isModalDismissed = response.isSucceeded;
    if (response.isSucceeded) {
      this.toastr.success(response.message, 'Success!');
      this.getAssetsByUserContext();
      this.assetFormData = new AssetRequestDto();
    } else {
      this.toastr.error(response.message, 'Error!');
    }
  }
  //#endregion





  //#region new Brand

  async openNewBrand(): Promise<boolean> {
    if (!this.assetInventoryFormData?.assetId) {
      this.toastr.error('Select an asset first', 'Validation Error');
      return false;
    }

    if (!this.modalNewBrand) {
      console.error('Create model modal is not available.');
      return false;
    }

    try {
      await this.modalNewBrand.open();
      return true;
    } catch (error) {
      console.error('Error opening the modal:', error);
      return false;
    }
  }

  async handleCreateBrand() {
    this.isModalDismissed = false;

    if (!this.isValidBrandData()) return false;

    try {
      const response = await this.brandService.addBrands(this.brandFormData);
      this.isModalDismissed = response.isSucceeded;
      if (!response?.isSucceeded) {
        this.toastr.error(response?.message || 'Unknown error occurred', 'Error!');
        return false;
      }

      await this.handleBrandMapping(this.assetInventoryFormData?.assetId, response.data?.id);
      this.getBrandByAsset(this.assetInventoryFormData.assetId);
      this.toastr.success(response.message, 'Success!');
      this.brandFormData = new BrandRequestDto();
      if (response.data?.id) {
        this.assetInventoryFormData.brandId = response.data.id;
      } else {
        console.warn('Warning: No location ID returned from the API.');
      }
      return true;
    } catch (error) {
      console.error('Error creating/updating brand:', error);
      this.toastr.error('Failed to create/update brand', 'Error!');
      return false;
    }
  }

  async handleBrandMapping(assetId?: number, brandId?: number) {
    if (!assetId || !brandId) {
      console.warn('Invalid assetId or brandId for mapping');
      return false;
    }

    try {
      return await this._mappingService.assetBrandMapping({ assetId, brandId });
    } catch (error) {
      console.error('Error in assetBrandMapping:', error);
      return false;
    }
  }

  private isValidBrandData(): boolean {
    const { code, name } = this.brandFormData || {};

    if (!code?.trim() || code.trim().length < 2) {
      this.toastr.error('Brand code must be at least 2 characters long.', 'Validation Error');
      return false;
    }

    if (!name?.trim() || name.trim().length < 2) {
      this.toastr.error('Brand name must be at least 2 characters long.', 'Validation Error');
      return false;
    }

    return true;
  }

  //#endregion




  //#region new Model




  async openNewModel(): Promise<boolean> {
    if (!this.assetInventoryFormData?.assetId) {
      this.toastr.error('Select an asset first', 'Validation Error');
      return false;
    }
    if (!this.assetInventoryFormData?.brandId) {
      this.toastr.error('Select a brand first', 'Validation Error');
      return false;
    }

    if (!this.modalNewModel) {
      console.error('Create model modal is not available.');
      return false;
    }

    try {
      await this.modalNewModel.open();
      return true;
    } catch (error) {
      console.error('Error opening the modal:', error);
      return false;
    }
  }

  async handleAddModel() {
    this.isModalDismissed = false;
    this.modelFormData.assetId = this.assetInventoryFormData.assetId;
    this.modelFormData.brandId = this.assetInventoryFormData.brandId;
    if (!this.modelFormData?.model) {
      this.tostr.error('model is required', 'Validation Error');
      return false;
    }

    const response = await this.modelService.addModel(this.modelFormData);
    this.isModalDismissed = response.isSucceeded;
    if (response.isSucceeded) {
      this.tostr.success(response.message, 'Success!');
      this.modelFormData = new ModelRequestDto();
      this.getModelsByBrandAndAsset(this.assetInventoryFormData.brandId, this.assetInventoryFormData.assetId,);
      if (response.data?.id) {
        this.assetInventoryFormData.modelId = response.data.id;
      } else {
        console.warn('Warning: No location ID returned from the API.');
      }
    } else {
      this.tostr.error(response.message, 'Error!');
    }
  }



  //#endregion


  //#region  Add new Location


  async openNewLocationModel(): Promise<boolean> {
    if (!this.assetInventoryFormData?.branchId) {
      this.toastr.error('Select an branch first', 'Validation Error');
      return false;
    }

    if (!this.modalNewLocation) {
      console.error('Create model modal is not available.');
      return false;
    }

    try {
      await this.modalNewLocation.open();
      return true;
    } catch (error) {
      console.error('Error opening the modal:', error);
      return false;
    }
  }

  async handleAddLocation() {
    this.isModalDismissed = false;
    this.newLocationFormData.branchId = this.assetInventoryFormData.branchId;
    if (!this.newLocationFormData?.location) {
      this.tostr.error('location is required', 'Validation Error');
      return false;
    }
    const response = await this.locationService.branchLocationMapping(this.newLocationFormData);
    this.isModalDismissed = response.isSucceeded;
    if (response.isSucceeded) {
      this.tostr.success(response.message, 'Success!');
      this.newLocationFormData = new LocationCreateDto();
      this.getLocationByBranch(this.assetInventoryFormData.branchId);
      if (response.data?.id) {
        this.assetInventoryFormData.locationId = response.data.id;
      } else {
        console.warn('Warning: No location ID returned from the API.');
      }
    } else {
      this.tostr.error(response.message, 'Error!');
    }
  }


  //#endregion






  //#region new addAssetInventory


  async addAssetInventory() {
    this.isModalDismissed = false;
    this.assetInventoryFormData.purchaseDate = this.datePipe.transform(this.selectedDate, 'dd-MMM-yyyy') ?? '';
    if (Number(this.assetInventoryFormData.conditionId) === 4) {
      this.assetInventoryFormData.disposedDate = this.datePipe.transform(this.disposedDate, 'dd-MMM-yyyy') ?? '';
    }
    console.log(this.assetInventoryFormData);
    if (!this.assetInventoryFormData.assetId) {
      this.toastr.error('Please select a valid Asset.', 'Validation Error');
      return false;
    }
    if (!this.assetInventoryFormData.brandId) {
      this.toastr.error('Please select a valid Brand.', 'Validation Error');
      return false;
    }
    if (!this.assetInventoryFormData.modelId) {
      this.toastr.error('Please select a valid Model.', 'Validation Error');
      return false;
    }
    if (!this.assetInventoryFormData.serialNumber || this.assetInventoryFormData.serialNumber.trim().length < 4) {
      this.toastr.error('Serial number must be at least 4 characters long.', 'Validation Error');
      return false;
    }
    if (!String(this.assetInventoryFormData.purchaseDate).trim()) {
      this.toastr.error('Please enter Purchase Date.', 'Validation Error');
      return false;
    }
    // if (!this.assetInventryFormData.originalValue) {
    //   this.toastr.error('Please enter Original Value.', 'Validation Error');
    //   return false;
    // }
    if (this.assetInventoryFormData.originalValue === null || this.assetInventoryFormData.originalValue === undefined || this.assetInventoryFormData.originalValue === 0) {
      this.toastr.error('Please enter Original Value.', 'Validation Error');
      return false;
    }

    if (!this.assetInventoryFormData.warranty) {
      this.toastr.error('Please enter Warranty.', 'Validation Error');
      return false;
    }
    if (!this.assetInventoryFormData.branchId) {
      this.toastr.error('Please select a valid Branch.', 'Validation Error');
      return false;
    }
    if (!this.assetInventoryFormData.locationId) {
      this.toastr.error('Please select a valid Location.', 'Validation Error');
      return false;
    }
    if (!this.assetInventoryFormData.departmentId) {
      this.toastr.error('Please select a valid Department.', 'Validation Error');
      return false;
    }
    // if (!this.assetInventryFormData.oasCode || this.assetInventryFormData.oasCode.trim().length < 4) {
    //   this.toastr.error('Please enter OAS Code (at least 4 characters).', 'Validation Error');
    //   return false;
    // }
    this.normalizeAssetInventoryFields(this.assetInventoryFormData);
    // this.assetInventryFormData.ownershipId = this.assetInventryFormData.ownershipId || 0; // Ensure ownershipId is set to 0 if not provided
    // this.assetInventryFormData.vendorId = this.assetInventryFormData.vendorId || 0; // Ensure vendorId is set to 0 if not provided
    const result = await Swal.fire({
      title: 'Are you sure?',
      text: this.assetInventoryFormData.id === 0 ? 'Do you want to Add Asset Inventory?' : 'Do you want to Update Asset Inventory?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes',
      cancelButtonText: 'Cancel',
    });
    if (result.isConfirmed) {
      const response = await this.inventory.addAssetInventory(this.assetInventoryFormData);
      this.isModalDismissed = response.isSucceeded;
      if (response.isSucceeded) {


        let file = this.fileOas?.nativeElement?.files?.[0];
        if (file) {
          const res = await this.inventory.uploadInventoryOASFile(file, response.data.id);
          this.fileOas.nativeElement.value = '';
        }
        this.tostr.success(response.message, 'Success');
        this.assetInventoryFormData = new AssetInventoryReqDto();
        this.brands = [];
        this.models = [];
        this.locations = [];
        this.reloadGridData();
      } else {
        this.tostr.error(response.message, 'Error!');
      }
    }



  }

  private normalizeAssetInventoryFields(asset: AssetInventoryReqDto): void {
    asset.sapCode = asset.sapCode?.toUpperCase().trim() || '';
    asset.adminAssetCode = asset.adminAssetCode?.toUpperCase().trim() || '';
    asset.departmentAssetCode = asset.departmentAssetCode?.toUpperCase().trim() || '';
    asset.serialNumber = asset.serialNumber?.toUpperCase().trim() || '';
    asset.oasCode = asset.oasCode?.toUpperCase().trim() || '';
    asset.remarks = asset.remarks?.toUpperCase().trim() || '';
  }


  //#endregion
  onOasFileSelected(event: any) {
    const file: File = event.target.files[0];
    if (!file) return;

    const maxSize = 20 * 1024 * 1024; // 20MB
    if (file.size > maxSize) {
      this.toastr.error('File size must be less than 20MB');
      this.fileOas.nativeElement.value = '';
      return;
    }

    // Dangerous types – upload allowed, preview NOT allowed
    const dangerousTypes = [
      'text/html',
      'image/svg+xml',
      'application/javascript'
    ];

    if (dangerousTypes.includes(file.type)) {
      this.toastr.warning(
        'This file type will be available for download only.',
        'Security Notice'
      );
    }
  }



  //#region Asset Inventory Template
  downloadAssetInventoryTemplate() {
    this.inventory.exportAssetInventoryTemplate().subscribe({
      next: (data: Blob) => {
        // Construct a name for the downloaded file
        const fileName = `AddAssetTemplet_${new Date().getTime()}.xls`;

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


  //#region  Import inventory
  selectedFile: File | null = null;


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
    this.tostr.error(message, 'Validation Error');
    this.selectedFile = null;
    inputElement.value = ''; // Clear the file input field
  }

  async importAssetInventoryAsync(): Promise<void> {
    this.duplicateSerialNumbers = [];
    console.log(this.requestNumber)
    this.isModalDismissed = false;
    if (!this.isValidateSucceeded) {
      this.tostr.error('Please validate file first.', 'Validation Error');
      return;
    }
    if (!this.selectedFile) {
      this.tostr.error('Please select a file before uploading.', 'Validation Error');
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


        this.inventory.triggerInventoryImport(this.requestNumber, this.updateSapAdminCode).subscribe({
          next: (response) => {
            const { isSucceeded, message, data } = response;
            this.duplicateSerialNumbers = data;
            if (response.isSucceeded) {
              this.tostr.success(response.message, "Success");
              this.reloadGridData();
            } else {
              this.tostr.error(response.message, "Error");
            }
            console.log(response.data);
            this.cdr.detectChanges();
          },
          error: (err) => {
            console.error('Error fetching organizations:', err);
          }
        });

      }

    } catch (error) {
      this.tostr.error('File upload failed. Please try again.', 'Error');
    }
  }
  onCheckboxChange(event: Event) {
    const inputElement = event.target as HTMLInputElement;
    this.updateSapAdminCode = inputElement.checked;
  }

  //#endregion

  handleAllocateClick(asset: AssetInventoryReqDto) {
    const encryptedId = this.encryption.encryptData(asset.id);
    console.log('Allocate Clicked', asset);
    // Construct URL with query parameter
    const url = `/transaction/assetallocation?id=${encodeURIComponent(encryptedId)}`;
    // Open new tab with query string
    window.open(url, '_blank');
  }


  handleReturnClick(asset: AssetInventoryReqDto) {
    const encryptedId = this.encryption.encryptData(asset.id);
    console.log('Return Clicked', asset);
    const url = `/transaction/assetreturn`;
    window.open(url, '_blank');
  }

  handleBarcodeClick1(asset: AssetInventoryReqDto) {

    this.assetReport.generateAssetInfoPdf(asset.id.toString()).subscribe({
      next: (data: Blob) => {
        // Construct a name for the downloaded file
        const fileName = `assetInfo_${new Date().getTime()}.pdf`;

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
  handleBarcodeClick(asset: AssetInventoryReqDto): void {
    const assetId = asset?.id?.toString();

    if (!assetId) {
      console.error('Invalid asset ID provided.');
      return;
    }

    this.assetReport.generateAssetInfoPdf(assetId).subscribe({
      next: (data: Blob) => {
        const blobUrl = URL.createObjectURL(data);

        // Open PDF in new tab
        window.open(blobUrl, '_blank');

        // Optional: Clean up memory after short delay
        setTimeout(() => URL.revokeObjectURL(blobUrl), 5000);
      },
      error: (err) => {
        console.error('Failed to open asset info PDF:', err);
      },
    });
  }

  //#region validateFile

  async validateFile() {
    await this.validateAndDumpAssetInventoryFile();

    console.log(this.selectedFile)

  }


  async validateAndDumpAssetInventoryFile(): Promise<void> {

    this.isModalDismissed = false;
    if (!this.selectedFile) {
      this.tostr.error('Please select a file before validate.', 'Validation Error');
      return;
    }

    try {
      const result = await Swal.fire({
        title: 'Are you sure?',
        text: 'Do you want to validate the selected file?',
        icon: 'warning',
        showCancelButton: true,
        confirmButtonText: 'Yes, Validate',
        cancelButtonText: 'Cancel'
      });
      if (result.isConfirmed) {
        const response = await this.inventory.validateAndDumpAssetInventoryFile(this.selectedFile);

        const { isSucceeded, message, data } = response;

        this.isValidateSucceeded = isSucceeded;

        // Show invalid master button only if invalid entries are found
        this.showInvalidMastserBtn = !!data?.invalidEntries?.length;
        this.invalidMasterList = data?.invalidEntries || [];
        if (isSucceeded) {
          this.requestNumber = data?.requestId || '';
          this.tostr.success(message);

        } else {
          this.tostr.error(message, "Error");
        }

        this.cdr.detectChanges();

      }

    } catch (error) {
      this.tostr.error('File upload failed. Please try again.', 'Error');
    }
  }

  @ViewChild('modalInvalidMaster') private modalInvalidMaster?: ModalComponent;
  @ViewChild('modalDuplicateSerialNumber') private modalDuplicateSerialNumber?: ModalComponent;

  public invalidMasterModalConfig: ModalConfig = {
    modalTitle: 'Invalid Master',
    hideDismissButton: () => true,

    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      await this.importAssetInventoryAsync()
      return this.isModalDismissed;
    },
  };

  async showInvalidMaster() {

    if (this.modalInvalidMaster) {
      await this.modalInvalidMaster.open();
    } else {
      console.error('Create model modal is not available.');
    }
  }


  public duplicateSerialNumberModalConfig: ModalConfig = {
    modalTitle: 'Duplicate Serial Number found.',
    hideDismissButton: () => true,
    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      // await this.importAssetInventoryAsync()
      return this.isModalDismissed;
    },
  };

  async showDuplicateSerialNumber() {

    if (this.modalDuplicateSerialNumber) {
      await this.modalDuplicateSerialNumber.open();
    } else {
      console.error('Create model modal is not available.');
    }
  }


  //#endregion





  //#region 🔹 Asset History Modal

  @ViewChild('modalAssetHistory') private modalAssetHistory?: ModalComponent;

  public assetHistoryModalConfig: ModalConfig = {
    modalTitle: 'History',
    hideDismissButton: () => true,
    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      await this.importAssetInventoryAsync();
      return this.isModalDismissed;
    },
  };

  //#endregion

  //#region 🔹 Asset History Modal Handlers

  public showHistory(data: AssetInventoryReqDto): void {
    if (!this.modalAssetHistory) {
      console.error('Create Asset modal is not available.');
      return;
    }

    this.modalAssetHistory.open();
    this.loadAssetTransactionHistory(data.id);
    this.cdr.detectChanges();
  }

  public loadAssetTransactionHistory(inventoryId: number): void {
    this.transactionService.fatchHistoryAssetTransaction(inventoryId).subscribe({
      next: (response) => {
        if (response?.data) {
          this.userAssetTransactionHistory = response.data;
          this.cdr.detectChanges();
        }
      },
      error: (err) => {
        console.error('Error fetching asset transaction history:', err);
      }
    });
  }

  //#endregion


  openPopup() {
    const url = window.location.origin + '/assets/allocated-summary';
    window.open(
      url,
      'AssetAllocationPopup',
      'width=1200,height=800,scrollbars=yes,resizable=yes'
    );
  }


  getConditionMaster(): void {
    this.masterDataService.fetchConditionMaster().subscribe({
      next: (response) => {
        if (response?.data) {
          this.conditionObj = response.data;
          console.log(this.conditionObj)
          this.cdr.detectChanges();
        }
      },
      error: (err) => console.error('Error fetching department asset code:', err),
    });
  }


  isDisabled(): boolean {
    // In Create mode: never disabled
    if (this.isNewAsset) {
      return true;
    }
    // In Update mode: disabled if NOT SuperAdmin
    return this.loggedUserRole !== 'SuperAdmin';
  }

  clearAllFilters() {
    this.gridApi.setFilterModel(null);   // clears all filters
    this.gridApi.onFilterChanged();      // refresh grid after clearing
  }



  onConditionChange(value: number) {
    if (value === 4) {
      const today = new Date();

      this.assetInventoryFormData.disposedDate =
        this.datePipe.transform(today, 'dd-MMM-yyyy') ?? '';
    }
  }

}
