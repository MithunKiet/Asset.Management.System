import { DatePipe } from '@angular/common';
import { ChangeDetectorRef, Component, ViewChild } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { ColDef, GridApi, GridOptions, GridReadyEvent, IDatasource, IGetRowsParams, themeBalham } from 'ag-grid-community';
import { ToastrService } from 'ngx-toastr';

import { HistoryButtonComponent } from 'src/app/_metronic/partials/agGrid/history-button/history-button.component';
import { ModalComponent } from 'src/app/_metronic/partials/layout/modals/modal/modal.component';
import { ModalConfig } from 'src/app/_metronic/partials/layout/modals/modal.config';

import { AssetInventoryReqDto } from 'src/app/models/dto/assets/assetInventoryReqDto';
import { UserAssetTransactionHistory } from 'src/app/models/dto/transaction/user-asset-transaction-history.dto';

import { InventoryService } from 'src/app/services/inventory/inventory.service';
import { DataEncryptionService } from 'src/app/services/shared/data-encryption.service';
import { TransactionService } from 'src/app/services/transaction/transaction.service';

@Component({
  selector: 'app-allocated-asstes',
  templateUrl: './allocated-assets.component.html',
  styleUrl: './allocated-assets.component.scss'
})
export class AllocatedAsstesComponent {

  //#region Properties
  public theme = themeBalham;
  public rowHeight = 30;
  public isModalDismissed = true;
  public userAssetTransactionHistory: UserAssetTransactionHistory[] = [];
  public isAssigned: boolean = false;
  public inventoryId: number = 0;
  public gridApi!: GridApi;
  //#endregion

  //#region Constructor
  constructor(
    private route: ActivatedRoute,
    private tostr: ToastrService,
    private datePipe: DatePipe,
    private inventory: InventoryService,
    private cdr: ChangeDetectorRef,
    private encryption: DataEncryptionService,
    private transactionService: TransactionService,
  ) { }
  //#endregion

  //#region Lifecycle Hooks
  ngOnInit(): void {
    this.subscribeToQueryParams();
  }
  //#endregion

  //#region Column Definitions
  public defaultColDef: ColDef = {
    editable: true,
    width: 120,
    suppressSizeToFit: true,
    filter: 'agTextColumnFilter',
    filterParams: { filterOptions: ['contains'], maxNumConditions: 1 },
  };

  public columnDefs: ColDef[] = [
    {
      field: 'id',
      headerName: 'History',
      width: 75,
      cellRenderer: HistoryButtonComponent,
      cellRendererParams: (params: any) => ({
        onHistoryClick: this.showHistory.bind(this),
      }),
      pinned: 'left',
      filter: false,
    },
    { field: 'sapCode', editable: true, pinned: 'left' },
    { field: 'adminAssetCode', editable: true, pinned: 'left' },
    { field: 'departmentAssetCode', headerName: 'IT Asset Code', width: 100, editable: true },
    { field: 'oasCode', headerName: 'OAS Code', editable: true, width: 150, pinned: 'left' },
    { field: 'status', headerName: 'Asset Status', width: 100 },
    {
      headerName: 'Stock',
      filter: false,
      editable: false,
      cellRenderer: (params: any) => {
        const name = params?.data?.stockCategory || '';
        return `${name}`;
      },
      width: 80,
    },
    { field: 'asset', headerName: 'Asset Name' },
    { field: 'branch' },
    { field: 'location' },
    { field: 'department' },
    { field: 'workdayId' },
    { field: 'employeeCode' },
    { field: 'lastAssignedUser', headerName: 'Current User' },
    { field: 'email' },
    { field: 'hrPosition' },
    { field: 'contactNumber' },
    {
      field: 'allocatedDate',
      filter: false,
      editable: false,
      cellRenderer: (params: any) => params.value ? this.datePipe.transform(params.value, 'dd-MM-yyyy HH:mm') : '-',
    },
    { field: 'previouslyUser' },
    { field: 'brand' },
    { field: 'model' },
    { field: 'serialNumber' },
    { field: 'purchaseDate', filter: false, cellRenderer: (params: any) => this.datePipe.transform(params.value, 'dd-MM-yyyy') },
    {
      field: 'originalValue',
      headerName: 'Orig Value',
      width: 80,
      cellStyle: { textAlign: 'right' },
      valueFormatter: params => params.value ? Number(params.value).toFixed(2) : '0.00'
    },
    {
      field: 'warranty',
      cellStyle: { textAlign: 'right' },
      width: 70,
    },
    { field: 'assetCondition' },
    { field: 'remark' },
    {
      field: 'createdDate',
      filter: false,
      headerName: 'Created Date',
      cellRenderer: (params: any) => this.datePipe.transform(params.value, 'dd-MM-yyyy')
    }
  ];
  //#endregion

