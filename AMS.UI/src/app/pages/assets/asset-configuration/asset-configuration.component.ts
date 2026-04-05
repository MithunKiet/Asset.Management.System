import { DatePipe } from '@angular/common';
import { ChangeDetectorRef, Component, ElementRef, HostListener, ViewChild } from '@angular/core';
import { FormControl } from '@angular/forms';
import { ColDef, GridApi, GridOptions, GridReadyEvent, IDatasource, IGetRowsParams, themeBalham } from 'ag-grid-community';
import { ToastrService } from 'ngx-toastr';
import { ModalComponent, ModalConfig } from 'src/app/_metronic/partials';
import { MultipleActionButtonComponent } from 'src/app/_metronic/partials/agGrid/multiple-action-button/multiple-action-button.component';
import { AssetConfigurationRequest } from 'src/app/models/dto/assets/asset-configuration-request.dto';
import { HardwareSpecifications } from 'src/app/models/enums/hardwar-specification.enum';
import { InventoryService } from 'src/app/services/inventory/inventory.service';
import { MastersService } from 'src/app/services/masters/masters.service';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-asset-configuration',
  templateUrl: './asset-configuration.component.html',
  styleUrl: './asset-configuration.component.scss'
})
export class AssetConfigurationComponent {

  //#region 🔸 Public Properties
  public theme = themeBalham;
  public rowHeight = 30;
  public gridApi!: GridApi;
  public showInvalidBtn = false;
  public isModalDismissed = true;
  public isValidateSucceeded = false;
  public requestNumber = '';
  public selectedFile: File | null = null;
  public invalidSerialNumbers: any[] = [];
  public storageOptions: any[];
  public processorObj: any[];
  public ramStorageObj: any[];
  public diskStorageObj: any[];
  public assetConfigurationPayload = new AssetConfigurationRequest();
  public isValidserialNumber: boolean = false;
  public gridHeight: string = '480px';
  public checkedAssetConfiguration: any = null;
  public checkedAccessoryMappings: any[] = [];
  public checkMessage = '';
  //#endregion

  //#region 🔸 ViewChild References
  @ViewChild('fileImport') fileInput!: ElementRef<HTMLInputElement>;
  @ViewChild('modalAssetConfiguration') private modalAssetConfiguration?: ModalComponent;
  @ViewChild('modalCheckAssetConfiguration') private modalCheckAssetConfiguration?: ModalComponent;
  @ViewChild('modalImportAssetConfiguration') private modalImportAssetConfiguration?: ModalComponent;
  @ViewChild('modalInvalidSerialNumber') private modalInvalidSerialNumber?: ModalComponent;
  @ViewChild('modalHardwareSpecifications') private modalHardwareSpecifications?: ModalComponent;

  //#endregion

  //#region 🔸 Constructor
  constructor(
    private cdr: ChangeDetectorRef,
    private toastr: ToastrService,
    private datePipe: DatePipe,
    private inventory: InventoryService,
    private mastersService: MastersService
  ) { }
  //#endregion

  public readonly HardwareSpecifications = HardwareSpecifications;
  public selectedType: HardwareSpecifications = HardwareSpecifications.Processor;



