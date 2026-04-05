import { DatePipe } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { ColDef, GridApi, GridOptions, GridReadyEvent, IGetRowsParams, themeBalham } from 'ag-grid-community';
import { Modal } from 'bootstrap';
import { ToastrService } from 'ngx-toastr';
import { AssetService } from 'src/app/services/assets/asset.service';
import { RegionService } from 'src/app/services/regions/region.service';
import { WarehouseService } from 'src/app/services/warehouse/warehouse.service';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-warehouse-infrastructure',

  templateUrl: './warehouse-infrastructure.component.html',
  styleUrl: './warehouse-infrastructure.component.scss'
})
export class WarehouseInfrastructureComponent implements OnInit {
  // #region Properties
  public gridApi!: GridApi;
  public rowHeight = 28;
  public theme = themeBalham;

  public isModalDismissed = true;
  // #region Constructor
  constructor(
    private cdr: ChangeDetectorRef,
    private toastr: ToastrService,
    private datePipe: DatePipe,
    private warehouseService: WarehouseService,
    private assetService: AssetService,
    private regionService: RegionService
  ) { }
  // #endregion

  ngOnInit(): void {
    this.getActiveRegions();
    this.getActiveAssets();
    //this.getActiveWarehouses();

  }
  warehouseInfraPayload = {
    id: 0,
    regionId: 0,
    warehouseId: 0,
    assetId: 0,
    quantity: 0
  };





  // #region Grid Configuration

  public defaultColDef: ColDef = {

    editable: true,
    suppressSizeToFit: true, // Prevents auto-resizing
    filter: 'agTextColumnFilter', // Default filter type
    filterParams: { filterOptions: ['contains'], maxNumConditions: 1 }, // Default filter settings

  };
  public columnDefs: ColDef[] = [
    {
      headerName: 'Actions',
      field: 'actions',
      minWidth: 120,
      maxWidth: 140,
      editable: false,
      cellRenderer: (params: any) => {
        const container = document.createElement('div');
        container.style.display = "flex";
        container.style.gap = "8px";

        const editBtn = document.createElement('a');
        editBtn.innerHTML = `<i class="bi bi-pencil-square text-primary fs-4"></i>`;
        editBtn.title = "Edit";
        editBtn.style.cursor = "pointer";

        // DIRECT CALL — best approach
        editBtn.onclick = () => this.onEdit(params.data);

        container.appendChild(editBtn);
        return container;
      }
    },

    { field: 'region', headerName: 'Region', minWidth: 120 },
    {
      field: 'Warehouse',
      headerName: 'Warehouse',
      minWidth: 200,
      editable: false,
      cellRenderer: (params: any) => {
        const wh = params.data?.warehouse ?? '';
        const code = params.data?.warehouseCode ?? '';
        return `<strong>${wh}</strong> <span style="color:#888;">(${code})</span>`;
      }
    },

    { field: 'fixSpace', headerName: 'Fix Space', minWidth: 110 },
    { field: 'warehouseClass', headerName: 'WH Class', minWidth: 100 },

    {
      field: 'assetName',
      headerName: 'Asset',
      minWidth: 150,
      filter: 'agSetColumnFilter',
      filterParams: {
        excelMode: 'windows',     // Excel style dropdown
      },
      sortable: true
    },
    { field: 'quantity', headerName: 'Qty.', minWidth: 50, maxWidth: 50, filter: false, sortable: false },
    { field: 'currentInventoryQty', headerName: 'In Stock', minWidth: 50, maxWidth: 100, filter: false, sortable: false },

    {
      field: 'createdDate',
      headerName: 'Created Date',
      minWidth: 160,
      filter: false,
      sortable: false,
      cellRenderer: (params: any) => {
        const value = params?.value;
        return value
          ? this.datePipe.transform(value, 'dd-MM-yyyy hh:mm a', 'Asia/Kolkata')
          : '';
      },
    }
  ];
  openAddModal(): void {
    this.documentModal = "Add Warehouse Infrastructure";
    this.submitText = "Save";

    this.warehouseInfraPayload = {
      id: 0,
      regionId: 0,
      warehouseId: 0,
      assetId: 0,
      quantity: 0
    };



    this.cdr.detectChanges();
    this.showModal('addProblemModal');
  }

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
          .getWarehouseInfrastructureList(pageIndex + 1, pageSize, sorting, filters)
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
  clearAllFilters() {
    this.gridApi.setFilterModel(null);   // clears all filters
    this.gridApi.onFilterChanged();      // refresh grid after clearing
  }