  //#region Grid Options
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
        const sorting = this.gridApi.getColumnState()
          .filter(col => col.sort)
          .map(col => `${col.colId} ${col.sort}`)
          .join(',');

        this.inventory.fetchPaginatedAllocatedAsset(this.inventoryId, this.isAssigned, pageIndex + 1, pageSize, sorting, filters).subscribe({
          next: response => {
            const totalItems = response.headers?.get('pagination')
              ? JSON.parse(response.headers.get('pagination')).totalItems
              : 0;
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
  //#endregion

  //#region Query Params
  private subscribeToQueryParams(): void {
    this.route.queryParams.subscribe(params => {
      const encryptedId = params['id'];
      const type = params['type'];

      if (encryptedId) {
        const decryptedId = this.encryption.decryptData(encryptedId);
        if (decryptedId !== null) {
          this.inventoryId = decryptedId;
        } else {
          this.showValidationError('Invalid or tampered ID');
          return;
        }
      }

      if (type !== undefined) {
        if (type !== null) {
          this.isAssigned = type;
        } else {
          this.showValidationError('Invalid or tampered type');
          return;
        }
      }
    });
  }

  private showValidationError(message: string): void {
    this.tostr.error(message, 'Validation Error');
    this.cdr.detectChanges();
  }
  //#endregion

  //#region Modal Configuration
  @ViewChild('modalNewAssetInventory') private modalNewAssetInventory?: ModalComponent;

  public createAssetModalConfig: ModalConfig = {
    id: 'newAssetInventory',
    isDraggable: true,
    modalTitle: 'Asset History',
    hideDismissButton: () => true,
    closeButtonLabel: 'Close',
    size: 'md',
    shouldDismiss: async () => this.isModalDismissed,
  };
  //#endregion

  //#region History Modal
  public showHistory(data: AssetInventoryReqDto): void {
    if (this.modalNewAssetInventory) {
      this.modalNewAssetInventory.open();
      this.loadAssetTransactionHistory(data.id);
      this.cdr.detectChanges();
    } else {
      console.error('Create Asset modal is not available.');
    }
  }

  public loadAssetTransactionHistory(inventoryId: number): void {
    this.transactionService.fatchHistoryAssetTransaction(inventoryId).subscribe({
      next: (response) => {
        if (response?.data) {
          this.userAssetTransactionHistory = response.data;
          this.cdr.detectChanges();
        }
      },
      error: (err) => console.error('Error fetching department asset code:', err),
    });
  }
  //#endregion

  //#region Download Renderers
  public downloadRenderer(params: any): HTMLElement {
    const link = document.createElement('a');
    link.className = 'btn btn-icon cursor-pointer';
    link.title = 'Edit';
    link.innerHTML = `<i class="bi bi-clock-history text-primary fs-4"></i>`;
    link.addEventListener('click', () => {
      if (this.modalNewAssetInventory) {
        this.modalNewAssetInventory.open();
      } else {
        console.error('Create Asset modal is not available.');
      }
    });
    return link;
  }

  public downloadRenderer1(params: any): HTMLElement {
    const link = document.createElement('a');
    link.className = 'btn btn-icon cursor-pointer';
    link.title = 'Edit';
    link.innerHTML = `<i class="bi bi-clock-history text-primary fs-4"></i>`;
    link.addEventListener('click', () => this.onEditClick(params.data));
    return link;
  }

  public onEditClick(data: any): void {
    console.log('Edit clicked:', data);
    // Trigger modal or service logic here
  }
  //#endregion
}
