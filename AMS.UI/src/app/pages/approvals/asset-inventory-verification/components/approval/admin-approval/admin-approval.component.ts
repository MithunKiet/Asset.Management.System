import { ChangeDetectorRef, Component, ElementRef, HostListener, Input, NgZone, ViewChild } from '@angular/core';
import { SharedModule } from "src/app/_metronic/shared/shared.module";
import { AgGridAngular } from "ag-grid-angular";
import { AllCommunityModule, ColDef, GridApi, GridOptions, GridReadyEvent, IDatasource, IGetRowsParams, InfiniteRowModelModule, ModuleRegistry, RowModelType, RowSelectionModule, themeBalham } from 'ag-grid-community';
import { ToastrService } from 'ngx-toastr';
import { BehaviorSubject } from 'rxjs';
import { CommonModule, DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ModalComponent, ModalConfig, ModalsModule } from "src/app/_metronic/partials";
import Swal from 'sweetalert2';
import { ColorUtility } from 'src/app/services/_utilities/color-utility';
import { AssetInventoryVerificationService } from '../../../asset-inventory-verification.service';

ModuleRegistry.registerModules([RowSelectionModule, AllCommunityModule, InfiniteRowModelModule]);
@Component({
  selector: 'app-admin-approval',
  standalone: true,
  imports: [ModalsModule, CommonModule, FormsModule, AgGridAngular,],
  providers: [
    DatePipe
  ],
  templateUrl: './admin-approval.component.html',
  styleUrl: './admin-approval.component.scss'
})
export class AdminApprovalComponent {
  //#region Observables
  public records$ = new BehaviorSubject<{ current: number; total: number }>({ current: 0, total: 0 });
  //#endregion

  //#region Grid (AG Grid + Datasource + Events + Helpers)
  // Settings
   public ColorUtility = ColorUtility;
  public gridApi!: GridApi;
  public rowModelType: RowModelType = 'infinite';
  public rowBuffer = 0;
  public cacheBlockSize = 100;
  public maxBlocksInCache = 20;
  public maxConcurrentDatasourceRequests = 2;
  public theme = themeBalham;
  public rowHeight = 30;
  public gridHeight: string = '700px';
  public yearMonths: string[] = [];
  public selectedYearMonth: string = '';
  public referenceNumber: string = '';
  public selectedReference: string | null = null;

  //#region Constructor + Lifecycle
  constructor(
    private inventoryVerification: AssetInventoryVerificationService,
    private toastr: ToastrService,
    private cdr: ChangeDetectorRef,
    public datePipe: DatePipe
  ) { }

  ngOnInit(): void {
    this.populateYearMonths();
  }
  //#endregion

  // Column & Options
  public defaultColDef: ColDef = {
    editable: false,
    flex: 1,
    minWidth: 120,
    filter: 'agTextColumnFilter',
    filterParams: {
      filterOptions: ['contains'],
      maxNumConditions: 1,
    },
  };

  public columnDefs: ColDef[] = [
    {
      field: 'referenceNumber',
      headerName: 'Reference Number',
      cellRenderer: (params: any) => `<a href="javascript:void(0)" class="link-primary">${params.value}</a>`,
      onCellClicked: (params: any) => {
        if (params.value) {
          this.openModal(params.data);
        }
      },
    },
    {
      field: 'yearMonth',
      headerName: 'Year Month',
      valueFormatter: (params) => (!params.value ? '' : params.value.slice(0, 7)),
    },
    {
      field: 'status',
      headerName: 'Status',
      cellRenderer: (params: any) => {
        const value = (params.value || '').trim();
        return ColorUtility.getConditionBadge(value || 'N/A');
      },
    },
    { field: 'regionName' },
    { field: 'branchName' },
    { field: 'locationName' },
    { field: 'warehouseName' },
    { field: 'warehouseCode' },
    { field: 'fullName' },
    { field: 'workdayId' },
  ];
public rowData: any = null;
  async openModal(data: any) {
    console.log(data)
    this.records$.next({ current: 0, total: 0 });
    if (this.modalImportInventory) {
       this.rowData = data;
      if (this.fileInput) this.fileInput.nativeElement.value = '';
      this.loadDetailGrid(data);
      this.cdr.detectChanges();
      await this.modalImportInventory.open();
    } else {
      console.error('Create Import modal is not available.');
    }
  }

  public onGridReady(params: GridReadyEvent): void {
    this.gridApi = params.api;
    this.gridApi.setGridOption('datasource', this.buildDatasource());
  }

  public onYearMonthChange(): void {
    this.records$.next({ current: 0, total: 0 });
    if (this.gridApi) {
      this.gridApi.ensureIndexVisible(0);
      this.gridApi.refreshInfiniteCache();
    }
  }

