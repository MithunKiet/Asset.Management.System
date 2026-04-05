import { ChangeDetectorRef, Component, HostListener, ViewChild } from '@angular/core';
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
} from 'ag-grid-community';
import { StatusCheckBoxComponent } from 'src/app/_metronic/partials/agGrid/status-check-box/status-check-box.component';
import { ActionButtonsComponent } from 'src/app/_metronic/partials/agGrid/action-button/action-button.component';
import Swal from 'sweetalert2';
import { ToastrService } from 'ngx-toastr';
import { DatePipe } from '@angular/common';
import { ModelService } from 'src/app/services/model/model.service';
import { ModelRequestDto } from 'src/app/models/dto/model/modelRequestDto';
import { IAsset } from 'src/app/models/dto/assets/asset';
import { Brand } from 'src/app/models/dto/brands/brand';
import { ModalComponent, ModalConfig } from 'src/app/_metronic/partials';
import { AssetService } from 'src/app/services/assets/asset.service';
import { BrandService } from 'src/app/services/brand/brand.service';
import { IAssetBrand } from 'src/app/models/dto/brands/IAssetBrand';
import { AssetBrandRequestDto } from 'src/app/models/dto/brands/AssetBrandRequestDto';
import { MappingService } from 'src/app/services/mapping/mapping.service';
import { IModel } from 'src/app/models/dto/model/model';
ModuleRegistry.registerModules([RowSelectionModule, AllCommunityModule]);

@Component({
  selector: 'app-model',
  templateUrl: './model.component.html',
  styleUrl: './model.component.scss',
})
export class ModelComponent {
  public modelFormData: ModelRequestDto = new ModelRequestDto();
  public assetBrandRequest: AssetBrandRequestDto = new AssetBrandRequestDto();
  public isModalDismissed = true;

  assets: IAsset[] = [];
  brands: IAssetBrand[] = [];



  activeBrands: Brand[] = [];
  activeAssets: IAssetBrand[] = [];


  brandforMapping: Brand[] = [];
   public gridHeight: string = '480px';

  public gridApi!: GridApi;
  public columnDefs: ColDef[] = [
    { field: 'id', headerName: 'Actions', cellRenderer: ActionButtonsComponent, cellRendererParams: () => ({ onEditModalOpen: this.handleOpenUpdateModelModal.bind(this), onItemDelete: this.handleDeleteModel.bind(this) }) },
    { field: 'assetName', filter: 'agTextColumnFilter', filterParams: { filterOptions: ['contains'], maxNumConditions: 1 } },
    { field: 'brandName', headerName:'Make', filter: 'agTextColumnFilter', filterParams: { filterOptions: ['contains'], maxNumConditions: 1 } },
    { field: 'model', filter: 'agTextColumnFilter', minWidth: 300, editable: true, filterParams: { filterOptions: ['contains'], maxNumConditions: 1 } },
    
    {
      field: 'isActive', headerName: 'Status',
      cellRenderer: StatusCheckBoxComponent,
      minWidth: 10,
      cellRendererParams: (params: any) => ({
        onStatusToggle: this.handleUpdateModelStatus.bind(this)
      })
    },
    { field: 'createdDate', headerName: 'Created Date', cellRenderer: (params: any) => this.datePipe.transform(params.value, 'dd-MM-yyyy') },
  ];

  public defaultColDef: ColDef = { flex: 1, minWidth: 100, filter: false };
  public gridOptions: GridOptions = { rowModelType: 'infinite', pagination: true, paginationPageSize: 20, paginationPageSizeSelector: [10, 20, 50, 100], cacheBlockSize: 10, maxBlocksInCache: 5 };

  @ViewChild('modalCreateModel') private modalCreateModel?: ModalComponent;
  @ViewChild('modalMapAssetBrand') private modalMapAssetBrand?: ModalComponent;

  constructor(
    private tostr: ToastrService,
    private modelService: ModelService,
    private datePipe: DatePipe,
    private _assetService: AssetService,
    private _mappingService: MappingService,
    private _brandService: BrandService,
    private cdr: ChangeDetectorRef
  ) { }

