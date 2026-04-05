import { DatePipe } from '@angular/common';
import { ChangeDetectorRef, Component, ElementRef, QueryList, ViewChild, ViewChildren } from '@angular/core';
import { ColDef, GridApi, GridOptions, GridReadyEvent, IDatasource, IGetRowsParams, themeBalham } from 'ag-grid-community';
import { ToastrService } from 'ngx-toastr';
import { firstValueFrom } from 'rxjs';
import { ModalComponent, ModalConfig } from 'src/app/_metronic/partials';
import { MultipleActionButtonComponent } from 'src/app/_metronic/partials/agGrid/multiple-action-button/multiple-action-button.component';
import { StatusCheckBoxComponent } from 'src/app/_metronic/partials/agGrid/status-check-box/status-check-box.component';
import { AccessoryDetailReq } from 'src/app/models/dto/accessories/accessoryDetailReq';
import { AccessoryHeaderReq } from 'src/app/models/dto/accessories/accessoryHeaderReq';
import { AccessoryRequestDto } from 'src/app/models/dto/accessories/accessoryRequestDto';
import { AccessoryView } from 'src/app/models/dto/accessories/accessoryView';
import { AccessoryInventoryHeaderView } from 'src/app/models/dto/accessories/inventories/accessory-inventory-header-view.dto';
import { Brand } from 'src/app/models/dto/brands/brand';
import { IModel } from 'src/app/models/dto/model/model';
import { ModelRequestDto } from 'src/app/models/dto/model/modelRequestDto';
import { VendorMasterReqDto } from 'src/app/models/dto/vendors/vendorMasterReqDto';
import { AccessoryInventoryService } from 'src/app/services/accessories/accessory-inventory.service';
import { AccessoryService } from 'src/app/services/accessories/accessory.service';
import { BrandService } from 'src/app/services/brand/brand.service';
import { ModelService } from 'src/app/services/model/model.service';
import { VendorService } from 'src/app/services/vendors/vendor.service';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-accessory-inventory',
  templateUrl: './accessory-inventory.component.html',
  styleUrl: './accessory-inventory.component.scss'
})
export class AccessoryInventoryComponent {

  //#region VARIABLES & PROPERTIES

  // Theme and UI-related properties
  public theme = themeBalham;
  public rowHeight = 30;
  public isModalDismissed = false;

  // Form data properties
  public accessoryFormData: AccessoryHeaderReq = new AccessoryHeaderReq();
  public modelFormData: ModelRequestDto = new ModelRequestDto();
  public accessoryNewFormData: AccessoryRequestDto = new AccessoryRequestDto();

  // Data collections
  vendors: VendorMasterReqDto[] = [];
  accessories: AccessoryView[] = [];
  activeBrands: Brand[] = [];
  models: IModel[] = [];
  accessoryData: AccessoryHeaderReq;
  selectedDate: Date = new Date();
  selectedRow: AccessoryRow;
  rows: AccessoryRow[] = [];
  dateFormat = 'dd-MM-yyyy';

  @ViewChild('accessoryModal') private accessoryModal?: ModalComponent;

  public accessoryModalConfig: ModalConfig = {
    modalTitle: 'New Inventory',
    dismissButtonLabel: 'Add',
    closeButtonLabel: 'Cancel',
    size: 'modal-dialog modal-fullscreen-xxl-down',
    shouldDismiss: async () => {
      await this.upsertAccessories();
      console.log(this.isModalDismissed)
      return this.isModalDismissed;
    },
  };

  //#endregion

  //#region CONSTRUCTOR
  constructor(
    private tostr: ToastrService,
    private datePipe: DatePipe,
    private accessoryService: AccessoryService,
    private inventoryService: AccessoryInventoryService,
    private brandService: BrandService,
    private modelService: ModelService,
    private vendorService: VendorService,
    private cdr: ChangeDetectorRef
  ) {
    this.getActivateAccessories();
    //this.addRow(); // Initialize with one row
  }
  //#endregion

  //#region LIFECYCLE HOOKS
  async ngOnInit(): Promise<void> {
    await this.getActiveVendors();
    await this.getActiveBrand();
    this.getAccessoryInventoryAsync(1)
  }
  //#endregion

  //#region AG-GRID CONFIGURATION
  public gridApi!: GridApi;

  public defaultColDef: ColDef = {
    editable: true,
    resizable: true,
    suppressSizeToFit: true,
    filter: 'agTextColumnFilter',
    filterParams: { filterOptions: ['contains'], maxNumConditions: 1 }
  };

