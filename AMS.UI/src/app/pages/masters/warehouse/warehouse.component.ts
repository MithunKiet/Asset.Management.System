// #region Imports
import {
  ChangeDetectorRef,
  Component,
  ViewChild,
} from '@angular/core';
 
import {
  ColDef, GridApi, GridOptions, GridReadyEvent, IGetRowsParams,
  themeBalham
} from 'ag-grid-community';
import { DatePipe } from '@angular/common';
import { ToastrService } from 'ngx-toastr';
import Swal from 'sweetalert2';

import { WarehouseService } from 'src/app/services/warehouse/warehouse.service';
import { RegionService } from 'src/app/services/regions/region.service';

import { Region } from 'src/app/models/dto/region/region';
import { WarehousePayload } from 'src/app/models/dto/warehouse/warehouse-payload.dto';

import { ModalComponent, ModalConfig } from 'src/app/_metronic/partials';
import { StatusCheckBoxComponent } from 'src/app/_metronic/partials/agGrid/status-check-box/status-check-box.component';
import { MultipleActionButtonComponent } from 'src/app/_metronic/partials/agGrid/multiple-action-button/multiple-action-button.component';
import { ColumnVisibility } from 'src/app/services/_utilities/column-visibility.utility';
// #endregion

// #region Component
@Component({
  selector: 'app-warehouse',
  templateUrl: './warehouse.component.html',
  styleUrls: ['./warehouse.component.scss'],
})
export class WarehouseComponent {
  
  // #region Properties
  public gridApi!: GridApi;
  public rowHeight = 30;
  public theme = themeBalham;

  public regions: Region[] = [];
  public warehousePayload = new WarehousePayload();
  public isModalDismissed = true;

  @ViewChild('warehouseModal') private warehouseModal?: ModalComponent;
  // #endregion

  // #region Constructor
  constructor(
    private cdr: ChangeDetectorRef,
    private toastr: ToastrService,
    private datePipe: DatePipe,
    private warehouseService: WarehouseService,
    private regionService: RegionService,
  ) {}
  // #endregion

  // #region Lifecycle
  async ngOnInit(): Promise<void> {
    await this.loadRegions();
  }
  // #endregion

  // #region Grid Configuration
   
  public defaultColDef: ColDef = {
    
    editable: true,
    suppressSizeToFit: true, // Prevents auto-resizing
    filter: 'agTextColumnFilter', // Default filter type
    filterParams: { filterOptions: ['contains'], maxNumConditions: 1 }, // Default filter settings

  };
  public columnDefs: ColDef[] = [
      {
      
      field: 'id', headerName: 'Actions',
      cellRenderer: MultipleActionButtonComponent,
      cellRendererParams: (params: any) => ({
       
        onEditModalOpen: this.handleOpenUpdateModelModal.bind(this),
        onItemDelete: this.handleDeleteClick.bind(this),
      }),
      pinned: 'left',
      filter: false,
      hide: ColumnVisibility.shouldHideActionsColumn(),

    },
    { field: 'region', headerName: 'Region'}, 
    { field: 'code', headerName: 'Code' },
    { field: 'name', headerName: 'Name' },
    { field: 'plantCode', headerName: 'Plant Code' },
    { field: 'fixSpace', headerName: 'Fix Space' },
    { field: 'class', headerName: 'WH Class' },
    {
      field: 'isActive',
      headerName: 'Status',
      cellRenderer: StatusCheckBoxComponent,
      cellRendererParams: (params: any) => ({
        onStatusToggle: this.handleUpdateModelStatus.bind(this),
        marginStyle: '6px',
        size: 'xs',
      }),
      editable: false
    },
    {
      field: 'createdDate',
      headerName: 'Created Date',
      filter: false,
      sortable: false,
      cellRenderer: (params: any) => {
        const value = params?.value;
        return value
          ? this.datePipe.transform(value, 'dd-MM-yyyy hh:mm a', 'Asia/Kolkata')
          : '';
      },
    },
  ];

  public gridOptions: GridOptions = {
    rowModelType: 'infinite',
    pagination: true,
    paginationPageSize: 50,
    paginationPageSizeSelector: [50, 100, 150, 200, 250],
    cacheBlockSize: 50,
    maxBlocksInCache: 50,
    headerHeight: 30,
    groupHeaderHeight: 40,
  };

  public onGridReady(params: GridReadyEvent): void {
    this.gridApi = params.api;
    this.gridApi.setGridOption('datasource', this.buildDatasource());
  }
  // #endregion