  documentModal = "Add Warehouse Infrastructure";
  submitText = "Add";
  exportWarehouseInfrastructure() {
    const filters = this.gridApi.getFilterModel();
    const sorting =
      this.gridApi
        .getColumnState()
        .filter(col => col.sort)
        .map(col => `${col.colId} ${col.sort}`)
        .join(',') || 'region asc';

    this.warehouseService.exportWarehouseInfrastructureExcel(sorting, filters).subscribe({
      next: (data: Blob) => {
        const fileName = `WarehouseInfrastructure_${new Date().getTime()}.xlsx`;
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

  showModal(id: string): void {
    const modalEl = document.getElementById(id);
    if (modalEl) new Modal(modalEl, { backdrop: true }).show();
  }

  closeModal(id: string): void {
    const modalEl = document.getElementById(id);
    if (modalEl) {
      const modal = Modal.getInstance(modalEl) || new Modal(modalEl);
      modal.hide();
    }
  }
  async onEdit(data: any): Promise<void> {
    this.documentModal = "Update Warehouse Infrastructure";
    this.submitText = "Update";
    this.showModal('addProblemModal');
    this.warehouseInfraPayload = {
      id: data.id,
      regionId: 0,
      warehouseId: 0,
      assetId: 0,
      quantity: 0
    };

    // Step 1 - Set Region
    this.warehouseInfraPayload.id = data.id;
    this.warehouseInfraPayload.regionId = data.regionId;

    // Step 2 - Load Warehouses by Region
    await this.getActiveWarehousesByRegion(data.regionId);

    // Step 3 - Wait for Angular to render the dropdown

    this.warehouseInfraPayload.warehouseId = data.warehouseId;


    // Step 4 - Set other fields
    this.warehouseInfraPayload.assetId = data.assetMasterId;
    this.warehouseInfraPayload.quantity = data.quantity;

    console.log('Edit', data);
  }



  async saveWarehouseInfrastructure() {

    console.log(this.warehouseInfraPayload);
    // ✅ VALIDATION — Toastr

    if (!this.warehouseInfraPayload.regionId || this.warehouseInfraPayload.regionId === 0) {
      this.toastr.error('Please select a region', 'Validation!');
      return;
    }

    if (!this.warehouseInfraPayload.warehouseId || this.warehouseInfraPayload.warehouseId === 0) {
      this.toastr.error('Please select a warehouse', 'Validation!');
      return;
    }

    if (!this.warehouseInfraPayload.assetId || this.warehouseInfraPayload.assetId === 0) {
      this.toastr.error('Please select an asset', 'Validation!');
      return;
    }

    if (!this.warehouseInfraPayload.quantity || this.warehouseInfraPayload.quantity <= 0) {
      this.toastr.error('Please enter a valid quantity greater than 0', 'Validation!');
      return;
    }

    // 🔥 Swal Confirmation Before Save
    const result = await Swal.fire({
      title: 'Are you sure?',
      html: `
      <div style="font-size:14px; line-height:1.6; text-align:left;">
        Do you want to 
        <b style="color:#0d6efd;">${this.submitText}</b>
        this Warehouse Infrastructure record?
      </div>
    `,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes',
      cancelButtonText: 'Cancel',
    });

    // ❌ Cancel Pressed → Stop
    if (!result.isConfirmed) return;

    // ✔ Proceed to API call
    const response = await this.warehouseService.createOrUpdateWarehouseInfrastructure(this.warehouseInfraPayload);

    if (response.isSucceeded) {
      await Swal.fire({
        title: 'Success!',
        text: response.message,
        icon: 'success',
        confirmButtonText: 'OK'
      });
      this.closeModal('addProblemModal');
      // Reset form
      this.warehouseInfraPayload = {
        id: 0,
        regionId: 0,
        warehouseId: 0,
        assetId: 0,
        quantity: 0
      };

      this.reloadGridData();
    }

  }



  onRegionChange(event: Event): void {
    const selectedRegionId = Number((event.target as HTMLSelectElement).value);
    this.getActiveWarehousesByRegion(selectedRegionId);
  }
  warehouses: any[] = [];

  async getActiveWarehousesByRegion(regionId: number): Promise<void> {
    return new Promise((resolve, reject) => {
      this.warehouseService.fatchActiveWarehousesByRegion(regionId).subscribe({
        next: (response) => {
          this.warehouses = response.data;
          this.cdr.detectChanges();
          resolve(); // IMPORTANT
        },
        error: (err) => {
          console.error('Error fetching warehouses:', err);
          reject(err);
        }
      });
    });
  }

  assets: any[] = [];
  private getActiveAssets(): void {
    this.assets = [];
    this.assetService.fatchAssets().subscribe({
      next: (response) => {
        console.log(response);
        this.assets = response.data;
        this.cdr.detectChanges();
      },
      error: (err) => console.error('Error fetching warehouses:', err),
    });
  }


  regions: any[] = [];
  private getActiveRegions(): void {
    this.regions = [];
    this.regionService.getActivatedRegions().subscribe({
      next: (response) => {
        console.log(response);
        this.regions = response.data;
        this.cdr.detectChanges();
      },
      error: (err) => console.error('Error fetching warehouses:', err),
    });
  }
}
