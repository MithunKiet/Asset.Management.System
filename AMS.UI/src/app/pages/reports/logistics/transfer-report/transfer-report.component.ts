import { DatePipe } from '@angular/common';

import { ChangeDetectorRef, Component, HostListener, ViewEncapsulation } from '@angular/core';
import {
  AllCommunityModule, ColDef,
  GridApi, GridOptions, GridReadyEvent,
  ICellRendererParams,
  IDatasource, IGetRowsParams, ModuleRegistry, RowSelectionModule, themeBalham
} from 'ag-grid-community';
import { Modal } from 'bootstrap';
import { ToastrService } from 'ngx-toastr';
import { firstValueFrom } from 'rxjs';
import { ColorUtility } from 'src/app/services/_utilities/color-utility';
import { TransferReportService } from 'src/app/services/reports/logistics/transfer-report.service';

ModuleRegistry.registerModules([RowSelectionModule, AllCommunityModule]);

@Component({
  selector: 'app-transfer-report',
  templateUrl: './transfer-report.component.html',
  styleUrl: './transfer-report.component.scss'
})
export class TransferReportComponent {

  constructor(
    private datePipe: DatePipe,
    private transferReportService: TransferReportService,
    private transferService: TransferReportService,
    private cdr: ChangeDetectorRef,
    private toastr: ToastrService,
  ) { }

  selectedRequestNumber: string = '';
  documents: any[] = [];
  installments: any[] = [];
  previewImageUrl: string = '';

  // 🔹 UI Behavior
  public theme = themeBalham;
  public rowHeight = 30;
  public gridHeight = '480px';
  public selectedDate: Date = new Date();
  public isDisposedOnly: boolean = false;

  // 🔹 Validation Flags
  public oasCodeValid = true;
  public updateSapAdminCode = false;
  public isValidateSucceeded = false;
  public showInvalidMastserBtn = false;
  public gridApi!: GridApi;

  public defaultColDef: ColDef = {
    editable: true,
    width: 120,
    suppressSizeToFit: true,
    filter: 'agTextColumnFilter',
    filterParams: { filterOptions: ['contains'], maxNumConditions: 1 }
  };

