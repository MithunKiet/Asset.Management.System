import { DatePipe } from '@angular/common';
import { Component } from '@angular/core';
import { ColDef, GridApi, GridOptions, GridReadyEvent, IDatasource, IGetRowsParams, themeBalham } from 'ag-grid-community';
import { ToastrService } from 'ngx-toastr';
import { TransactionService } from 'src/app/services/transaction/transaction.service';

@Component({
  selector: 'app-accessories-allocation-details',
  templateUrl: './accessories-allocation-details.component.html',
  styleUrl: './accessories-allocation-details.component.scss'
})
export class AccessoriesAllocationDetailsComponent {

  fromDate: Date | null = null;
  toDate: Date | null = null;

  constructor(
    private datePipe: DatePipe,
    private transactionService: TransactionService,
    private toastr: ToastrService,
  ) { }

  ngOnInit(): void {
    this.initializeDateFilters();
  }

  private initializeDateFilters(): void {
    const today = new Date();
    const lastMonth = new Date();
    lastMonth.setMonth(today.getMonth() - 1);
    this.fromDate = lastMonth;
    this.toDate = today;
  }

  // #region Grid Configuration

  public theme = themeBalham;
  public rowHeight = 30;
  public gridHeight: string = '550px';
  public gridApi!: GridApi;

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

  public defaultColDef: ColDef = {
    editable: true,
    width: 120,
    suppressSizeToFit: true,
    floatingFilter: true,
    filter: 'agTextColumnFilter',
    filterParams: {
      filterOptions: ['contains', 'equals'],
      maxNumConditions: 1
    }
  };

  public columnDefs: ColDef[] = [



    { headerName: 'Accessory', field: 'accessoryName', sortable: true, filter: true, pinned: 'left' },
    { headerName: 'Brand', field: 'brandName', sortable: true, filter: true, pinned: 'left' },
    { headerName: 'Serial Number', field: 'serialNumber', sortable: true, filter: true, pinned: 'left' },
    { headerName: 'Qty.', field: 'quantity', sortable: true, filter: false, pinned: 'left', width: 50, },
    {
      field: 'transactionTimestamp',
      filter: false,
      headerName: 'Allocated Date',
      cellRenderer: (params: any) => this.datePipe.transform(params.value, 'dd-MM-yyyy'),
      pinned: 'left'
    },
    { headerName: 'Transaction Type', field: 'transactionType', sortable: true, filter: true },


    { headerName: 'Employee Name', field: 'fullName', sortable: true, filter: true },
    { headerName: 'Workday ID', field: 'workdayId', sortable: true, filter: true },
    { headerName: 'Employee Code', field: 'employeeCode', sortable: true, filter: true },
    { headerName: 'Official Email', field: 'officialEmail', sortable: true, filter: true },
    { headerName: 'Contact Number', field: 'personalPhoneNumber', sortable: true, filter: true },

    { headerName: 'Department', field: 'departmentName', sortable: true, filter: true },
    { headerName: 'Branch', field: 'branchName', sortable: true, filter: true },
    { headerName: 'Location', field: 'locationName', sortable: true, filter: true },
    { headerName: 'Remarks', field: 'remarks', sortable: true, filter: true },

    {
      field: 'createdDate',
      filter: false,
      headerName: 'Created Date',
      cellRenderer: (params: any) => this.datePipe.transform(params.value, 'dd-MM-yyyy')
    }

  ];

  onGridReady(params: GridReadyEvent): void {
    this.gridApi = params.api;
    this.gridApi.setGridOption('context', { componentParent: this });
    this.gridApi.setGridOption('datasource', this.buildDatasource());
  }

  private buildDatasource(): IDatasource {
    return {
      getRows: (params: IGetRowsParams) => {
        const pageIndex = params.startRow / (params.endRow - params.startRow);
        const pageSize = params.endRow - params.startRow;

        const filters = this.gridApi.getFilterModel();
        const sorting = this.gridApi
          .getColumnState()
          .filter(c => c.sort)
          .map(c => `${c.colId} ${c.sort}`)
          .join(',');

        const fromDateStr = this.fromDate ? this.datePipe.transform(this.fromDate, 'yyyy-MM-dd') : null;
        const toDateStr = this.toDate ? this.datePipe.transform(this.toDate, 'yyyy-MM-dd') : null;

        this.transactionService
          .getPagedAccessoryTransactions(pageIndex + 1, pageSize, sorting, filters, fromDateStr ?? undefined, toDateStr ?? undefined)
          .subscribe({
            next: res => {
              const totalItems = res.headers?.get('pagination')
                ? JSON.parse(res.headers.get('pagination')).totalItems
                : 0;
              params.successCallback(res.body, totalItems);
            },
            error: () => {
              this.toastr.error('Failed to fetch models');
              params.failCallback();
            }
          });
      }
    };
  }
  applyDateFilter(): void {
    this.gridApi.setGridOption('datasource', this.buildDatasource());
  }

  resetDateFilter(): void {
    this.initializeDateFilters();
    this.gridApi.setFilterModel(null);
    this.gridApi.setGridOption('datasource', this.buildDatasource());
  }


  downloadExcel(): void {
    const filters = this.gridApi.getFilterModel();
    const sorting = this.gridApi
      .getColumnState()
      .filter(c => c.sort)
      .map(c => `${c.colId} ${c.sort}`)
      .join(',');

    const fromDateStr = this.fromDate ? this.datePipe.transform(this.fromDate, 'yyyy-MM-dd') : undefined;
    const toDateStr = this.toDate ? this.datePipe.transform(this.toDate, 'yyyy-MM-dd') : undefined;

    this.transactionService
      .exportAccessoryTransactionsExcel(sorting, filters, fromDateStr ?? undefined, toDateStr ?? undefined)
      .subscribe({
        next: (data: Blob) => {
          const fileName = `AccessoryAllocationDetails_${new Date().getTime()}.xlsx`;
          const blobUrl = URL.createObjectURL(data);
          const link = document.createElement('a');
          link.href = blobUrl;
          link.download = fileName;
          link.click();
          URL.revokeObjectURL(blobUrl);
        },
        error: (err: any) => {
          console.error('Error downloading Excel file:', err);
          this.toastr.error('Failed to export Excel file');
        }
      });
  }

  // #endregion




}
