import { DatePipe } from '@angular/common';
import { ChangeDetectorRef, Component, ElementRef, ViewChild } from '@angular/core';
import { AllCommunityModule, ColDef, GridApi, GridOptions, GridReadyEvent, IDatasource, IGetRowsParams, ModuleRegistry, RowSelectionModule, themeBalham } from 'ag-grid-community';
import { ToastrService } from 'ngx-toastr';
import { ModalComponent, ModalConfig } from 'src/app/_metronic/partials';
import { MultipleActionButtonComponent } from 'src/app/_metronic/partials/agGrid/multiple-action-button/multiple-action-button.component';
import { IConnectionType } from 'src/app/models/dto/connectiontype/connectiontype';
import { IDatacard } from 'src/app/models/dto/datacard/datacard';
import { DataCardDto } from 'src/app/models/dto/datacard/datacardDto';
import { ConditionMaster } from 'src/app/models/dto/masterData/condition-master.dto';
import { IServcieProvider } from 'src/app/models/dto/service-provider/serviceprovider';
import { AuthService } from 'src/app/modules/auth';
import { AppSetting } from 'src/app/modules/auth/models/appSettings';
import { DatacardService } from 'src/app/services/datacard/datacard.service';
import { DataEncryptionService } from 'src/app/services/shared/data-encryption.service';
import { MasterDataService } from 'src/app/services/shared/master-data.service';
import Swal from 'sweetalert2';


ModuleRegistry.registerModules([RowSelectionModule, AllCommunityModule]);

@Component({
  selector: 'app-manage-datacards',
  templateUrl: './manage-datacards.component.html',
  styleUrl: './manage-datacards.component.scss'
})
export class ManageDatacardsComponent {
  public theme = themeBalham;
  public rowHeight = 30;
  public isModalDismissed = true;
  public isAssigned: boolean = false;
  public selectedDate: Date = new Date();
  public datacardFormData: DataCardDto = new DataCardDto();
  public appSettings: AppSetting[] = [];
  public isShowOwnership: boolean = false;
  public isShowWarehouse: boolean = false;
  public datacard: IDatacard[];
  public updateSapAdminCode: boolean = false;
  isConditionDropdownVisible: boolean = false;
  public datacardId: number = 0;
  public serviceProviders: IServcieProvider[];
  public connectionTypes: IConnectionType[];
  public isValidateSucceeded: boolean = false;
  public requestNumber: string = '';
  public showInvalidMastserBtn: boolean = false;
  invalidMasterList: any[] = [];
  conditionObj: ConditionMaster[];
  //serviceProviders: string[] = ['Airtel', 'Jio', 'Vodafone'];
  //  connectionTypes: string[] = [
  //   'DATA CARD USB',
  //   'PDA',
  //   'SUSPENDED',
  //   'Voice SIM',
  //   'WIFI DATA CARD'
  // ];

  //statusOptions: string[] = ['Active', 'Inactive'];

  constructor(private authService: AuthService,
    private tostr: ToastrService,
    private datePipe: DatePipe, private datacardService: DatacardService, private cdr: ChangeDetectorRef,
    private encryption: DataEncryptionService, private toastr: ToastrService, private masterDataService: MasterDataService) {
    const settings = this.authService.getAppsettingsFromLocalStorage();
    this.appSettings = Array.isArray(settings) ? settings : settings ? [settings] : [];
    this.isShowOwnership = this.getValueByKey(this.appSettings, "isShowOwnership") ?? false;
    this.isShowWarehouse = this.getValueByKey(this.appSettings, "isShowWarehouse") ?? false;


  }
  getValueByKey(settings: AppSetting[], searchKey: string): boolean | undefined {
    return settings.find(item => item.key.toLowerCase() === searchKey.toLowerCase())?.value;

  }
  @ViewChild('modalAssetHistory') private modalAssetHistory?: ModalComponent;
  @ViewChild('modalImportDatacard') private modalImportDatacard?: ModalComponent;
  @ViewChild('fileImport') fileInput!: ElementRef<HTMLInputElement>;
  @ViewChild('modalNewDatacard', { static: false }) private modalNewDatacard?: ModalComponent;
  //#region ngOnInit
  async ngOnInit(): Promise<void> {
    //this.getdatacardByUserContext();
    this.getServiceProvider();
    this.getConnectionType();
    this.getConditionMaster();
    const today = new Date();
    this.datacardFormData.dateofIssue = today.toISOString().split('T')[0];
  }
  //#endregion