  public columnDefs: ColDef[] = [
    {
      field: 'id',
      headerName: 'Actions',
      editable: false,
      filter: false,
      cellRenderer: MultipleActionButtonComponent,
      cellRendererParams: () => ({
        onEditModalOpen: this.handleOpenUpdateModelModal.bind(this),
        onItemDelete: this.deleteAccessoryInventory.bind(this)
      }),
      minWidth: 100,
      maxWidth: 100,
      pinned: 'left'
    },
    {
      field: 'vendorName',
      headerName: 'Vendor',

    },
    { field: 'sapCode', headerName: 'SAP Code' },

    {
      field: 'invoiceNumber',
      headerName: 'Invoice Number',
      valueFormatter: ({ value }) => value?.toUpperCase() || '',

      cellRenderer: this.downloadRenderer
    },

    {
      field: 'invoiceDate',
      headerName: 'Invoice Date',
      filter: false,
      cellRenderer: ({ value }: { value: any }) => this.datePipe.transform(value, this.dateFormat)
    },

    {
      headerName: 'Total Quantity',
      valueFormatter: ({ data }) => {
        const details = data?.accessoryInventoryDetails;
        if (!Array.isArray(details)) return '0';

        return details.reduce((total: number, item: any) => {
          const qty = Number(item?.totalQuantity);
          return total + (isNaN(qty) ? 0 : qty);
        }, 0).toString();
      },

      editable: false,
    },

    {
      field: 'isActive',
      headerName: 'Status',
      editable: false,

      cellRenderer: StatusCheckBoxComponent,
      cellRendererParams: { marginStyle: '6px', size: 'xs' }
    },
    {
      field: 'remark',
      headerName: 'Description'
    },
    {
      field: 'createdDate',
      headerName: 'Created Date',
      filter: false,
      cellRenderer: ({ value }: { value: any }) => this.datePipe.transform(value, this.dateFormat)
    }
  ];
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
  //#endregion

  //#region AG-GRID METHODS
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