  // #region Datasource
  private buildDatasource(): any {
    return {
      getRows: (params: IGetRowsParams) => {
        const pageIndex = params.startRow / (params.endRow - params.startRow);
        const pageSize = params.endRow - params.startRow;
        const filters = this.gridApi.getFilterModel();
        const sorting = this.gridApi
          .getColumnState()
          .filter(col => col.sort)
          .map(col => `${col.colId} ${col.sort}`)
          .join(',') || 'region asc';

        this.warehouseService
          .getWarehouseRecordsByPage(pageIndex + 1, pageSize, sorting, filters)
          .subscribe({
            next: response => {
              const totalItems = response.headers?.get('pagination')
                ? JSON.parse(response.headers.get('pagination')).totalItems
                : 0;
              params.successCallback(response.body, totalItems);
            },
            error: () => {
              this.toastr.error('Failed to fetch warehouse records');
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
  // #endregion

  // #region Modal Config
  public warehouseModalConfig: ModalConfig = {
    modalTitle: 'New Warehouse',
    dismissButtonLabel: 'Add',
    closeButtonLabel: 'Cancel',
    size: 'lg',
    shouldDismiss: async () => {
      await this.createOrUpdateWarehouse();
      return this.isModalDismissed;
    },
  };

  async openWarehouseCreationModal() {
    this.warehousePayload = new WarehousePayload();
    if (this.warehouseModal) {
      this.warehouseModal.modalConfig.modalTitle = 'New Warehouse';
      this.warehouseModal.modalConfig.dismissButtonLabel = 'Add';
      await this.warehouseModal.open();
    }
  }
  // #endregion

  // #region Master Data Loaders
  async loadRegions(): Promise<void> {
    
    this.regionService.getRegions().subscribe({
      next: response => {
        this.regions = response.data;
        this.cdr.detectChanges();
      },
      error: err => {
        console.error('Error fetching regions:', err);
      },
    });
  }
  // #endregion

  // #region CRUD Operations
  public async handleOpenUpdateModelModal(data: any): Promise<void> {
    
    this.warehousePayload = { ...data };
    console.log(this.warehousePayload);
    if (this.warehouseModal) {
      this.warehouseModal.modalConfig.modalTitle = 'Update Warehouse';
      this.warehouseModal.modalConfig.dismissButtonLabel = 'Update';
      await this.warehouseModal.open();
    }
  }

  async createOrUpdateWarehouse(): Promise<void> {
    this.isModalDismissed = false;
    try {
      const response = await this.warehouseService.createOrUpdateWarehouse(
        this.warehousePayload
      );
      this.isModalDismissed = response.isSucceeded;
      if (response.isSucceeded) {
        this.toastr.success(response.message, 'Success!');
        this.warehousePayload = new WarehousePayload();
        this.reloadGridData();
      } else {
        this.toastr.error(response.message, 'Error!');
      }
    } catch (error: any) {
      const errorMessages = error?.error?.errors
        ? Object.values(error.error.errors).flat().join('\n')
        : 'An unexpected error occurred.';
      this.toastr.error(errorMessages, 'Error!');
    }
  }

  public async handleUpdateModelStatus(id: number): Promise<void> {
    const result = await Swal.fire({
      title: 'Confirm Status Change',
      text: 'Are you sure you want to change the model status? This action may affect its availability.',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes',
      cancelButtonText: 'No',
    });
    if (result.isConfirmed) {
      try {
        const response = await this.warehouseService.updateStatus(id);
        if (response.isSucceeded) {
          this.toastr.success('Model status updated successfully!');
        } else {
          this.toastr.error(response.message, 'Error!');
        }
      } catch (error) {
        this.toastr.error('Failed to update model status');
        console.error('Error updating model status:', error);
      }
    }
  }

  public async handleDeleteClick(data: any): Promise<void> {
    const result = await Swal.fire({
      title: 'Confirm Deletion',
      text: 'This action will permanently delete the item. Are you sure?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes',
      cancelButtonText: 'No',
    });
    if (result.isConfirmed) {
      const response = await this.warehouseService.delete(data.id);
      if (response.isSucceeded) {
        this.toastr.success(response.message);
        this.reloadGridData();
      } else {
        this.toastr.error(response.message);
      }
    }
  }
  // #endregion

  // #region Export
  exportWarehouse() {
    const filters = this.gridApi.getFilterModel();
    const sorting =
      this.gridApi
        .getColumnState()
        .filter(col => col.sort)
        .map(col => `${col.colId} ${col.sort}`)
        .join(',') || 'region asc';

    this.warehouseService.exportExcelFile(sorting, filters).subscribe({
      next: (data: Blob) => {
        const fileName = `Warehouse_${new Date().getTime()}.xlsx`;
        const blobUrl = URL.createObjectURL(data);
        const link = document.createElement('a');
        link.href = blobUrl;
        link.download = fileName;
        link.click();
        URL.revokeObjectURL(blobUrl);
      },
      error: error => {
        console.error('Error downloading Excel file:', error);
      },
    });
  }
  // #endregion
}
// #endregion