  @HostListener('window:resize')
  onResize(): void {
    this.setGridHeight();
  }

  private buildDatasource(): IDatasource {
    return {
      getRows: (params: IGetRowsParams) => {
        const pageIndex = params.startRow / (params.endRow - params.startRow);
        const pageSize = params.endRow - params.startRow;
        const filters = this.gridApi.getFilterModel();
        const sorting =
          this.gridApi
            .getColumnState()
            .filter((col) => col.sort)
            .map((col) => `${col.colId} ${col.sort}`)
            .join(',') || 'region asc';

        this.inventoryVerification
          .getInventoryVerificationSummaryPaginated(pageIndex + 1, pageSize, sorting, filters)
          .subscribe({
            next: (response) => {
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

  private setGridHeight(): void {
    const screenHeight = window.screen.height;
    const dynamicHeight = Math.floor(screenHeight * 0.7) - 60;
    this.gridHeight = `${dynamicHeight}px`;
  }

  public downloadRequestedData(): void {
    const filters: any = {
      YearMonth: { filterType: 'text', type: 'equals', filter: this.selectedYearMonth },
      ReferenceNumber: { filterType: 'text', type: 'equals', filter: this.referenceNumber },
    };

    this.gridApi.setFilterModel(filters);
    this.gridApi.onFilterChanged();

    const sorting = this.gridApi
      .getColumnState()
      .filter((col) => col.sort)
      .map((col) => `${col.colId} ${col.sort}`)
      .join(',');

    this.inventoryVerification.exportExcelFile(sorting, filters).subscribe({
      next: (data: Blob) => {
        const fileName = `AssetApprovalData${this.selectedYearMonth}_${new Date().getTime()}.xlsx`;
        const blobUrl = URL.createObjectURL(data);

        const link = document.createElement('a');
        link.href = blobUrl;
        link.download = fileName;
        link.click();

        URL.revokeObjectURL(blobUrl);
      },
      error: () => this.toastr.error('Error downloading Excel file'),
    });
  }
  //#endregion

  //#region Year-Month Dropdown
  private populateYearMonths(): void {
    const current = new Date();
    const yearsBack = 3;
    this.yearMonths = [];

    const startDate = new Date(current.getFullYear(), current.getMonth() - 1, 1);

    for (let y = startDate.getFullYear(); y >= startDate.getFullYear() - yearsBack; y--) {
      for (let m = 12; m >= 1; m--) {
        const ym = `${y}-${m.toString().padStart(2, '0')}`;
        if (y < startDate.getFullYear() || m <= startDate.getMonth() + 1) {
          this.yearMonths.push(ym);
        }
      }
    }

    this.selectedYearMonth = `${startDate.getFullYear()}-${(startDate.getMonth() + 1)
      .toString()
      .padStart(2, '0')}`;
  }
  //#endregion

  //#region File Import (Modal + Validation)
  public isModalDismissed = true;
 
  @ViewChild('modalImportInventory') private modalImportInventory?: ModalComponent;
  @ViewChild('fileImport') fileInput!: ElementRef<HTMLInputElement>;

  public importInventoryModalConfig: ModalConfig = {
    modalTitle: 'Verified Inventory Details',
    dismissButtonLabel: 'Close',
    closeButtonLabel: 'Close',
    size: 'modal-dialog modal-fullscreen-xxl-down',
    hideDismissButton: () => true,
    hideCloseButton: () => true,
    shouldDismiss: async () => {
      await this.uploadInventoryVerificationFile();
      return this.isModalDismissed;
    },
  };

  public selectedFile: File | null = null;

  async uploadInventoryVerificationFile(): Promise<void> {
    const file = this.fileInput?.nativeElement?.files?.[0];
    if (file) {
      await this.inventoryVerification.uploadInventoryVerificationFile(file, this.selectedYearMonth);
      this.fileInput.nativeElement.value = '';
    }
  }

  async openImport(): Promise<void> {
    if (this.modalImportInventory) {
      if (this.fileInput) this.fileInput.nativeElement.value = '';
      this.cdr.detectChanges();
      await this.modalImportInventory.open();
    } else {
      console.error('Create Import modal is not available.');
    }
  }

  public onFileSelected(event: Event): void {
    const inputElement = event.target as HTMLInputElement;
    const file = inputElement.files?.[0];
    if (!file) return;

    if (!this.isValidFileType(file.type)) {
      this.showError('Invalid file type! Please upload an Excel file (.xlsx or .xls).', inputElement);
      return;
    }

    if (!this.isValidFileSize(file.size)) {
      this.showError('File size exceeds the 5MB limit.', inputElement);
      return;
    }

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
    const MAX_SIZE = 5 * 1024 * 1024; // 5MB
    return fileSize <= MAX_SIZE;
  }

  private showError(message: string, inputElement: HTMLInputElement): void {
    this.toastr.error(message, 'Validation Error');
    this.selectedFile = null;
    inputElement.value = '';
  }
  //#endregion

  //#region Submit
  public async submitStatus(status: string): Promise<void> {
    if (!this.referenceNumber) {
      this.toastr.error(
        'Reference number is missing. Please try again or contact support if the issue persists.',
        'Submission Error'
      );
      return;
    }

    const result = await Swal.fire({
      title: `Confirm ${status}`,
      text: `Do you want to ${status.toLowerCase()} the Asset Inventory approval for ${this.selectedYearMonth}? 
Once ${status.toLowerCase()}ed, it cannot be changed.`,
      input: 'textarea',
      inputPlaceholder: 'Enter remarks (optional)',
      inputAttributes: { maxlength: '200' },
      showCancelButton: true,
      confirmButtonText: `Yes, ${status}`,
      confirmButtonColor: status === 'Approve' ? '#1ed881ff' : '#e64c5bff',
      cancelButtonColor: '#6c757d',
      cancelButtonText: 'Cancel',
      preConfirm: (value) => value?.trim() || '',
    });

    if (result.isConfirmed) {
      const request = {
        referenceNumber: this.referenceNumber,
        approvalStatus: status,
        remarks: result.value,
      };

      const response = await this.inventoryVerification.updateAssetInventoryApprovalStatus(request);

      if (response.isSucceeded) {
        this.toastr.success(response.message, 'Success!');
      } else {
        this.toastr.error(response.message, 'Error!');
      }
    }
  }
  //#endregion

  private gridApiDetail!: GridApi;

  public defaultColDefDetail: ColDef = {
    editable: false,
    flex: 1,
    minWidth: 120,
    filter: 'agTextColumnFilter',
    filterParams: {
      filterOptions: ['contains', 'equals'],
      maxNumConditions: 1,
    },
  };

  public columnDefsDetail: ColDef[] = [
    // { field: 'referenceNumber', editable: true },
    // {
    //   field: 'yearMonth',
    //   headerName: 'Year Month',
    //   valueFormatter: (params) => (!params.value ? '' : params.value.slice(0, 7)),
    // },
    // {
    //   field: 'headerStatus',
    //   headerName: 'Status',
    //   cellRenderer: (params: any) => {
    //     const value = (params.value || '').trim();
    //     return ColorUtility.getConditionBadge(value || 'N/A');
    //   },
    // },
    { field: 'asset' },
    { field: 'brand' },
    { field: 'model' },
    { field: 'sapCode', editable: true },
    { field: 'serialNumber', editable: true },
    { field: 'assetCondition', headerName: 'Condition' },
    { field: 'remarks' },
  ];

  public onGridReadyDetail(params: GridReadyEvent): void {
    this.gridApiDetail = params.api;
  }

  public loadDetailGrid(data: any): void {
    if (this.gridApiDetail) {
      this.gridApiDetail.setGridOption('datasource', this.buildDatasourceDetail(data));
    }
  }

  private buildDatasourceDetail(data: any): IDatasource {
    return {
      getRows: (params: IGetRowsParams) => {
        const offset = params.startRow;
        const limit = params.endRow - params.startRow;

        const sorting = this.gridApiDetail
          .getColumnState()
          .filter((col) => col.sort)
          .map((col) => `${col.colId} ${col.sort}`)
          .join(',');

        const filters = this.gridApiDetail.getFilterModel();
        filters['YearMonth'] = {
          filterType: 'text',
          type: 'equals',
          filter: data.yearMonth ? data.yearMonth.toString().slice(0, 7) : '',
        };
        filters['ReferenceNumber'] = {
          filterType: 'text',
          type: 'equals',
          filter: data.referenceNumber,
        };

        this.inventoryVerification.getAssetInventoryApprovalsPaginated(offset, limit, sorting, filters).subscribe({
          next: (response) => {
            const paginationHeader = response.headers?.get('pagination');
            const totalItems = paginationHeader ? JSON.parse(paginationHeader).totalItems : 0;

            this.referenceNumber = response.headers?.get('X-Reference-Number');
            const rows = response.body || [];

            if (rows.length > 0 && rows[0].yearMonth) {
              this.selectedYearMonth = this.datePipe?.transform(rows[0].yearMonth, 'yyyy-MM') ?? '';
            }

            const currentLoaded = this.records$.value.current;
            this.records$.next({ current: currentLoaded + rows.length, total: totalItems });

            params.successCallback(rows, totalItems);
          },
          error: () => {
            this.toastr.error('Failed to fetch approvals');
            params.failCallback();
          },
        });
      },
    };
  }
}