        //Fetch paginated inventory data (uncomment when implementing API call)
        this.inventoryService.fetchPaginatedAccesoryInventory(pageIndex + 1, pageSize, sorting, filters).subscribe({
          next: response => {
            const totalItems = response.headers?.get('pagination') ? JSON.parse(response.headers.get('pagination')).totalItems : 0;
            console.log(response.body)
            params.successCallback(response.body, totalItems);
          },
          error: () => {
            this.tostr.error('Failed to fetch models');
            params.failCallback();
          }
        });
      }
    };
  }

  private reloadGridData(): void {
    if (this.gridApi) {
      this.gridApi.setGridOption('datasource', this.buildDatasource());
    }
  }

  downloadRenderer(params: any): string {
    if (!params.data || !params.data.docPath) {
      return params.value?.toUpperCase() || ''; // Return value if file is not available
    }
    return `
        <a href="${params.data.docPath}" target="_blank" download>
            ${params.value?.toUpperCase()}
        </a>
    `;
  }

  //#endregion

  //#region MODAL METHODS
  async openCreateAccessory() {
    this.rows = [];
    this.accessoryFormData = new AccessoryHeaderReq();
    if (this.accessoryModal) {
      await this.accessoryModal.open();
    } else {
      console.error('Create Asset modal is not available.');
    }
  }
  //#endregion

  //#region API CALLS
  public async getActiveVendors(): Promise<void> {
    this.vendorService.fatchActiveVendors().subscribe({
      next: (response) => {
        if (response?.data) {
          this.vendors = response.data;
          this.cdr.detectChanges();
        }
      },
      error: (err) => console.error("Error fetching vendors:", err),
    });
  }

  async getActiveBrand() {
    this.activeBrands = this.activeBrands.filter(model => false); // Removes all brands
    this.brandService.fetchActiveBrands().subscribe({
      next: (response) => {
        this.activeBrands = response.data;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching brands:', err);
      },
    });
  }

  async getAccessoryModelsByBrand(row: AccessoryRow) {
    this.models = [];
    this.modelService.fetchAccessoryModelsByBrand(row.brandId).subscribe({
      next: (response) => {
        row.models = [...response.data];
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching brands:', err);
      },
    });
  }

  getActivateAccessories() {
    this.accessories = []; // Clear existing models
    this.accessoryService.fetchActiveAccessories().subscribe({
      next: (response) => {
        if (response?.data) {
          this.accessories = response.data;
          this.rows?.[0] && (this.rows[0].accessories = [...response.data]);

          this.cdr.detectChanges();
        }
      },
      error: (err) => console.error("Error fetching models:", err),
    });
  }

  async getAccessoryInventoryAsync(inventoryId: number): Promise<void> {
    try {
      const [inventoryResponse, accessoriesResponse] = await Promise.all([
        firstValueFrom(this.inventoryService.fetchAccessoryInventoryAsync(inventoryId)),
        firstValueFrom(this.accessoryService.fetchActiveAccessories())
      ]);

      this.accessoryData = (inventoryResponse?.data as AccessoryHeaderReq) ?? new AccessoryHeaderReq();
      this.accessories = accessoriesResponse?.data ?? [];
      this.accessoryFormData = this.accessoryData;
      //this.selectedDate = this.accessoryData.invoiceDate ?? new Date();

      this.rows = this.accessoryData.details.map(item => ({
        id: item.id,
        accessoryId: item.accessoryId ?? 0,
        accessories: this.accessories,
        brandId: item.brandId ?? 0,
        modelId: item.modelId ?? 0,
        models: [],
        description: item.description ?? '',
        serialNumber: item.serialNumber ?? '',
        hsnCode: item.hsnCode ?? '',
        qty: item.qty ?? 0,
        unit: item.unit ?? '',
        price: item.price ?? 0,
        amount: item.amount ?? 0,
        isInvalid: false
      }));

      const brandIds = [...new Set(this.rows.map(row => row.brandId).filter(Boolean))];
      const modelPromises = brandIds.map(brandId =>
        this.modelService.fetchAccessoryModelsByBrand(brandId)
          .toPromise()
          .catch(err => {
            console.error(`Error fetching models for brandId ${brandId}:`, err);
            return { data: [] };
          })
      );

      const modelsResponses = await Promise.all(modelPromises);

      const modelsByBrand = Object.fromEntries(
        brandIds.map((brandId, index) => [brandId, modelsResponses[index]?.data ?? []])
      );

      this.rows.forEach(row => {
        if (row.brandId) {
          row.models = modelsByBrand[row.brandId] || [];
        }
      });

      this.cdr.detectChanges();

    } catch (err) {
      console.error('Error in getAccessoryInventoryAsync:', err);
    }
  }
  //#endregion

  //#region NEW MODEL COMPONENT
  @ViewChild('modalNewModel') private modalNewModel?: ModalComponent;


  public newModelModalConfig: ModalConfig = {
    modalTitle: 'New Model',
    dismissButtonLabel: 'Add',
    closeButtonLabel: 'Cancel',
    size: 'sm',
    shouldDismiss: async () => {
      await this.handleAddAccessoryModel(this.selectedRow);
      return this.isModalDismissed;
    },
  };

  async openNewModel(row: AccessoryRow): Promise<boolean> {
    if (!Number(row.brandId)) {
      this.tostr.error('Select a Make first', 'Validation Error');
      return false;
    }
    if (!this.modalNewModel) {
      console.error('Create model modal is not available.');
      return false;
    }
    return this.tryOpenModelModal(row);
  }

  private async tryOpenModelModal(row: AccessoryRow): Promise<boolean> {
    try {
      if (this.modalNewModel) {
        this.selectedRow = { ...row };
        await this.modalNewModel.open();
        this.cdr.detectChanges();
      }
      return true;
    } catch (error) {
      console.error('Error opening the modal:', error);
      return false;
    }
  }

  async handleAddAccessoryModel(row: AccessoryRow) {
    console.log(row);
    this.isModalDismissed = false;
    this.prepareModelFormData(row);

    if (!this.isModelValid()) return false;

    const response = await this.modelService.saveAccessoryModelAsync(this.modelFormData);
    return this.processResponse(row, response);
  }

  private prepareModelFormData(row: AccessoryRow): void {
    this.modelFormData.assetId = 0;
    this.modelFormData.brandId = row.brandId;
  }

  private isModelValid(): boolean {
    if (!this.modelFormData?.model) {
      this.tostr.error('Model is required', 'Validation Error');
      return false;
    }
    return true;
  }

  private processResponse(row: AccessoryRow, response: any): boolean {
    this.isModalDismissed = response.isSucceeded;
    if (response.isSucceeded) {
      this.handleSuccessResponse(row, response);
      return true;
    }
    this.tostr.error(response.message, 'Error!');
    return false;
  }

  async handleSuccessResponse(row: AccessoryRow, response: any) {
    this.tostr.success(response.message, 'Success!');

    if (!row.models) {
      row.models = [];
    }

    if (response.data?.id) {
      row.models.push(response.data);
      row.modelId = response.data.id;
    }

    this.modelFormData = new ModelRequestDto();
    this.cdr.detectChanges();
  }
  //#endregion

  //#region ACCESSORY COMPONENT: MODAL, ADD, AND VALIDATION

  @ViewChild('modalNewaccessory') private modalNewaccessory?: ModalComponent;
  @ViewChild('fileAccessory') fileAccessory!: ElementRef<HTMLInputElement>;
  @ViewChildren('inputElement') inputElements!: QueryList<ElementRef>;
  @ViewChildren('rowElement') rowElements!: QueryList<ElementRef>; // Reference to table rows

  public newAccessoryModalConfig: ModalConfig = {
    modalTitle: 'New Accesory',
    dismissButtonLabel: 'Add',
    closeButtonLabel: 'Cancel',
    size: 'sm',
    shouldDismiss: async () => {
      await this.handleAddAccessory(this.selectedRow);
      return this.isModalDismissed;
    },
  };

  //#region MODAL HANDLERS

  async openNewAccessories(row: AccessoryRow): Promise<boolean> {
    if (!this.modalNewaccessory) {
      console.error('Create model modal is not available.');
      return false;
    }
    return this.tryOpenAccessoryModal(row);
  }

  private async tryOpenAccessoryModal(row: AccessoryRow): Promise<boolean> {
    try {
      if (this.modalNewaccessory) {
        this.selectedRow = { ...row };
        await this.modalNewaccessory.open();
        this.cdr.detectChanges();
      }
      return true;
    } catch (error) {
      console.error('Error opening the modal:', error);
      return false;
    }
  }

  async handleAddAccessory(row: AccessoryRow) {
    this.isModalDismissed = false;

    if (!this.accessoryNewFormData?.name.trim()) {
      this.tostr.error('Accessory Name is required', 'Validation Error');
      return false;
    }

    const response = await this.accessoryService.createAccessoryAsync(this.accessoryNewFormData);
    return this.processResponse1(row, response);
  }

  //#endregion

  //#region API RESPONSE HANDLERS

  private processResponse1(row: AccessoryRow, response: any): boolean {
    this.isModalDismissed = response.isSucceeded;
    if (response.isSucceeded) {
      this.handleSuccessResponse1(row, response);
      return true;
    }
    this.tostr.error(response.message, 'Error!');
    return false;
  }

  async handleSuccessResponse1(row: AccessoryRow, response: any) {
    this.tostr.success(response.message, 'Success!');

    if (!row.models) {
      row.accessories = [];
    }

    if (response.data?.id) {
      row.accessories.push(response.data);
      row.modelId = response.data.id;
    }

    this.modelFormData = new ModelRequestDto();
    this.cdr.detectChanges();
  }

  //#endregion

  //#region BRAND & ACCESSORY ROW METHODS

  onBrandChange(row: AccessoryRow): void {
    row.modelId = 0;
    this.modelService.fetchAccessoryModelsByBrand(row.brandId).subscribe({
      next: (response) => {
        row.models = [...response.data];
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching brands:', err);
      },
    });
  }
  selectedRowIndex: number | 0 = 0; // track row selection

  addRow(): void {
    this.accessoryService.fetchActiveAccessories().subscribe({
      next: (response) => {
        const accessoriesList = response?.data ?? [];
        const newRow: AccessoryRow = {
          id: 0,
          accessoryId: 0,
          accessories: [...accessoriesList],
          brandId: 0,
          modelId: 0,
          models: [],
          description: '',
          serialNumber: '',
          hsnCode: '',
          qty: 1,
          unit: '',
          price: 0,
          amount: 0
        };
        this.rows.push(newRow);
        this.cdr.detectChanges();
      },
      error: (err) => console.error("Error fetching accessories:", err),
    });
  }


  copyRow(): void {
    const lastIndex = this.rows.length - 1;
    if (lastIndex < 0) {
      alert('No row available to copy.');
      return;
    }

    const rowToCopy = this.rows[lastIndex];

    this.accessoryService.fetchActiveAccessories().subscribe({
      next: (response) => {
        const accessoriesList = response?.data ?? [];
        const copiedRow: AccessoryRow = {
          id: 0,
          accessoryId: rowToCopy.accessoryId,
          accessories: [...accessoriesList],
          brandId: rowToCopy.brandId,
          modelId: rowToCopy.modelId,
          models: [...rowToCopy.models],
          description: rowToCopy.description,
          serialNumber: '', // Always blank for copied item
          hsnCode: rowToCopy.hsnCode,
          qty: rowToCopy.qty,
          unit: rowToCopy.unit,
          price: rowToCopy.price,
          amount: rowToCopy.price * rowToCopy.qty
        };

        this.rows.push(copiedRow);
        this.cdr.detectChanges();
      },
      error: (err) => console.error("Error fetching accessories:", err),
    });
  }
  //#endregion

  //#region ROW UTILITIES

  removeRow(index: number) {
    this.rows.splice(index, 1);
  }

  updateAmount(row: AccessoryRow) {
    row.amount = (row.qty || 0) * (row.price || 0);
  }

  calculateAmount(row: AccessoryRow) {
    return row.qty * row.price;
  }

  genrateFormData() {
    this.accessoryFormData.details = this.rows.map(row => new AccessoryDetailReq({
      accessoryId: row.accessoryId,
      brandId: row.brandId,
      modelId: row.modelId,
      description: row.description,
      serialNumber: row.serialNumber,
      hsnCode: row.hsnCode,
      qty: row.qty,
      unit: row.unit,
      price: row.price,
      amount: row.amount
    }));
    this.cdr.detectChanges();
  }

  //#endregion


  validateRows(): boolean {
    let isValid = true;
    const errors: string[] = [];
    let firstInvalidInput: ElementRef | null = null;
    let firstInvalidRow: ElementRef | null = null;

    if (this.rows.length === 0) {
      this.tostr.error('Please add at least one row', 'Validation Error');
      return false;
    }

    this.rows.forEach(row => row.isInvalid = false);

    const inputArray = this.inputElements.toArray();
    const rowArray = this.rowElements.toArray();

    this.rows.forEach((row, rowIndex) => {
      const rowErrors: string[] = [];

      const validations = [
        { field: row.accessoryId, message: 'Accessory is required' },
        { field: row.brandId, message: 'Brand/Make is required' },
        //{ field: row.modelId, message: 'Model is required' },
        //{ field: row.description?.trim(), message: 'Description is required' },
        //{ field: row.serialNumber?.trim(), message: 'Serial Number is required' },
        { field: row.hsnCode?.trim(), message: 'HSN/SAC Code is required' },
        { field: row.qty > 0, message: 'Quantity must be greater than 0' },
        //{ field: row.unit?.trim(), message: 'Unit is required' },
        { field: row.price > 0, message: 'Price must be greater than 0' }
      ];

      validations.forEach((v, i) => {
        if (!v.field) {
          rowErrors.push(v.message);
          const inputIndex = rowIndex * validations.length + i;
          if (!firstInvalidInput && inputArray[inputIndex]) {
            firstInvalidInput = inputArray[inputIndex];
            firstInvalidRow = rowArray[rowIndex];
          }
        }
      });

      if (rowErrors.length > 0) {
        isValid = false;
        row.isInvalid = true;
        errors.push(`Row ${rowIndex + 1}: ${rowErrors.join(', ')}`);
      }
    });

    if (!isValid) {
      this.tostr.error(errors.join('<br>'), 'Validation Error', {
        enableHtml: true,
        closeButton: true,
        progressBar: true
      });

      setTimeout(() => {
        firstInvalidRow?.nativeElement.scrollIntoView({ behavior: 'smooth', block: 'center' });
        firstInvalidInput?.nativeElement.focus();
      }, 100);
    }

    return isValid;
  }



  //#region UPSERT ACCESSORIES
  async upsertAccessories() {
    this.accessoryFormData.invoiceDate = this.datePipe.transform(this.selectedDate, 'dd-MMM-yyyy') ?? '';
    this.isModalDismissed = false;
    if (!this.accessoryFormData.vendorId || this.accessoryFormData.vendorId === 0) {
      this.tostr.error('Please select a valid vendor.', 'Validation Error');
      return;
    }

    if (!this.accessoryFormData.invoiceNumber?.trim()) {
      this.tostr.error('Please enter invoice number.', 'Validation Error');
      return;
    }

    const date = this.accessoryFormData.invoiceDate;
    if (!date || isNaN(new Date(date).getTime())) {
      this.tostr.error('Please enter a valid invoice date.', 'Validation Error');
      return;
    }
    this.accessoryFormData.details = this.rows;
    //console.log(this.rows)

    console.log(this.accessoryFormData)
    if (!this.validateRows()) return;

    const result = await Swal.fire({
      title: 'Are you sure?',
      text: this.accessoryFormData.id === 0
        ? 'Do you want to Add Accessory Inventory?'
        : 'Do you want to Update Accessory Inventory?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes',
      cancelButtonText: 'Cancel',
    });

    if (result.isConfirmed) {
      const response = await this.inventoryService.addAccessoryInventory(this.accessoryFormData);
      this.isModalDismissed = response.isSucceeded;

      if (response.isSucceeded) {
        this.tostr.success(response.message, 'Success!');

        const file = this.fileAccessory?.nativeElement?.files?.[0];
        if (file) {
          await this.inventoryService.uploadAccessoryInventoryDocs(file, response.data.id);
          this.fileAccessory.nativeElement.value = '';
        }
        this.reloadGridData();
        this.reloadGridExportData();
        this.accessoryFormData = new AccessoryHeaderReq();
      } else {
        this.tostr.error(response.message, 'Error!');
      }
    }
  }

  //#endregion

  public async handleOpenUpdateModelModal(asset: AccessoryInventoryHeaderView): Promise<void> {
    console.log(asset)
    this.rows = [];
    this.cdr.detectChanges();

    //this.selectedDate = new Date(asset.invoiceDate);
    this.accessoryFormData.vendorId = asset.vendorId ?? 0;
    this.accessoryFormData.invoiceNumber = asset.invoiceNumber ?? '';
    if (this.accessoryModal) {
      this.getAccessoryInventoryAsync(asset.id);

      this.accessoryModal.modalConfig.modalTitle = 'Update Inventory';
      this.accessoryModal.modalConfig.dismissButtonLabel = 'Update';
      await this.accessoryModal.open();
      this.cdr.detectChanges();
    } else {
      console.error('Update modal is not available.');
    }
  }




  //#region PLACEHOLDER METHODS

  downloadAccessoryInventoryExcel() {
    throw new Error('Method not implemented.');
  }


  //#region Asset Inventory Template
  downloadAccessoryTemplate() {
    this.accessoryService.exportAccessoriesTemplate().subscribe({
      next: (data: Blob) => {
        // Construct a name for the downloaded file
        const fileName = `AddAccessoryTemplet_${new Date().getTime()}.xlsx`;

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


  //#region Import Inventory

  @ViewChild('modalImportInventory') private modalImportInventory?: ModalComponent;
  @ViewChild('modalInvalidMaster') private modalInvalidMaster?: ModalComponent;
  @ViewChild('fileImport') fileInput!: ElementRef<HTMLInputElement>;
  public requestNumber: string = '';
  invalidMasterList: any[] = [];

  public selectedFile: File | null = null;
  public isValidateSucceeded: boolean = false;
  public showInvalidMastserBtn: boolean = false;

  // ------------------- MODAL CONFIGS -------------------

  public importInventoryModalConfig: ModalConfig = {
    modalTitle: 'Import Inventory',
    dismissButtonLabel: 'Import',
    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      await this.importAssetInventoryAsync();
      return this.isModalDismissed;
    },
  };


  // ------------------- FILE HANDLING -------------------

  onFileSelected(event: Event): void {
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
    const MAX_SIZE = 50 * 1024 * 1024; // 50MB
    return fileSize <= MAX_SIZE;
  }

  private showError(message: string, inputElement: HTMLInputElement): void {
    this.tostr.error(message, 'Validation Error');
    this.selectedFile = null;
    inputElement.value = ''; // Clear the file input field
  }

  // ------------------- VALIDATION & IMPORT -------------------

  async validateFile(): Promise<void> {
    await this.validateAndDumpAssetInventoryFile();
    console.log(this.selectedFile);
  }

  async validateAndDumpAssetInventoryFile(): Promise<void> {
    // Uncomment and complete when backend is ready

    this.isModalDismissed = false;

    if (!this.selectedFile) {
      this.tostr.error('Please select a file before validating.', 'Validation Error');
      return;
    }

    try {
      const result = await Swal.fire({
        title: 'Are you sure?',
        text: 'Do you want to validate the Asset Inventory file?',
        icon: 'question',
        showCancelButton: true,
        confirmButtonText: 'Yes, Validate',
        cancelButtonText: 'Cancel',
      });

      if (result.isConfirmed) {
        const response = await this.accessoryService.validateAndDumpAssetInventoryFile(this.selectedFile);
        const { isSucceeded, message, data } = response;

        this.isValidateSucceeded = isSucceeded;
        this.showInvalidMastserBtn = !!data?.invalidEntries?.length;
        this.invalidMasterList = data?.invalidEntries || [];

        if (isSucceeded) {
          this.requestNumber = data?.requestId || '';
          this.tostr.success(message);
        } else {
          this.tostr.error(message, 'Error');
        }

        this.cdr.detectChanges();
      }
    } catch (error) {
      this.tostr.error('File validation failed. Please try again.', 'Error');
      console.error('Validation Error:', error);
    }

  }


  // ------------------- UI Actions -------------------

  async openImport(): Promise<void> {
    if (this.modalImportInventory) {
      if (this.fileInput) {
        this.fileInput.nativeElement.value = '';
      }
      this.cdr.detectChanges();
      await this.modalImportInventory.open();
    } else {
      console.error('Import Inventory modal is not available.');
    }
  }



  onCheckboxChange(event: Event): void {
    const inputElement = event.target as HTMLInputElement;
    // Add logic if needed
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

  async showInvalidMaster() {

    if (this.modalInvalidMaster) {
      await this.modalInvalidMaster.open();
    } else {
      console.error('Create model modal is not available.');
    }
  }

  //#endregion







  //#region VIEW/EXPORT INVENTORY
  @ViewChild('modalExport') private modalExport?: ModalComponent;
  public exportModalConfig: ModalConfig = {
    id: 'exportModalPopUp',
    modalTitle: 'View Inventories',
    dismissButtonLabel: 'Export',
    closeButtonLabel: 'Cancel',
    size: 'modal-dialog modal-fullscreen-xxl-down',

    shouldDismiss: async () => {
      await this.downloadAssetInventoryExcel();
      return this.isModalDismissed;
    },
  };

  async openExportPopup() {
    if (this.modalExport) {
      await this.modalExport.open();
    } else {
      console.error('Create Asset modal is not available.');
    }
  }

  async export() {
    if (this.modalExport) {
      await this.modalExport.open();
    } else {
      console.error('Create Asset modal is not available.');
    }
  }

  public exportColumnDefs: ColDef[] = [
    {
      headerName: 'Sr.No.',
      valueGetter: 'node.rowIndex + 1',
      width: 50,
      suppressMovable: true,
      pinned: 'left',
      filter: false,
      sortable: false,
    },
    { field: 'accessory', headerName: 'Accessory', pinned: 'left' },
    { field: 'brand', headerName: 'Brand', pinned: 'left' },
    { field: 'model', headerName: 'Model', pinned: 'left' },
    { field: 'serialNumber', headerName: 'Serial No', pinned: 'left' },
    {
      field: 'vendorName',
      headerName: 'Vendor',
      minWidth: 200,
      maxWidth: 300
    },
    { field: 'sapCode', headerName: 'SAP Code' },
    {
      field: 'invoiceNumber',
      headerName: 'Invoice Number',
      valueFormatter: ({ value }) => value?.toUpperCase() || '',
      minWidth: 150,
      maxWidth: 150,
      cellRenderer: this.downloadRenderer
    },
    {
      field: 'price',
      headerName: 'Amount',
    },
    {
      field: 'invoiceDate',
      headerName: 'Invoice Date',
      filter: false,
      cellRenderer: ({ value }: { value: any }) => this.datePipe.transform(value, this.dateFormat)
    },

    {
      field: 'totalQuantity',
      headerName: 'TotalQty.',
      width: 70,
      filter: false,
      editable: false
    },
    {
      field: 'usedQuantity',
      headerName: 'AvailQty.',
      width: 70,
      filter: false,
      editable: false,
      cellRenderer: (params: any) => {
        const totalQuantity = params.data?.totalQuantity || 0;
        const usedQuantity = params.data?.usedQuantity || 0;
        const disposedQuantity = params.data?.disposedQuantity || 0;
        const availableQuantity = totalQuantity - usedQuantity - disposedQuantity;
        const color = availableQuantity > 0 ? 'green' : 'red';
        return `<span style="color: ${color}; font-weight: bold;">${availableQuantity}</span>`;
      }

    },
    {
      field: 'usedQuantity',
      headerName: 'UsedQty.',
      width: 70,
      filter: false,
      editable: false
    },
    {
      field: 'disposedQuantity',
      headerName: 'DispQty.',
      filter: false,
      editable: false,
      width: 70,

    },

    {
      field: 'remark',
      headerName: 'Description'
    },
    {
      field: 'createdDate',
      headerName: 'Created Date',
      filter: false,
      cellRenderer: ({ value }: { value: any }) => this.datePipe.transform(value, this.dateFormat)
    }
  ];



  public gridApiExport!: GridApi;


  public onExportGridReady(params: GridReadyEvent): void {
    this.gridApiExport = params.api;
    this.gridApiExport.setGridOption('datasource', this.buildExportDatasource());
  }

  private buildExportDatasource(): IDatasource {
    return {
      getRows: (params: IGetRowsParams) => {
        const pageIndex = params.startRow / (params.endRow - params.startRow);
        const pageSize = params.endRow - params.startRow;
        const filters = this.gridApiExport.getFilterModel();
        const sorting = this.gridApiExport.getColumnState().filter(col => col.sort).map(col => `${col.colId} ${col.sort}`).join(',');

        //Fetch paginated inventory data (uncomment when implementing API call)
        this.inventoryService.fetchPaginatedInventoryDetailExtendAsync(pageIndex + 1, pageSize, sorting, filters).subscribe({
          next: response => {
            const totalItems = response.headers?.get('pagination') ? JSON.parse(response.headers.get('pagination')).totalItems : 0;
            console.log(response.body)
            params.successCallback(response.body, totalItems);
          },
          error: () => {
            this.tostr.error('Failed to fetch models');
            params.failCallback();
          }
        });
      }
    };
  }
  private reloadGridExportData(): void {
    if (this.gridApiExport) {
      this.gridApiExport.setGridOption('datasource', this.buildExportDatasource());
    }
  }


  //#endregion
  //#region EXPORT

  downloadAssetInventoryExcel() {
    const filters = this.gridApiExport.getFilterModel();
    const sorting = this.gridApiExport.getColumnState().filter(col => col.sort).map(col => `${col.colId} ${col.sort}`).join(',');

    this.inventoryService.exportExcelFile(sorting, filters).subscribe({
      next: (data: Blob) => {
        // Construct a name for the downloaded file
        const fileName = `AccessoryInventories_${new Date().getTime()}.xlsx`;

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
  public async deleteAccessoryInventory(data: any): Promise<void> {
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
        const response = await this.inventoryService.deleteAccessoryInventory(data.id);
        if (response.isSucceeded) {
          this.tostr.success(response.message, 'Success!');
          // Refresh grid data
          this.reloadGridData();
        } else {
          this.tostr.error(response.message, 'Error!');
        }
      } catch (error) {
        this.tostr.error('Failed to delete location', 'Error!');
        console.error('Error deleting location:', error);
      }
    }
  }

  async importAssetInventoryAsync(): Promise<void> {
    this.isModalDismissed = false;

    if (!this.isValidateSucceeded) {
      this.tostr.error('Please validate the file first.', 'Validation Error');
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
        this.inventoryService.importAccessories(this.requestNumber).subscribe({
          next: (response) => {
            if (response.isSucceeded) {
              this.reloadGridData();
              this.tostr.success(response.message, 'Succeeded');
            } else {
              this.tostr.error(response.message, 'Error');
            }
            this.cdr.detectChanges();
          },
          error: (err) => {
            console.error('Error importing configuration:', err);
          },
        });
      }
    } catch (error) {
      this.tostr.error('File upload failed. Please try again.', 'Error');
    }
  }


  public async importAccessoriesAsync(): Promise<void> {
    this.isModalDismissed = false;
    if (!this.isValidateSucceeded) {
      this.tostr.error('Please validate the file first.', 'Validation Error');
      return;
    }
    if (!this.selectedFile) {
      this.tostr.error('Please select a file before uploading.', 'Validation Error');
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
        this.inventoryService.importAccessories(this.requestNumber).subscribe({
          next: (response) => {
            if (response.isSucceeded) {
              this.reloadGridData();
              this.tostr.success(response.message, 'Succeeded');
            } else {
              this.tostr.error(response.message, 'Error');
            }
            this.cdr.detectChanges();
          },
          error: (err) => {
            console.error('Error importing configuration:', err);
          },
        });
      } catch (error) {
        this.tostr.error('File upload failed. Please try again.', 'Error');
      }
    }
  }



  exportAllocationReport() {

    this.inventoryService.exportAllocationReport().subscribe({
      next: (data: Blob) => {
        // Construct a name for the downloaded file
        const fileName = `AllocatedAccessorySummary_${new Date().getTime()}.xlsx`;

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
}


interface AccessoryRow {
  id: number;
  accessoryId: number;
  accessories: AccessoryView[];
  brandId: number;
  modelId: number;
  models: { id: number; model: string }[]; // Array of models
  description: string;
  serialNumber: string;
  hsnCode: string;
  qty: number;
  unit: string;
  price: number;
  amount: number,
  isInvalid?: boolean;
}
