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
import { AssetAmortizationService } from 'src/app/services/logistics/asset-amortization.service';
import { AmortizationReportService } from 'src/app/services/reports/logistics/amortization-report.service';
import { RepairMaintenanceReportService } from 'src/app/services/reports/logistics/repair-maintenance-report.service';

ModuleRegistry.registerModules([RowSelectionModule, AllCommunityModule]);

@Component({
  selector: 'app-repair-maintenance-report',

  templateUrl: './repair-maintenance-report.component.html',
  styleUrl: './repair-maintenance-report.component.scss'
})
export class RepairMaintenanceReportComponent {

  constructor(
    private datePipe: DatePipe,
    private repairMaintenanceReportService: RepairMaintenanceReportService,
    private amortizationService: AssetAmortizationService,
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

  // 🔹 AG Grid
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


    { field: 'requesterName', headerName: 'Requester Name', minWidth: 150 },
    { field: 'warehouseName', headerName: 'Warehouse', minWidth: 140 },
    { field: 'asset', headerName: 'Asset', minWidth: 150 },
    { field: 'acquisitionType', headerName: 'Acquisition Type', minWidth: 150 },
    { field: 'serialNumber', headerName: 'Serial Number', minWidth: 150 },
    { field: 'branch', headerName: 'Branch', minWidth: 120 },
    { field: 'model', headerName: 'Model', minWidth: 150 },
    { field: 'problem', headerName: 'Problem', minWidth: 200 },

    {
      field: 'status',
      headerName: 'Status',
      minWidth: 130,
      cellRenderer: (p: any) => ColorUtility.getConditionBadge(p.value)
    },


    {
      field: 'inspectionDate',
      headerName: 'Inspection Date',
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
    {
      field: 'isNonRepairable',
      headerName: 'Non-Repairable?',
      minWidth: 150,
      cellRenderer: (p: ICellRendererParams) => (p.value ? 'Yes' : 'No')
    },

    { field: 'repairStatus', headerName: 'Repair Status', minWidth: 150 },
    {
      field: 'repairDate',
      headerName: 'Repair Date',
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


    { field: 'repairCost', headerName: 'Repair Cost (₹)', minWidth: 150 },
    { field: 'part', headerName: 'Part', minWidth: 150 },
    { field: 'remarks', headerName: 'Remarks', minWidth: 200 },

    {
      field: 'isActive',
      headerName: 'Active?',
      minWidth: 120,
      cellRenderer: (p: ICellRendererParams) => (p.value ? 'Yes' : 'No')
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


  // #region Datasource (Infinite Scroll)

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

        this.repairMaintenanceReportService
          .fetchPaginatedRepairMaintenance(pageIndex + 1, pageSize, sorting, filters)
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


  // #region Document & Installment Details

  filteredDetails: any[] = [];

  async loadAmortizationDetail(detailId: number, type: 'quote' | 'po') {
    try {
      const response = await firstValueFrom(
        this.amortizationService.getAmortizationDetail(detailId)
      );

      if (!response?.data?.length) {
        this.toastr.warning('No records found');
        return;
      }

      const detail = response.data[0];

      this.selectedRequestNumber = detail.requestNumber;
      this.installments = detail.assetAmortizationInstallments;

      this.documents =
        type === 'quote'
          ? detail.amortizationQuotationDocuments
          : detail.amortizationPurchaseOrderDocuments;

      this.cdr.detectChanges();
      this.showModal('documentModal');

    } catch (err) {
      console.error('Error fetching amortization detail:', err);
      this.toastr.error('Failed to fetch details');
    }
  }
  // #endregion


  // #region Modal Helpers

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

  openImagePreview(fileUrl: string): void {
    this.previewImageUrl = fileUrl;
    this.showModal('imagePreviewModal');
  }
  // #endregion


  // #region Download Helpers

  download(url: string) {
    const a = document.createElement('a');
    a.href = url;
    a.download = url.split('/').pop()!;
    a.click();
  }

  openPdf(url: string) {
    window.open(url, '_blank');
  }
  // #endregion


  // #region Export Excel

  downloadAmortizationReport() {
    const filters = this.gridApi.getFilterModel();
    const sorting =
      this.gridApi
        .getColumnState()
        .filter(col => col.sort)
        .map(col => `${col.colId} ${col.sort}`)
        .join(',') || 'Id asc';

    this.repairMaintenanceReportService.exportRepairMaintenanceExcelFile(sorting, filters)
      .subscribe({
        next: (data: Blob) => {
          const fileName = `RepairMaintenance_${new Date().getTime()}.xlsx`;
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
