import { ChangeDetectorRef, Component, ElementRef, HostListener, NgZone, ViewChild } from '@angular/core';
import { SharedModule } from "src/app/_metronic/shared/shared.module";
import { AgGridAngular } from "ag-grid-angular";
import { AllCommunityModule, ColDef, GridApi, GridOptions, GridReadyEvent, IDatasource, IGetRowsParams, InfiniteRowModelModule, ModuleRegistry, RowModelType, RowSelectionModule, themeBalham } from 'ag-grid-community';
import { ToastrService } from 'ngx-toastr';
import { BehaviorSubject } from 'rxjs';
import { AsyncPipe, CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ModalComponent, ModalConfig, ModalsModule } from "src/app/_metronic/partials";
import Swal from 'sweetalert2';
import { ColorUtility } from 'src/app/services/_utilities/color-utility';
import { AssetInventoryVerificationService } from '../../../asset-inventory-verification.service';
ModuleRegistry.registerModules([RowSelectionModule, AllCommunityModule, InfiniteRowModelModule]);

@Component({
  selector: 'app-blm-approval',
  standalone: true,
  imports: [CommonModule, FormsModule, SharedModule, AgGridAngular, AsyncPipe, ModalsModule],
  templateUrl: './blm-approval.component.html',
  styleUrl: './blm-approval.component.scss'
})
export class BlmApprovalComponent {
  //#region Observables
  public records$ = new BehaviorSubject<{ current: number; total: number }>({ current: 0, total: 0 });
  //#endregion

  //#region Grid (AG Grid + Datasource + Events + Helpers)
  // Settings
  public gridApi!: GridApi;
  public rowModelType: RowModelType = 'infinite';
  public rowBuffer = 0;
  public cacheBlockSize = 100;
  public maxBlocksInCache = 20;
  public cacheOverflowSize = 2;
  public maxConcurrentDatasourceRequests = 2;
  public infiniteInitialRowCount = 1000;
  public theme = themeBalham;
  public rowHeight = 30;
  public gridHeight: string = '700px';
  public yearMonths: string[] = [];
  public selectedYearMonth: string = '';
  public referenceNumber: string = '';

