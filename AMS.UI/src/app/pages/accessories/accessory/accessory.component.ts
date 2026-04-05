import { DatePipe } from '@angular/common';
import { Component } from '@angular/core';
import { ColDef, GridApi, GridOptions, GridReadyEvent, IDatasource, IGetRowsParams, themeBalham } from 'ag-grid-community';
import { ToastrService } from 'ngx-toastr';
import { ActionButtonsComponent } from 'src/app/_metronic/partials/agGrid/action-button/action-button.component';
import { MultipleActionButtonComponent } from 'src/app/_metronic/partials/agGrid/multiple-action-button/multiple-action-button.component';
import { StatusCheckBoxComponent } from 'src/app/_metronic/partials/agGrid/status-check-box/status-check-box.component';
import { AccessoryService } from 'src/app/services/accessories/accessory.service';
import { BrandService } from 'src/app/services/brand/brand.service';
import { ModelService } from 'src/app/services/model/model.service';
import Swal from 'sweetalert2';



@Component({
  selector: 'app-accessory',
  templateUrl: './accessory.component.html',
  styleUrl: './accessory.component.scss'
})
export class AccessoryComponent {
ExportAccessory() {
throw new Error('Method not implemented.');
}
downloadAccessoryTemplate() {
throw new Error('Method not implemented.');
}

  public theme = themeBalham;
  public rowHeight = 30;
  public isModalDismissed = true;







  constructor(
    private tostr: ToastrService,
    private datePipe: DatePipe,
    private accesoryService: AccessoryService,
    private modelService: ModelService,


  ) {

  }
 


  //#region Ag-Grid Methods
  public gridApi!: GridApi;
  public defaultColDef: ColDef = {
    
    suppressSizeToFit: true, // Prevents auto-resizing
    filter: 'agTextColumnFilter', // Default filter type
    filterParams: { filterOptions: ['contains'], maxNumConditions: 1 }, // Default filter settings

  };

  public columnDefs: ColDef[] = [
    {
      field: 'id', headerName: 'Actions', 
      cellRenderer: ActionButtonsComponent,
      cellRendererParams: (params: any) => ({
        // onEditModalOpen: this.handleOpenUpdateModelModal.bind(this),
        // onAllocation: this.handleAllocateClick.bind(this),
        // onReturn: this.handleReturnClick.bind(this),
        // onBarcode: this.handleBarcodeClick.bind(this),
      }),

    },
    { field: 'code', editable: true },
    { field: 'name', editable: true },
     
    {
      field: 'isActive', headerName: 'Active', 
      cellRenderer: StatusCheckBoxComponent,
      cellRendererParams: { marginStyle: '6px', size: 'xs' }
    },
    {
  field: 'isRequestable',
  headerName: 'Requestable',
  editable: false,
  sortable: false,
  filter: false,
  cellRenderer: StatusCheckBoxComponent,
  cellRendererParams: (params: any) => ({
    marginStyle: '6px',
    size: 'xs',
    onStatusToggle: () => {
      this.changeAssetStatus(params.data.id);
    }
  })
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

  private buildDatasource(): IDatasource {
    return {
      getRows: (params: IGetRowsParams) => {
        const pageIndex = params.startRow / (params.endRow - params.startRow);
        const pageSize = params.endRow - params.startRow;
        const filters = this.gridApi.getFilterModel();
        const sorting = this.gridApi.getColumnState().filter(col => col.sort).map(col => `${col.colId} ${col.sort}`).join(',');

        this.accesoryService.fetchPaginatedAccesories(pageIndex + 1, pageSize, sorting, filters).subscribe({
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
   

  //#endregion


  downloadAccessoryInventoryExcel() {
    throw new Error('Method not implemented.');
  }
  openImport() {
    throw new Error('Method not implemented.');
  }
  downloadAssetAccessoryTemplate() {
    throw new Error('Method not implemented.');
  }
  openCreateAccessory() {
    throw new Error('Method not implemented.');
  }
  async changeAssetStatus(id: number) {
    const res = await this.accesoryService.updateAccessoryRequestableStatus(id);
    if (res.isSucceeded) {
      this.tostr.success(res.message, 'Success!');
    } else {
      this.tostr.error(res.message, 'Error!');
    }
  }
}