  async ngOnInit(): Promise<void> {
    this.setGridHeight();
    await this.loadAsset();
    await this.loadActiveBrand();
    await this.loadBrandForMapping();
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

        this.modelService.fetchPaginatedModels(pageIndex + 1, pageSize, sorting, filters).subscribe({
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

  // Properties
  public createModelModalConfig: ModalConfig = {
    modalTitle: 'Create Model',
    dismissButtonLabel: 'Add Model',
    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      await this.addModel();
      return this.isModalDismissed;
    },
  };

  public createMapAssetBrandModalConfig: ModalConfig = {
    modalTitle: 'Map Asset Brand',
    dismissButtonLabel: 'Map',
    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      await this.assetBrandMapping();
      return this.isModalDismissed;
    },
  };



  // Lifecycle Methods
  async loadAsset(): Promise<void> {
    this._assetService.fetchAssetsByUserContext().subscribe({
      next: (response) => {
        this.assets = response.data;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching assets:', err);
      },
    });
  }
  async loadActiveBrand() {
    this.activeBrands = this.activeBrands.filter(brand => false); // Removes all brands
    this._brandService.fetchActiveBrands().subscribe({
      next: (response) => {
        this.activeBrands = response.data;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching brands:', err);
      },
    });
  }

  async loadAssetByBrand(brandId: number) {
    this.activeAssets = [];
    this._assetService.fetchAsssetByBrands(brandId).subscribe({
      next: (response) => {
        this.activeAssets = response.data;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching brands:', err);
      },
    });
  }

  loadBrandForMapping() {
    this._brandService.fetchBrands().subscribe({
      next: (response) => {
        this.brandforMapping = response.data;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching brands:', err);
      },
    });
  }


  onBrandChange(event: Event) {
    const selectedValue = (event.target as HTMLSelectElement).value;
    console.log('Selected Asset ID:', selectedValue);
    this.loadAssetByBrand(parseInt(selectedValue));
  }

  public async openCreateModelModal(): Promise<void> {
    this.activeAssets = [];
    this.modelFormData = new ModelRequestDto();
    if (this.modalCreateModel) {
      this.modalCreateModel.modalConfig.dismissButtonLabel = 'Add';
      await this.modalCreateModel.open();

    } else {
      console.error('Create model modal is not available.');
    }
  }



  async openMapAssetBrandModal() {
    this.assetBrandRequest = this.assetBrandRequest || new AssetBrandRequestDto();
    this.assetBrandRequest.assetId = this.modelFormData?.assetId ?? 0;
    this.assetBrandRequest.brandId = this.modelFormData?.brandId ?? 0;
    if (this.modalMapAssetBrand) {
      await this.modalMapAssetBrand.open();
    } else {
      console.error('Map Asset Brand modal is not available.');
    }
  }

  // Business Logic Methods
  async assetBrandMapping(): Promise<void> {
    this.isModalDismissed = false;
    console.log('Selected Asset ID:', this.modelFormData?.assetId);
    if (!this.assetBrandRequest?.brandId) {
      this.tostr.error('Select Brand', 'Validation Error');
      return;
    }
    if (!this.assetBrandRequest?.assetId) {
      this.tostr.error('Select Asset', 'Validation Error');
      return;
    }
    const response = await this._mappingService.assetBrandMapping(this.assetBrandRequest);
    this.isModalDismissed = !!response?.isSucceeded;
    if (response?.isSucceeded) {
      this.tostr.success(response.message, 'Success!');
      this.loadAssetByBrand(this.modelFormData.brandId);
      this.assetBrandRequest = { ...new AssetBrandRequestDto() };
    } else {
      this.tostr.error(response?.message, 'Error!');
    }
  }

  async addModel() {
    this.isModalDismissed = false;
    if (!this.modelFormData?.brandId) {
      this.tostr.error('Brand is required', 'Validation Error');
      return false;
    }
    if (!this.modelFormData?.assetId) {
      this.tostr.error('Asset is required', 'Validation Error');
      return false;
    }
    const response = await this.modelService.addModel(this.modelFormData);
    this.isModalDismissed = response.isSucceeded;
    if (response.isSucceeded) {
      this.tostr.success(response.message, 'Success!');
      this.modelFormData = new ModelRequestDto();
      this.reloadGridData();
    } else {
      this.tostr.error(response.message, 'Error!');
    }
  }

  public async handleOpenUpdateModelModal(model: IModel): Promise<void> {
    console.log('Opening update modal for model:', model);
    this.loadAssetByBrand(model.brandId);
    this.modelFormData = { ...model };
    console.log('Model Form Data:', this.modalCreateModel);
    if (this.modalCreateModel) {
      this.modalCreateModel.modalConfig.modalTitle = 'Update';
      this.modalCreateModel.modalConfig.dismissButtonLabel = 'Update';
      await this.modalCreateModel.open();
    } else {
      console.error('Update modal is not available.');
    }
  }

  public async handleUpdateModelStatus(modelId: number): Promise<void> {
    try {
      const response = await this.modelService.updateStatus(modelId);
      if (response.isSucceeded) {
        this.tostr.success('Model status updated successfully!');
      } else {
        this.tostr.error(response.message, 'Error!');
      }
    } catch (error) {
      this.tostr.error('Failed to update model status');
      console.error('Error updating model status:', error);
    }
  }

  public async handleDeleteModel(model: IModel): Promise<void> {
    const result = await Swal.fire({
      title: 'Confirm Deletion',
      text: 'This action will permanently delete the item. Are you sure?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes',
      cancelButtonText: 'No',
    });
    if (result.isConfirmed) {
      const response = await this.modelService.delete(model.id);
      if (response.isSucceeded) {
        this.tostr.success(response.message);
        this.reloadGridData();
      } else {
        this.tostr.error(response.message);
      }
    }
  }

  downloadBModelsExcel() {
    this.modelService.exportExcelFile().subscribe({
      next: (data: Blob) => {
        // Construct a name for the downloaded file
        const fileName = `Model_${new Date().getTime()}.xlsx`;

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