  //#region 🔸 Angular Lifecycle
  async ngOnInit(): Promise<void> {
    this.setGridHeight();
    this.getAssetProcessor('Processor');
    this.getAssetRAMStorage('RAM');
    this.getAssetDiskStorage('Storage');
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

  //#region 🔸 AG Grid Configuration
  public defaultColDef: ColDef = {
    editable: true,
    width: 120,
    suppressSizeToFit: true,
    filter: 'agTextColumnFilter',
    filterParams: { filterOptions: ['contains'], maxNumConditions: 1 },
  };

  public columnDefs: ColDef[] = [
    {
      field: 'id',
      headerName: 'Actions',
      width: 100,
      cellRenderer: MultipleActionButtonComponent,
      cellRendererParams: {
        onEditModalOpen: this.handleOpenUpdateModelModal.bind(this),
        onItemDelete: this.handleDeleteClick.bind(this),
      },
      pinned: 'left',
      filter: false,
      editable: false,
    },
    {
      field: 'departmentAssetCode', headerName: 'IT Asset Code', width: 100, editable: true,
      cellRenderer: this.downloadRenderer, pinned: 'left'
    },
    { field: 'serialNumber', pinned: 'left' },
    { field: 'asset', headerName: 'Asset Name' },
    { field: 'brand' },
    { field: 'model' },
    {
      field: 'processor', headerName: 'Processor', minWidth: 180, maxWidth: 250,
    },
    {
      field: 'ram', headerName: 'RAM',
      valueGetter: (params: any) => `${params.data?.ram ?? ''} ${params.data?.ramUnit ?? ''}`.trim(),
    },
    {
      field: 'storage', headerName: 'Storage',
      valueGetter: (params: any) => `${params.data?.storage ?? ''} ${params.data?.storageUnit ?? ''}`.trim(),
    },
    ...[
      { field: 'hasCharger', headerName: 'Charger' },
      { field: 'hasDataCard', headerName: 'DataCard' },
      { field: 'hasLaptopBag', headerName: 'Bag' },
      { field: 'hasMouse', headerName: 'Mouse' },
      { field: 'hasMonitor', headerName: 'Monitor' },
      { field: 'hasKeyboard', headerName: 'Keyboard', maxWidth: 80 },

      { field: 'hasUPS', headerName: 'UPS' },
    ].map((col) => ({
      ...col,
      minWidth: 50,
      maxWidth: 80,
      valueGetter: (params: any) => {
        const data = params.data;
        return data && typeof data[col.field] !== 'undefined' ? (data[col.field] ? 'Yes' : 'No') : '';
      },
      cellStyle: (params: any) => {
        const data = params.data;
        return data && data[col.field] ? { color: 'green' } : { color: 'red' };
      },
    })),
    {
      field: 'createdDate', filter: false, headerName: 'Created Date',
      cellRenderer: (params: any) => this.datePipe.transform(params.value, 'dd-MM-yyyy'),
    },
  ];

  public gridOptions: GridOptions = {
    rowModelType: 'infinite',
    pagination: true,
    paginationPageSize: 100,
    paginationPageSizeSelector: [100, 200, 300, 400, 500],
    cacheBlockSize: 100,
    maxBlocksInCache: 100,
    headerHeight: 30,
    groupHeaderHeight: 40,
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
        const sorting = this.gridApi.getColumnState()
          .filter(col => col.sort)
          .map(col => `${col.colId} ${col.sort}`)
          .join(',');

        this.inventory.fetchPaginatedAssetConfigurations(pageIndex + 1, pageSize, sorting, filters).subscribe({
          next: response => {
            const totalItems = response.headers?.get('pagination')
              ? JSON.parse(response.headers.get('pagination')).totalItems
              : 0;
            params.successCallback(response.body, totalItems);
          },
          error: () => {
            this.toastr.error('Failed to fetch models');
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

  downloadRenderer(params: any): string {
    return params.data?.oasFile
      ? `<a href="${params.data.oasFile}" target="_blank" download>${params.value}</a>`
      : params.value || '';
  }
  //#endregion

  //#region 🔸 Asset Config Modals
  public async handleOpenUpdateModelModal(asset: any): Promise<void> {
    Object.assign(this.assetConfigurationPayload, {
      id: asset.assetConfigurationId,
      assetInventoryId: asset.id,
      serialNumber: asset.serialNumber,
      processorId: asset.processorId,
      ramId: asset.ramId,
      storageId: asset.storageId,
      hasDataCard: asset.hasDataCard,
      hasLaptopBag: asset.hasLaptopBag,
      hasMouse: asset.hasMouse,
      hasMonitor: asset.hasMonitor,
      hasKeyboard: asset.hasKeyboard,
      hasCharger: asset.hasCharger,
      hasUPS: asset.hasUPS,
      remarks: asset.remarks,
    });

    if (this.modalAssetConfiguration) {
      await this.modalAssetConfiguration.open();
      this.modalAssetConfiguration.modalConfig.modalTitle = 'Update Asset Configuration';
      this.modalAssetConfiguration.modalConfig.dismissButtonLabel = 'Update';
    } else {
      console.error('Create Asset modal is not available.');
    }
    this.cdr.detectChanges();
  }

  public async handleDeleteClick(asset: any): Promise<void> { }

  public async openCreateConfiguration() {
    this.isValidserialNumber = false;
    this.assetConfigurationPayload.serialNumber = '';
    if (this.modalAssetConfiguration) {
      await this.modalAssetConfiguration.open();
      this.modalAssetConfiguration.modalConfig.modalTitle = 'Add Asset Configuration';
      this.modalAssetConfiguration.modalConfig.dismissButtonLabel = 'Add';
    } else {
      console.error('Create Asset modal is not available.');
    }
  }

  public async openCheckConfiguration(): Promise<void> {
    this.isValidserialNumber = false;
    this.assetConfigurationPayload.serialNumber = '';
    this.checkedAssetConfiguration = null;
    this.checkedAccessoryMappings = [];
    this.checkMessage = '';
    if (this.modalCheckAssetConfiguration) {
      await this.modalCheckAssetConfiguration.open();
    } else {
      console.error('Check Asset modal is not available.');
    }
  }

  public async checkAssetConfiguration(): Promise<void> {
    const serialNumber = this.assetConfigurationPayload.serialNumber?.trim();
    if (!serialNumber) {
      this.toastr.error('Please enter a serial number.', 'Validation Error');
      return;
    }

    const response = await this.inventory.getAssetConfiguration(serialNumber);
    this.checkMessage = response.message || '';
    if (response.isSucceeded && response.data) {
      this.checkedAssetConfiguration = response.data.assetConfiguration || null;
      this.checkedAccessoryMappings = response.data.accessoryMappings || [];
    } else {
      this.checkedAssetConfiguration = null;
      this.checkedAccessoryMappings = [];
      this.toastr.error(response.message || 'No data found.', 'Error');
    }
    this.cdr.detectChanges();
  }
  //#endregion

  //#region 🔸 Master Data Fetchers
  async getAssetProcessor(type: string): Promise<void> {
    this.mastersService.fatchAssetConfiguration(type).subscribe({
      next: (response) => {
        this.processorObj = response.data;
        this.cdr.detectChanges();
      },
      error: (err) => console.error('Error fetching configurations:', err),
    });
  }

  async getAssetRAMStorage(type: string): Promise<void> {
    this.mastersService.fatchAssetConfiguration(type).subscribe({
      next: (response) => {
        this.ramStorageObj = response.data;
        this.cdr.detectChanges();
      },
      error: (err) => console.error('Error fetching RAM storage:', err),
    });
  }

  async getAssetDiskStorage(type: string): Promise<void> {
    this.mastersService.fatchAssetConfiguration(type).subscribe({
      next: (response) => {
        this.diskStorageObj = response.data;
        this.cdr.detectChanges();
      },
      error: (err) => console.error('Error fetching disk storage:', err),
    });
  }
  //#endregion

  //#region 🔸 Modal Configurations

  public createAssetConfigurationModalConfig: ModalConfig = {
    modalTitle: 'Add Asset Configuration',
    dismissButtonLabel: 'Add',
    closeButtonLabel: 'Cancel',
    size: 'lg',
    shouldDismiss: async () => {
      await this.createAssetConfigurationAsync();
      return this.isModalDismissed;
    },
  };

  public checkAssetConfigurationModalConfig: ModalConfig = {
    modalTitle: 'Check Asset Configuration',
    hideDismissButton: () => true,
    closeButtonLabel: 'Close',
    size: 'lg',
     shouldDismiss: async () => {
      await this.getAssetConfiguration();
      return false;
    },
  };

  public importAssetConfigurationModalConfig: ModalConfig = {
    modalTitle: 'Import Asset Configuration',
    dismissButtonLabel: 'Import',
    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      await this.importAssetConfigurationAsync();
      return this.isModalDismissed;
    },
  };

  public invalidMasterModalConfig: ModalConfig = {
    modalTitle: 'Invalid Serial Numbers',
    hideDismissButton: () => true,
    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => this.isModalDismissed,
  };
  //#endregion

  //#region 🔸 File Import Handlers

  public onFileSelected(event: Event): void {
    const inputElement = event.target as HTMLInputElement;
    const file = inputElement.files?.[0];

    if (!file) return;

    if (!this.isValidFileType(file.type)) {
      this.showError('Invalid file type! Please upload an Excel file (.xlsx or .xls).', inputElement);
      return;
    }

    if (!this.isValidFileSize(file.size)) {
      this.showError('File size exceeds the 50MB limit.', inputElement);
      return;
    }

    this.showInvalidBtn = false;
    this.selectedFile = file;
  }

  private isValidFileType(fileType: string): boolean {
    const allowedTypes = [
      'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',
      'application/vnd.ms-excel',
    ];
    return allowedTypes.includes(fileType);
  }

  private isValidFileSize(fileSize: number): boolean {
    const MAX_SIZE = 50 * 1024 * 1024; // 50MB
    return fileSize <= MAX_SIZE;
  }

  private showError(message: string, inputElement: HTMLInputElement): void {
    this.toastr.error(message, 'Validation Error');
    this.selectedFile = null;
    inputElement.value = '';
  }
  //#endregion

  //#region 🔸 Modal Operations

  public async openImport(): Promise<void> {
    this.showInvalidBtn = false;
    if (this.modalImportAssetConfiguration) {
      if (this.fileInput) this.fileInput.nativeElement.value = '';
      this.cdr.detectChanges();
      await this.modalImportAssetConfiguration.open();
    } else {
      console.error('Import modal is not available.');
    }
  }

  public async showInvalidMaster(): Promise<void> {
    if (this.modalInvalidSerialNumber) {
      await this.modalInvalidSerialNumber.open();
    } else {
      console.error('Invalid serial number modal is not available.');
    }
  }
  //#endregion

  //#region 🔸 Validation and Import Actions

  public async validateFile(): Promise<void> {
    await this.validateAndDumpAssetConfigurationFile();
  }

  private async validateAndDumpAssetConfigurationFile(): Promise<void> {
    this.isModalDismissed = false;
    if (!this.selectedFile) {
      this.toastr.error('Please select a file before validating.', 'Validation Error');
      return;
    }

    const result = await Swal.fire({
      title: 'Are you sure?',
      text: 'Do you want to validate the asset configuration?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes, validate',
      cancelButtonText: 'No, cancel',
    });

    if (result.isConfirmed) {
      try {
        const response = await this.inventory.validateAndDumpAssetConfigurationFile(this.selectedFile);
        const { isSucceeded, message, data } = response;
        this.isValidateSucceeded = isSucceeded;
        this.showInvalidBtn = !!data?.invalidEntries?.length;
        this.invalidSerialNumbers = data?.invalidEntries || [];
        this.requestNumber = data?.requestId || '';

        isSucceeded ? this.toastr.success(message) : this.toastr.error(message, 'Error');
        this.cdr.detectChanges();
      } catch (error) {
        this.toastr.error('Validation failed. Please try again.', 'Error');
      }
    }
  }

  public async importAssetConfigurationAsync(): Promise<void> {
    this.isModalDismissed = false;
    if (!this.isValidateSucceeded) {
      this.toastr.error('Please validate the file first.', 'Validation Error');
      return;
    }
    if (!this.selectedFile) {
      this.toastr.error('Please select a file before uploading.', 'Validation Error');
      return;
    }

    const result = await Swal.fire({
      title: 'Are you sure?',
      text: 'Do you want to import the asset configuration?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes, import',
      cancelButtonText: 'Cancel',
    });

    if (result.isConfirmed) {
      try {
        this.inventory.triggerAssetConfigurationImport(this.requestNumber).subscribe({
          next: (response) => {
            if (response.isSucceeded) {
              this.reloadGridData();
              this.toastr.success(response.message, 'Succeeded');
            } else {
              this.toastr.error(response.message, 'Error');
            }
            this.cdr.detectChanges();
          },
          error: (err) => {
            console.error('Error importing configuration:', err);
          },
        });
      } catch (error) {
        this.toastr.error('File upload failed. Please try again.', 'Error');
      }
    }
  }
  //#endregion

  //#region 🔸 Download Asset Configuration Template

  public downloadAssetConfigurationTemplate(): void {
    this.inventory.exportAssetConfigurationTemplates().subscribe({
      next: (data: Blob) => {
        const fileName = `AssetConfigurationTemplate_${Date.now()}.xlsx`;
        const blobUrl = URL.createObjectURL(data);
        const link = document.createElement('a');
        link.href = blobUrl;
        link.download = fileName;
        link.click();
        URL.revokeObjectURL(blobUrl);
      },
      error: (error) => {
        console.error('Error downloading Excel file:', error);
      },
    });
  }

  public downloadAssetConfigurationExcel(): void {
    const filters = this.gridApi.getFilterModel();
    const sorting = this.gridApi.getColumnState()
      .filter(col => col.sort)
      .map(col => `${col.colId} ${col.sort}`)
      .join(',');

    console.log('filters', filters);
    console.log('sorting', sorting);
  }
  //#endregion

  //#region 🔸 Serial Number Validation

  public async validateSerialNumber(): Promise<void> {
    if (!this.assetConfigurationPayload.serialNumber) {
      this.toastr.error('Please enter a serial number.', 'Validation Error');
      return;
    }
    const response = await this.inventory.validateAssetSerialNumber(this.assetConfigurationPayload.serialNumber);
    this.isValidserialNumber = response.isSucceeded;
    if (response.isSucceeded) {
      this.assetConfigurationPayload.assetInventoryId = response.data?.assetId;
      this.toastr.success(response.message);
    } else {
      this.toastr.error(response.message);
    }
  }
  //#endregion


  //#region 🔸 Serial Number Validation

  public async getAssetConfiguration(): Promise<void> {
    if (!this.assetConfigurationPayload.serialNumber) {
      this.toastr.error('Please enter a serial number.', 'Validation Error');
      return;
    }
    const response = await this.inventory.getAssetConfiguration(this.assetConfigurationPayload.serialNumber);
    this.isValidserialNumber = response.isSucceeded;
    if (response.isSucceeded) {
      this.assetConfigurationPayload.assetInventoryId = response.data?.assetId;
      //this.toastr.success(response.message);
    } else {
      //this.toastr.error(response.message);
    }
  }
  //#endregion
 

  //#region 🔸 Create or Update Asset Configuration

  public async createAssetConfigurationAsync(): Promise<void> {
    this.isModalDismissed = false;
    if (!this.isValidserialNumber) {
      this.toastr.error('Please validate the serial number first.', 'Validation Error');
      return;
    }

    const result = await Swal.fire({
      title: 'Are you sure?',
      text: 'Do you want to add the asset configuration?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes, add',
      cancelButtonText: 'No, cancel',
      reverseButtons: true,
      allowOutsideClick: false,
      allowEscapeKey: false,
      focusCancel: true,
    });

    if (result.isConfirmed) {
      try {
        const response = await this.inventory.createUpdateAssetConfiguration(this.assetConfigurationPayload);
        this.isModalDismissed = response.isSucceeded;
        if (response.isSucceeded) {
          this.reloadGridData();
          this.toastr.success(response.message, 'Succeeded');
          this.assetConfigurationPayload = new AssetConfigurationRequest();
        } else {
          this.toastr.error(response.message, 'Error');
        }
      } catch (error) {
        this.toastr.error('Operation failed. Please try again.', 'Error');
      }
    }
  }
  //#endregion




  //#region 🔸 Create new Hardware Specifications

  allCapacities: number[] = [
    1, 2, 3, 4, 6, 8, 12, 16, 20, 24, 32, 40, 48, 60, 64, 80,
    96, 120, 128, 160, 180, 200, 240, 250, 256, 275, 300, 320,
    400, 480, 500, 512, 750, 960, 1000, 1024, 1920, 2000, 2048,
    3000, 3840, 4000, 4096, 6000, 7680, 8000, 10000, 12000,
    14000, 15360, 16000, 18000, 20000, 22000, 24000, 30000,
    30720, 61440
  ];


  hardwareSpecificationPayload: any = {
    itemType: this.HardwareSpecifications.Processor,
    hardwareSpecifications: '',
    capacity: 0,
    unit: ''
  };

  public async openNewHardwareSpecifications(type: number): Promise<void> {
    this.hardwareSpecificationPayload = {
      hardwareSpecifications: '',
      capacity: 0,
      unit: ''
    };
    this.selectedType = type;
    this.isValidserialNumber = false;
    this.assetConfigurationPayload.serialNumber = '';
    if (this.modalHardwareSpecifications) {
      this.modalHardwareSpecifications.modalConfig.modalTitle = "Add Processor/RAM/Storage";
      this.modalHardwareSpecifications.modalConfig.dismissButtonLabel = 'Add';
      await this.modalHardwareSpecifications.open();

    } else {
      console.error('Create Asset modal is not available.');
    }
  }

  onItemTypeChange(event: Event): void {
    const input = event.target as HTMLInputElement;
    console.log('Selected type:', this.selectedType, 'Raw value:', input.value);

    // Example: reset capacity/unit when switching
    if (this.selectedType === this.HardwareSpecifications.Processor) {
      this.hardwareSpecificationPayload.capacity = 0;
      this.hardwareSpecificationPayload.unit = '';
    } else {
      this.hardwareSpecificationPayload.hardwareSpecifications = this.composeHardwareName()

    }
  }



  private composeHardwareName(): string {
    if (this.selectedType === this.HardwareSpecifications.Processor) {
      return this.hardwareSpecificationPayload.hardwareSpecifications || '';
    }

    const capacity = Number(this.hardwareSpecificationPayload.capacity);
    const unit = (this.hardwareSpecificationPayload.unit || '').toString().trim();

    if (!Number.isFinite(capacity) || capacity <= 0 || !unit) {
      return ''; // incomplete info -> don't set a derived name
    }

    // example: "16 GB"
    return `${capacity} ${unit}`;
  }

  onCapacityChange(event: Event): void {
    // keep this log for debugging
    const input = event.target as HTMLSelectElement;
    console.log('onCapacityChange - selectedType:', this.selectedType, 'raw value:', input.value);

    // capacity is already bound via ngModel, but ensure it's numeric
    this.hardwareSpecificationPayload.capacity = Number(input.value);

    // update the name only for non-Processor types
    if (this.selectedType !== this.HardwareSpecifications.Processor) {
      this.hardwareSpecificationPayload.hardwareSpecifications = this.composeHardwareName();
    }
  }

  onUnitChange(event: Event): void {
    const input = event.target as HTMLSelectElement;
    console.log('onUnitChange - selectedType:', this.selectedType, 'raw value:', input.value);

    // update unit in payload
    this.hardwareSpecificationPayload.unit = input.value;

    if (this.selectedType !== this.HardwareSpecifications.Processor) {
      this.hardwareSpecificationPayload.hardwareSpecifications = this.composeHardwareName();
    }
  }












  public createHardwareSpecificationsModalConfig: ModalConfig = {
    modalTitle: 'Add Processor',
    dismissButtonLabel: 'Add',
    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      await this.createHardwareSpecificationsAsync();
      return this.isModalDismissed;
    },
  };


  public async createHardwareSpecificationsAsync(): Promise<void> {
    this.isModalDismissed = false;
    if (!this.hardwareSpecificationPayload.hardwareSpecifications) {
      this.toastr.error('Hardware specifications are required.', 'Validation Failed');
      return;
    }
    if (this.selectedType != HardwareSpecifications.Processor) {
      if (!this.hardwareSpecificationPayload.capacity) {
        this.toastr.error('Please provide a valid capacity.', 'Validation Failed');
        return;
      }
      if (!this.hardwareSpecificationPayload.unit) {
        this.toastr.error('Please select a capacity unit.', 'Validation Failed');
        return;
      }
    }
    this.hardwareSpecificationPayload.itemType = this.selectedType;
    // if (this.selectedType != HardwareSpecifications.Processor) {
    //   this.hardwareSpecificationPayload.hardwareSpecifications = this.hardwareSpecificationPayload.capacity + ' ' + this.hardwareSpecificationPayload.unit;
    // }
    console.log('Payload:', this.hardwareSpecificationPayload);
    const result = await Swal.fire({
      title: 'Confirm Action',
      text: 'Do you want to save this hardware specification?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes, Save',
      cancelButtonText: 'Cancel',
      reverseButtons: true,
      allowOutsideClick: false,
      allowEscapeKey: false,
      focusCancel: true,
    });

    if (result.isConfirmed) {
      try {
        const response = await this.mastersService.createHardwareSpecification(this.hardwareSpecificationPayload);
        this.isModalDismissed = response.isSucceeded;
        if (response.isSucceeded) {
          this.reloadGridData();
          this.toastr.success(response.message, 'Succeeded');
          this.assetConfigurationPayload = new AssetConfigurationRequest();
        } else {
          this.toastr.error(response.message, 'Error');
        }
      } catch (error) {
        this.toastr.error('Operation failed. Please try again.', 'Error');
      }
    }
  }



  //#endregion

}


