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

ModuleRegistry.registerModules([RowSelectionModule, AllCommunityModule]);
@Component({
  selector: 'app-amortization-report',
  templateUrl: './amortization-report.component.html',
  styleUrl: './amortization-report.component.scss',
  encapsulation: ViewEncapsulation.None
})
export class AmortizationReportComponent {

  constructor(
    private datePipe: DatePipe,
    private amortizationReportService: AmortizationReportService,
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
    { field: 'requestNumber', minWidth: 150, pinned: 'left' },

    {
      field: 'requestDate',
      filter: false,
      sortable: true,
      minWidth: 130,
      pinned: 'left',
      cellRenderer: (params: ICellRendererParams) =>
        this.datePipe.transform(params.value, 'dd-MM-yyyy hh:mm a') || ''
    },
    {
      headerName: 'Quote(s)/PO Doc(s)',
      minWidth: 90,
      maxWidth: 130,
      cellClass: 'ag-cell-center custom-center',
      editable: false,
      filter: false,
      pinned: 'left',

      cellRenderer: () => `
        <div class="action-btn-wrapper">
          <button type="button" class="icon-btn view-quote-btn" title="View Quote Files">
            <i class="bi bi-eye"></i>
          </button>
          <button type="button" class="icon-btn view-po-btn" title="View PO Files">
            <i class="bi bi-eye"></i>
          </button>
        </div>`,

      onCellClicked: async (params: any) => {
        const el = params.event.target as HTMLElement;

        if (el.closest('.view-quote-btn')) {
          await this.loadAmortizationDetail(params.data.id, 'quote');
        }

        if (el.closest('.view-po-btn')) {
          await this.loadAmortizationDetail(params.data.id, 'po');
        }
      }
    },


    {
      field: 'status',
      cellRenderer: (params: any) => ColorUtility.getConditionBadge(params.value)
    },

    { field: 'purchaseType' },
    { field: 'asset' },
    { field: 'quantity', filter: false },
    { field: 'department' },
    { field: 'warehouse' },
    { field: 'createdName' },

    { field: 'approverName' },
    { field: 'approverRemarks' },
    {
      field: 'approvalDate',
      filter: false,
      sortable: true,
      minWidth: 130,
      pinned: 'left',
      cellRenderer: (params: ICellRendererParams) =>
        this.datePipe.transform(params.value, 'dd-MM-yyyy hh:mm a') || ''
    },

    { field: 'oasCode' },
    { field: 'vendor' },

    { field: 'amount', cellClass: 'ag-cell-center custom-center' },

    {
      field: 'installment',
      filter: false,
      sortable: false,
      minWidth: 80,
      cellClass: 'ag-center-aligned-cell',
      cellRenderer: (params: ICellRendererParams) => {
        const installments = params.data?.assetAmortizationInstallments || [];
        if (!installments.length) return '';

        const total = params.value ?? 0;
        const paid = installments.filter((x: any) => x.paidAmount > 0).length;

        return `${paid}/${total}`;
      }
    },

    { field: 'remark', minWidth: 150 }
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

        this.amortizationReportService
          .fetchPaginatedAmortizationInventory(pageIndex + 1, pageSize, sorting, filters)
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

    this.amortizationReportService.exportAmortizationExcelFile(sorting, filters)
      .subscribe({
        next: (data: Blob) => {
          const fileName = `Amortization_${new Date().getTime()}.xlsx`;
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