  //#region Ag-Grid Methods
  public gridApi!: GridApi;
  public defaultColDef: ColDef = {
    editable: true,
    width: 120, // Default width for all columns
    suppressSizeToFit: true, // Prevents auto-resizing
    filter: 'agTextColumnFilter', // Default filter type
    filterParams: { filterOptions: ['contains'], maxNumConditions: 1 }, // Default filter settings

  };

  public columnDefs: ColDef[] = [
    {
      field: 'id', headerName: 'Actions', width: 100,
      cellRenderer: MultipleActionButtonComponent,
      cellRendererParams: (params: any) => ({
        onEditModalOpen: this.handleOpenUpdateModelModal.bind(this),
        onAllocation: this.handleAllocateClick.bind(this),
        onReturn: this.handleReturnClick.bind(this),
       
      }),
      pinned: 'left',
      filter: false,

    },
    {
      field: 'isActiveStatus', headerName: 'Status', width: 100, editable: true, pinned: 'left',
      cellRenderer: this.downloadRenderer,
      cellStyle: (params: any): { [cssProperty: string]: string } => {
        const status = (params.value || '').toLowerCase();
        let bgColor = '';

        if (status === 'active') {
          bgColor = '#d4edda'; // light green
        } else if (status === 'inactive') {
          bgColor = '#f8d7da'; // light red
        } else if (status === 'suspend') {
          bgColor = '#fff3cd'; // light orange
        }

        return { backgroundColor: bgColor };
      }
    },

    // {
    //   field: 'datacardNumber', headerName: 'Data Card Number', width: 100, editable: true,
    //   cellRenderer: this.downloadRenderer,
    //   pinned: 'left'
    // },

    // { field: 'status', headerName: 'Status Type' },
    { field: 'assetCondition', headerName: 'Condition', },
    { field: 'accountNo', headerName: 'Account No.' },
    { field: 'serviceProvider', headerName: 'Service Provider' },
    { field: 'datacardNumber', headerName: 'Data Card No.' },

    { field: 'simNumber', headerName: 'SIM No.' },
    { field: 'connectionType', headerName: 'Connection Type' },
    { field: 'rental', headerName: 'Monthly Rental' },

    {
      field: 'dateofIssue', filter: false, headerName: 'DOP',
      cellRenderer: (params: any) => this.datePipe.transform(params.value, 'dd-MM-yyyy')
    },
    // {
    //   field: 'suspendedDate', filter: false, headerName: 'Suspended Date',
    //   cellRenderer: (params: any) => this.datePipe.transform(params.value, 'dd-MM-yyyy')
    // },
    { field: 'lastAssignedUser', headerName: 'Current User' },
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
    // {
    //   field: 'isActive', headerName: 'Active', minWidth: 50, maxWidth: 55,
    //   cellRenderer: StatusCheckBoxComponent,
    //   cellRendererParams: { marginStyle: '6px', size: 'xs' }
    // },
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

  private buildDatasource(): IDatasource {
    return {
      getRows: (params: IGetRowsParams) => {
        const pageIndex = params.startRow / (params.endRow - params.startRow);
        const pageSize = params.endRow - params.startRow;
        const filters = this.gridApi.getFilterModel();
        const sorting = this.gridApi.getColumnState().filter(col => col.sort).map(col => `${col.colId} ${col.sort}`).join(',');

        this.datacardService.fetchPaginatedDatacard(pageIndex + 1, pageSize, sorting, filters).subscribe({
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

  public async handleOpenUpdateModelModal(asset: DataCardDto): Promise<void> {
    console.log('Editing Datacard:', asset);
    this.datacardFormData = Object.keys(this.datacardFormData).reduce((acc, key) => {
      if (asset.hasOwnProperty(key)) {
        (acc as any)[key] = (asset as any)[key]; // Assign only matching keys
      }
      return acc;
    }, {} as any);
    this.datacardFormData.isActive = Number(asset.isActive ?? 1);
    this.isConditionDropdownVisible = true;
    if (this.modalNewDatacard) {
      this.modalNewDatacard.modalConfig.modalTitle = 'Update Inventory';
      this.modalNewDatacard.modalConfig.dismissButtonLabel = 'Update';
      await this.modalNewDatacard.open();
      this.cdr.detectChanges();
    } else {
      console.error('Update modal is not available.');
    }
  }




  //#endregion
  handleAllocateClick(datacard: DataCardDto) {
    const encryptedId = this.encryption.encryptData(datacard.id);
    // Construct URL with query parameter
    const url = `/transaction/data-card-allocation?id=${encodeURIComponent(encryptedId)}`;
    // Open new tab with query string
    window.open(url, '_blank');
  }

  handleReturnClick(datacard: DataCardDto) {
    const encryptedId = this.encryption.encryptData(datacard.id);
    console.log('Return Clicked', datacard);
    const url = `/transaction/assetreturn`;
    window.open(url, '_blank');
  }

  public showHistory(data: DataCardDto): void {
    if (!this.modalAssetHistory) {
      console.error('Create Asset modal is not available.');
      return;
    }

    this.modalAssetHistory.open();
    //this.loadAssetTransactionHistory(data.id);
    this.cdr.detectChanges();
  }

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

  downloadAssetInventoryExcel() {
    const filters = this.gridApi.getFilterModel();
    const sorting = this.gridApi.getColumnState().filter(col => col.sort).map(col => `${col.colId} ${col.sort}`).join(',');

    this.datacardService.exportExcelFile(sorting, filters).subscribe({
      next: (data: Blob) => {
        // Construct a name for the downloaded file
        const fileName = `DatacardInventories_${new Date().getTime()}.xlsx`;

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
      error: (error: any) => {
        console.error('Error downloading Excel file:', error);
      },
    });
  }

  async openImport() {
    if (this.modalImportDatacard) {

      this.updateSapAdminCode = false;
      if (this.fileInput) {
        this.fileInput.nativeElement.value = '';
      }
      this.cdr.detectChanges();
      await this.modalImportDatacard.open();

    } else {
      console.error('Create Import modal is not available.');
    }
  }

  //#region Data Card Template
  downloadDatacardTemplate() {
    this.datacardService.exportDatacardTemplate().subscribe({
      next: (data: Blob) => {
        // Construct a name for the downloaded file
        const fileName = `Datacard_${new Date().getTime()}.xlsx`;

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

  async openCreateDatacard() {
    this.isConditionDropdownVisible = false;
    this.cdr.detectChanges();
    if (this.modalNewDatacard) {
      await this.modalNewDatacard.open();
      this.modalNewDatacard.modalConfig.modalTitle = 'New Data Card';
      this.modalNewDatacard.modalConfig.dismissButtonLabel = 'Add';

    } else {
      console.error('Create Data Card modal is not available.');
    }
  }

  public createDatacardModalConfig: ModalConfig = {
    modalTitle: 'New Data card',
    dismissButtonLabel: 'Add',
    closeButtonLabel: 'Cancel',
    size: 'xl',
    shouldDismiss: async () => {
      await this.addDatacardInventory();
      return this.isModalDismissed;
    },
  };

  async addDatacardInventory() {
    this.isModalDismissed = false;
    // this.datacardFormData.suspendedDate = this.datePipe.transform(this.selectedDate, 'dd-MMM-yyyy') ?? '';
    // this.datacardFormData.dateofIssue = this.datePipe.transform(this.selectedDate, 'dd-MMM-yyyy') ?? '';
    this.datacardFormData.dateofIssue = this.datePipe.transform(this.datacardFormData.dateofIssue, 'yyyy-MM-dd') ?? '';
    this.datacardFormData.suspendedDate = this.datacardFormData.suspendedDate
      ? this.datePipe.transform(this.datacardFormData.suspendedDate, 'yyyy-MM-dd')
      : null;

    if (!this.datacardFormData.accountNo) {
      this.toastr.error('Please enter an accout no.', 'Validation Error');
      return false;
    }
    if (!this.datacardFormData.serviceProvider) {
      this.toastr.error('Please select a Service Provider.', 'Validation Error');
      return false;
    }
    if (this.datacardFormData.datacardNumber.toString().length !== 10) {
      this.toastr.error('Data card number must be exactly 10 digits.', 'Validation Error');
      return false;
    }

    if (!this.datacardFormData.simNumber || this.datacardFormData.simNumber.trim().length < 9) {
      this.toastr.error('Sim number must be at least 10 characters long.', 'Validation Error');
      return false;
    }
    if (!this.datacardFormData.connectionType) {
      this.toastr.error('Please select a valid Connection Type.', 'Validation Error');
      return false;
    }


    if (!this.datacardFormData.rental || this.datacardFormData.rental === 0) {
      this.toastr.error('Rental must be require.', 'Validation Error');
      return false;
    }
    if (!this.datacardFormData.dateofIssue) {
      this.toastr.error('Date of issue be require.', 'Validation Error');
      return false;
    }
    if (!this.datacardFormData.conditionId || this.datacardFormData.conditionId === 0) {
      this.toastr.error('Condition be require.', 'Validation Error');
      return false;
    }

    console.log('Payload:', this.datacardFormData);
    const result = await Swal.fire({
      title: 'Are you sure?',
      text: this.datacardFormData.id === 0 ? 'Do you want to Add Data card?' : 'Do you want to Update Data card?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes',
      cancelButtonText: 'Cancel',
    });
    if (result.isConfirmed) {
      const response = await this.datacardService.addDatacard(this.datacardFormData);
      this.isModalDismissed = response.isSucceeded;
      if (response.isSucceeded) {

        this.tostr.success(response.message, 'Success');
        this.datacardFormData = new DataCardDto();

        this.reloadGridData();
      } else {
        this.tostr.error(response.message, 'Error!');
      }
    }
  }

  getServiceProvider() {
    this.serviceProviders = []; // Clear existing models
    this.datacardService.fetchActivateServiceProvider().subscribe({
      next: (response) => {
        if (response?.data) {
          this.serviceProviders = response.data;
          this.cdr.detectChanges();
        } else {
          //console.warn("No models received for brand:", brandId, "asset:", assetId);
        }
      },
      error: (err: any) => console.error("Error fetching models:", err),
    });
  }

  getConnectionType() {
    this.connectionTypes = [];
    this.datacardService.fetchActivateConnectionType().subscribe({
      next: (response) => {
        this.connectionTypes = response.data;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching brands:', err);
      },
    });

  }

  public importDatacardModalConfig: ModalConfig = {
    modalTitle: 'Import data card',
    dismissButtonLabel: 'Import',
    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      await this.importAssetInventoryAsync()
      return this.isModalDismissed;
    },
  };

  selectedFile: File | null = null;
  async importAssetInventoryAsync(): Promise<void> {
    // console.log(this.requestNumber)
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


        this.datacardService.triggerDatacardImport(this.requestNumber, this.updateSapAdminCode).subscribe({
          next: (response: any) => {
            if (response.isSucceeded) {
              this.tostr.success(response.message);
              this.reloadGridData();
            } else {
              this.tostr.error(response.message, "Error");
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
      this.tostr.error('File upload failed. Please try again.', 'Error');
    }
  }

  async validateFile() {
    await this.validateAndDumpDatacardInventoryFile();

    console.log(this.selectedFile)

  }

  async validateAndDumpDatacardInventoryFile(): Promise<void> {

    this.isModalDismissed = false;
    if (!this.selectedFile) {
      this.tostr.error('Please select a file before validate.', 'Validation Error');
      return;
    }

    try {
      const result = await Swal.fire({
        title: 'Are you sure?',
        text: 'Do you want to import the Data Card Inventory?',
        icon: 'warning',
        showCancelButton: true,
        confirmButtonText: 'Yes, Import',
        cancelButtonText: 'Cancel',
      });
      if (result.isConfirmed) {
        const response = await this.datacardService.validateAndDumpDatacardInventoryFile(this.selectedFile);

        const { isSucceeded, message, data } = response;

        this.isValidateSucceeded = isSucceeded;

        // Show invalid master button only if invalid entries are found
        this.showInvalidMastserBtn = !!data?.invalidEntries?.length;
        this.invalidMasterList = data?.invalidEntries || [];
        if (isSucceeded) {
          this.requestNumber = data?.requestId || '';
          this.tostr.success(message);
          this.reloadGridData();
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
    this.tostr.error(message, 'Validation Error');
    this.selectedFile = null;
    inputElement.value = ''; // Clear the file input field
  }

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
  enforceMaxLength(event: any) {
    const value = event.target.value;
    if (value.length > 10) {
      event.target.value = value.slice(0, 10);
      this.datacardFormData.datacardNumber = parseInt(value.slice(0, 10), 10);
    }
  }
}