  public columnDefs: ColDef[] = [
    { field: 'requestNumber', headerName: 'Request Number', minWidth: 150, pinned: 'left' },
    {
      field: 'requestDate',
      headerName: 'Request Date',
      filter: 'agDateColumnFilter',
      filterParams: {
        comparator: (filterLocalDateAtMidnight: Date, cellValue: string) => {
          if (!cellValue) return -1;
          const cellDate = new Date(cellValue);
          if (cellDate < filterLocalDateAtMidnight) return -1;
          if (cellDate > filterLocalDateAtMidnight) return 1;
          return 0;
        },
        filterOptions: ['equals'], maxNumConditions: 1
      },
      cellRenderer: (p: ICellRendererParams) =>
        this.datePipe.transform(p.value, 'dd-MM-yyyy') || ''
    },


    { field: 'headerStatus', headerName: 'Header Status', minWidth: 150 },
    { field: 'asset', headerName: 'Asset', minWidth: 140 },
    { field: 'brand', headerName: 'Brand', minWidth: 150 },
    { field: 'model', headerName: 'Model', minWidth: 150 },
    { field: 'adminAssetCode', headerName: 'AdminAssetCode', minWidth: 150 },
    { field: 'departmentAssetCode', headerName: 'Department Asset Code', minWidth: 160 },
    { field: 'serialNumber', headerName: 'Serial Number', minWidth: 150 },
    { field: 'sapeCode', headerName: 'SAP Code', minWidth: 200 },
    { field: 'fromWarehouseName', headerName: 'From Warehouse', minWidth: 200 },
    { field: 'fromWarehousePlantCode', headerName: 'From Warehouse Plant Code', minWidth: 200 },
    { field: 'toWarehouseName', headerName: 'To Warehouse', minWidth: 150 },
    { field: 'toWarehousePlantCode', headerName: 'To Warehouse Plant Code', minWidth: 160 },
    { field: 'approverName', headerName: 'Approver', minWidth: 150 },
    {
      field: 'approvalDate',
      headerName: 'Approval Date',
      filter: 'agDateColumnFilter',
      filterParams: {
        comparator: (filterLocalDateAtMidnight: Date, cellValue: string) => {
          if (!cellValue) return -1;
          const cellDate = new Date(cellValue);
          if (cellDate < filterLocalDateAtMidnight) return -1;
          if (cellDate > filterLocalDateAtMidnight) return 1;
          return 0;
        },
        filterOptions: ['equals'], maxNumConditions: 1
      },
      cellRenderer: (p: ICellRendererParams) =>
        this.datePipe.transform(p.value, 'dd-MM-yyyy') || ''
    },
    { field: 'lrNumber', headerName: 'LR Number', minWidth: 150 },
    {
      field: 'lrDate',
      headerName: 'LR Date',
      filter: 'agDateColumnFilter',
      filterParams: {
        comparator: (filterLocalDateAtMidnight: Date, cellValue: string) => {
          if (!cellValue) return -1;
          const cellDate = new Date(cellValue);
          if (cellDate < filterLocalDateAtMidnight) return -1;
          if (cellDate > filterLocalDateAtMidnight) return 1;
          return 0;
        },
        filterOptions: ['equals'], maxNumConditions: 1
      },
      cellRenderer: (p: ICellRendererParams) =>
        this.datePipe.transform(p.value, 'dd-MM-yyyy') || ''
    },
    { field: 'invoiceOrChallanNo', headerName: 'Invoice/Challan No', minWidth: 170 },
    {
      headerName: 'Document',
      field: 'documentPath',
      minWidth: 200,
      cellRenderer: (params: ICellRendererParams) => {
        const path = params.data?.documentPath;

        if (!path) {
          return `<span class="text-muted">No Document</span>`;
        }

        return `
          <a href="${path}" target="_blank" class="text-primary text-decoration-underline">
            View Document
          </a>
        `;
      }
    },


    {
      field: 'acceptanceDate',
      headerName: 'Acceptance Date',
      filter: 'agDateColumnFilter',
      filterParams: {
        comparator: (filterLocalDateAtMidnight: Date, cellValue: string) => {
          if (!cellValue) return -1;
          const cellDate = new Date(cellValue);
          if (cellDate < filterLocalDateAtMidnight) return -1;
          if (cellDate > filterLocalDateAtMidnight) return 1;
          return 0;
        },
        filterOptions: ['equals'], maxNumConditions: 1
      },
      cellRenderer: (p: ICellRendererParams) =>
        this.datePipe.transform(p.value, 'dd-MM-yyyy') || ''
    },

    { field: 'requesterName', headerName: 'Requester', minWidth: 150 },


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
  // #region Grid Initialization

  public onGridReady(params: GridReadyEvent): void {
    this.gridApi = params.api;
    this.gridApi.setGridOption('datasource', this.buildDatasource());
  }
  // #endregion

  reloadGrid(): void {
    if (this.gridApi) {
      this.gridApi.setGridOption('datasource', this.buildDatasource());
    }
  }
  // #region Grid Helpers

  private reloadGridData(): void {
    if (this.gridApi) {
      this.gridApi.setGridOption('datasource', this.buildDatasource());
    }
  }

  @HostListener('window:resize')
  onResize() {
    this.setGridHeight();
  }

  setGridHeight() {
    const screenHeight = window.screen.height;
    const dynamicHeight = Math.floor(screenHeight * 0.7) - 60;
    this.gridHeight = `${dynamicHeight}px`;
  }

  clearAllFilters() {
    this.gridApi.setFilterModel(null);
    this.gridApi.onFilterChanged();
  }
  // #endregion




  private buildDatasource(): IDatasource {
    return {
      getRows: (params: IGetRowsParams) => {
        const pageIndex = params.startRow / (params.endRow - params.startRow);
        const pageSize = params.endRow - params.startRow;

        const filters = this.gridApi.getFilterModel();
        const sorting = this.gridApi
          .getColumnState()
          .filter(col => col.sort)
          .map(col => `${col.colId} ${col.sort}`)
          .join(',');

        this.transferReportService
          .fetchPaginatedTransferReport(pageIndex + 1, pageSize, sorting, filters)
          .subscribe({
            next: response => {
              const totalItems = response.headers?.get('pagination')
                ? JSON.parse(response.headers.get('pagination')).totalItems
                : 0;

              params.successCallback(response.body, totalItems);
            },
            error: () => params.failCallback()
          });
      },
    };
  }

  // #endregion
  downloadTransferReport() {
    const filters = this.gridApi.getFilterModel();
    const sorting =
      this.gridApi
        .getColumnState()
        .filter(col => col.sort)
        .map(col => `${col.colId} ${col.sort}`)
        .join(',') || 'Id asc';

    this.transferReportService.exportTransferReportExcelFile(sorting, filters)
      .subscribe({
        next: (data: Blob) => {
          const fileName = `TransferReport_${new Date().getTime()}.xlsx`;
          const blobUrl = URL.createObjectURL(data);

          const link = document.createElement('a');
          link.href = blobUrl;
          link.download = fileName;
          link.click();

          URL.revokeObjectURL(blobUrl);
        },
        error: err => console.error('Error downloading Excel file:', err),
      });
  }
  // #endregion
}