  //#region Constructor + Lifecycle
  constructor(
    private inventoryVerification: AssetInventoryVerificationService,
    private toastr: ToastrService,
    private cdr: ChangeDetectorRef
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
      filterOptions: ['contains', 'equals'],
      maxNumConditions: 1,
    },
  };

  public gridOptions: GridOptions = {
    rowModelType: 'infinite',
    cacheBlockSize: this.cacheBlockSize,
    maxBlocksInCache: this.maxBlocksInCache,
    rowBuffer: this.rowBuffer,
    headerHeight: 30,
    statusBar: {
      statusPanels: [
        { statusPanel: 'agTotalRowCountComponent', align: 'left' },
        { statusPanel: 'agPaginationPanel', align: 'right' },
      ],
    },
  };

  public columnDefs: ColDef[] = [
    { field: 'referenceNumber', editable: true },
    {
      field: 'yearMonth',
      headerName: 'Year Month',
      valueFormatter: (params) => (!params.value ? '' : params.value.slice(0, 7)),
    },
    {
      field: 'headerStatus',
      headerName: 'Status',
      cellRenderer: (params: any) => {
        const value = (params.value || '').trim();
        return ColorUtility.getConditionBadge(value || 'N/A');
      },
    },
    { field: 'asset' },
    { field: 'brand' },
    { field: 'model' },
    { field: 'sapCode', editable: true },
    { field: 'serialNumber', editable: true },
    { field: 'assetCondition', headerName: 'Condition' },
    { field: 'remarks' },
  ];

  // Events
  public onGridReady(params: GridReadyEvent): void {
    this.gridApi = params.api;
    this.gridApi.setGridOption('datasource', this.buildDatasource());
  }
  private reloadGridData(): void {
    if (this.gridApi) {
      this.gridApi.setGridOption('datasource', this.buildDatasource());
    }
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

  // Datasource
  private buildDatasource(): IDatasource {
    return {
      getRows: (params: IGetRowsParams) => {
        const offset = params.startRow;
        const limit = params.endRow - params.startRow;

        const sorting = this.gridApi
          .getColumnState()
          .filter((col) => col.sort)
          .map((col) => `${col.colId} ${col.sort}`)
          .join(',');

        const filters = this.gridApi.getFilterModel();
        filters['YearMonth'] = {
          filterType: 'text',
          type: 'equals',
          filter: this.selectedYearMonth,
        };

        this.inventoryVerification.getAssetInventoryApprovalsPaginated(offset, limit, sorting, filters).subscribe({
          next: (response) => {
            const paginationHeader = response.headers?.get('pagination');
            const totalItems = paginationHeader ? JSON.parse(paginationHeader).totalItems : 0;

            // Reference Number header
            this.referenceNumber = response.headers?.get('X-Reference-Number');

            const rows = response.body || [];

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

  // Helpers
  private setGridHeight(): void {
    const screenHeight = window.screen.height;
    const dynamicHeight = Math.floor(screenHeight * 0.7) - 60;
    this.gridHeight = `${dynamicHeight}px`;
  }

  public downloadRequestedData(): void {
    const filters = this.gridApi.getFilterModel();
    filters['YearMonth'] = {
      filterType: 'text',
      type: 'equals',
      filter: this.selectedYearMonth,
    };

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
      error: () => {
        this.toastr.error('Error downloading Excel file');
      },
    });
  }
  //#endregion

  //#region Year-Month Dropdown
  private populateYearMonths(): void {
    const current = new Date();
    const yearsBack = 3;

    this.yearMonths = []; // reset array

    // Start from previous month
    const startDate = new Date(current.getFullYear(), current.getMonth() - 1, 1);

    for (let y = startDate.getFullYear(); y >= startDate.getFullYear() - yearsBack; y--) {
      for (let m = 12; m >= 1; m--) {
        const ym = `${y}-${m.toString().padStart(2, '0')}`;

        // only push months <= startDate (to avoid adding future months)
        if (y < startDate.getFullYear() || m <= startDate.getMonth() + 1) {
          this.yearMonths.push(ym);
        }
      }
    }

    console.log(this.yearMonths);

    // Default selection = previous month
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
    modalTitle: 'Upload Verified Inventory Data (Excel)',
    dismissButtonLabel: 'Import',
    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      await this.uploadInventoryVerificationFile();
      return this.isModalDismissed;
    },
  };

  public selectedFile: File | null = null;

  async uploadInventoryVerificationFile(): Promise<void> {



    const result = await Swal.fire({
      title: 'Upload Confirmation',
      text: `Do you want to upload the Asset Inventory verification file for ${this.selectedYearMonth}? You can upload multiple times, but the last uploaded file will be considered final.`,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes, Upload',
      cancelButtonText: 'No, Cancel',
    });


    if (result.isConfirmed) {
      const file = this.fileInput?.nativeElement?.files?.[0];
      if (file) {
        const res = await this.inventoryVerification.uploadInventoryVerificationFile(file, this.selectedYearMonth);
        this.reloadGridData();
        console.log(res);
        this.fileInput.nativeElement.value = '';
      }
    }



  }



  async openImport(): Promise<void> {
    if (this.modalImportInventory) {
      if (this.fileInput) {
        this.fileInput.nativeElement.value = '';
      }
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
    const MAX_SIZE = 50 * 1024 * 1024; // 5MB
    return fileSize <= MAX_SIZE;
  }

  private showError(message: string, inputElement: HTMLInputElement): void {
    this.toastr.error(message, 'Validation Error');
    this.selectedFile = null;
    inputElement.value = '';
  }
  //#endregion

  //#region Submit
  public async submit(): Promise<void> {
    console.log(this.referenceNumber);

    if (!this.referenceNumber) {
      this.toastr.error(
        'Reference number is missing. Please try again or contact support if the issue persists.',
        'Submission Error'
      );
      return;
    }

    const result = await Swal.fire({
      title: 'Are you sure?',
      html: `
        <div style="font-size:14px; line-height:1.6; text-align:left;">
          Do you want to submit the Asset Inventory approval data for 
          <br><b style="color:#d9534f; font-size:15px;">${this.selectedYearMonth}</b>?
          <br><span style="color:#a94442; font-size:13px;">
            Once submitted, it cannot be updated.
          </span>
        </div>
      `,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes, Submit',
      cancelButtonText: 'No, Cancel',
    });

    if (result.isConfirmed) {
      const response = await this.inventoryVerification.submitAssetInventoryApproval(this.referenceNumber);
      if (response.isSucceeded) {
        this.toastr.success(response.message, 'Success!');
      } else {
        this.toastr.error(response.message, 'Error!');
      }
    }
  }
  //#endregion
}

