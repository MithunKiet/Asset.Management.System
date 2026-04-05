import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  ElementRef,
  HostListener,
  OnDestroy,
  OnInit,
  ViewChild,
} from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { BehaviorSubject, Observable, Subject, of } from 'rxjs';
import {
  catchError,
  distinctUntilChanged,
  finalize,
  map,
  shareReplay,
  switchMap,
  tap,
} from 'rxjs/operators';
import { ToastrService } from 'ngx-toastr';
import { ModalComponent, ModalConfig } from 'src/app/_metronic/partials';
import { AccessoryService } from 'src/app/services/accessories/accessory.service';
import { AssetService } from 'src/app/services/assets/asset.service';
import { SoftwareInventoriesService } from 'src/app/services/softwareInventories/softwareInventories.service';
import { RaiseRequestService } from 'src/app/services/transaction/raiseRequest/raise-request.service';
import Swal from 'sweetalert2';
import { ColDef, GridApi, GridOptions, GridReadyEvent, IDatasource, IGetRowsParams, themeBalham } from 'ag-grid-community';
import { DatePipe } from '@angular/common';
import { ActionButtonsComponent } from 'src/app/_metronic/partials/agGrid/action-button/action-button.component';
import { ItemType } from 'src/app/models/enums/item-type.enum';

/** Generic API response wrapper */
interface ApiResponse<T> { data?: T; }

/** Item shown in the selector */
interface RequestableItem {
  id: number;
  name?: string; // Adjust if your API uses a different display field
  [key: string]: any;
}

/** Item added to the request cart */
interface SelectedItems {
  itemType: ItemType;
  id: number;
  name?: string;
  quantity: number;
  remarks?: string;
}

/** Supported request item types */

@Component({
  selector: 'app-raise-request',
  templateUrl: './raise-request.component.html',
  styleUrls: ['./raise-request.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class RaiseRequestComponent implements OnInit, OnDestroy {
  //#region Properties

  public isModalDismissed = false;
  public readonly ItemType = ItemType;
  public theme = themeBalham;
  public rowHeight = 30;
  requestHeaderId: number = 0;

  public gridApi!: GridApi;
  private readonly destroy$ = new Subject<void>();

  /** Selected type stream */
  public selectedItemType$ = new BehaviorSubject<ItemType>(ItemType.Asset);

  /** Loading indicator */
  public isLoading$ = new BehaviorSubject<boolean>(false);

  /** Main form */
  public requestForm!: FormGroup;


  /** Items user has added */
  public selectedItems: SelectedItems[] = [];
  public requestedItems: any[] = [];

  public pendingItems: any[] = [];
  public replacementCycle: any[] = [];


  /** Ref to the item <select> (to read current option text) */
  @ViewChild('itemSelect') public itemSelect!: ElementRef<HTMLSelectElement>;

  /** Reference to the modal */
  @ViewChild('modalRaiseRequest') private modalRaiseRequest?: ModalComponent;
  @ViewChild('modalUpdateRequest') private modalUpdateRequest?: ModalComponent;

  /** Modal config */
  public raiseRequestModalConfig: ModalConfig = {
    modalTitle: 'New Request',
    dismissButtonLabel: 'Send Request',
    closeButtonLabel: 'Cancel',
    size: 'xl',
    shouldDismiss: async () => {
      await this.sendRequest();
      return this.isModalDismissed;
    },

  };

  /** Items for the selected type */
  public requestableItems$: Observable<RequestableItem[]> = this.selectedItemType$.pipe(
    distinctUntilChanged(),
    tap(() => this.isLoading$.next(true)),
    switchMap((type) =>
      this.fetchItemsForType(type).pipe(finalize(() => this.isLoading$.next(false)))
    ),
    shareReplay({ bufferSize: 1, refCount: true })
  );

  //#endregion

  //#region Constructor

  constructor(
    private readonly fb: FormBuilder,
    private readonly cdr: ChangeDetectorRef,
    private readonly toastr: ToastrService,
    private readonly assetService: AssetService,
    private readonly accessoryService: AccessoryService,
    private readonly softwareService: SoftwareInventoriesService,
    private raiseRequestService: RaiseRequestService,
    private datePipe: DatePipe
  ) { }

  //#endregion

  //#region Lifecycle

  public ngOnInit(): void {
    this.setGridHeight();
    this.requestForm = this.fb.group({
      itemType: [ItemType.Accessory, Validators.required],
      id: [0, [Validators.required, Validators.min(1)]],
      name: ['', Validators.min(1)], // Assuming name is required for display
      quantity: [1, [Validators.required, Validators.min(1)]],
      remarks: [''],
    });

    // When type changes, reload list and clear selected item
    this.requestForm
      .get('itemType')!
      .valueChanges.pipe(distinctUntilChanged())
      .subscribe((t: ItemType) => {
        this.selectedItemType$.next(t);
        this.requestForm.patchValue({ id: null }); // force re-select
      });


    // Kick initial load
    this.selectedItemType$.next(this.requestForm.get('itemType')!.value);




  }

  public ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
    this.isLoading$.complete();
  }

  //#endregion

  //#region Public Methods

  /** Opens the "Create Raise Request" modal for new inventory. */
  public async openRaiseRequestCreation(): Promise<void> {
    if (!this.modalRaiseRequest) {
      console.error('[RaiseRequestComponent] modalRaiseRequest reference not found.');
      return;
    }
    this.selectedItems = []; // Reset selected items
    this.pendingItems = []; // Reset pending items
    this.modalRaiseRequest.modalConfig = {
      ...this.modalRaiseRequest.modalConfig,
      modalTitle: 'New Request',
      dismissButtonLabel: 'Send Request',
    };

    await this.modalRaiseRequest.open();
  }

  /** Radio change handler */
  public onItemTypeChange(event: Event): void {
    const value = Number((event.target as HTMLInputElement).value);
    if (this.isValidItemType(value)) {
      this.selectedItemType$.next(value as ItemType);
    } else {
      console.warn('[RaiseRequestComponent] Unknown item type value:', value);
    }
  }

  /** Add currently selected item from the selector into the list */
  public addRequestableItem(): void {
    if (this.requestForm.invalid) {
      this.requestForm.markAllAsTouched();
      return;
    }
    // Prevent adding more than one item
    if (this.selectedItems.length >= 1) {
      this.toastr.error('Only one item can be added per request.', 'Limit Reached');
      return;
    }

    this.pendingItems = [];
    this.replacementCycle = [];
    const { itemType, id, quantity, remarks } = this.requestForm.value;
    const selectedOption = this.itemSelect.nativeElement.selectedOptions[0];
    const name = selectedOption ? selectedOption.textContent?.trim() || '' : '';

    const exists = this.selectedItems.some(
      (item) => item.itemType === itemType && item.id === id
    );
    if (exists) {
      this.toastr.error(`"${name}" has already been added.`, 'Duplicate Item');
      return; // Stop adding
    }

    const newItem: SelectedItems = {
      itemType,
      id,
      name,
      quantity,
      remarks: remarks?.trim() || '',
    };

    this.selectedItems.push(newItem);

    // Reset only certain fields (keep type the same)
    this.requestForm.patchValue({
      id: 0,
      quantity: 1,
      remarks: '',
    });
  }

  removeSelectedItem(index: number) {
    this.selectedItems.splice(index, 1);
  }


  /** Convenience getter for template button states */
  // Note: Only one item can be added per request
  public get canAdd(): boolean {
    // Allow adding only when form is valid and no item has been added yet
    return this.requestForm.valid && this.selectedItems.length < 1;
  }

  //#endregion

  //#region Private Methods

  /** Type guard for ItemType */
  private isValidItemType(v: number): v is ItemType {
    return v === ItemType.Asset || v === ItemType.Accessory || v === ItemType.Software;
  }

  /** Fetch items for the provided type */
  private fetchItemsForType(type: ItemType): Observable<RequestableItem[]> {
    switch (type) {
      case ItemType.Asset:
        return this.assetService.fetchActiveAssets().pipe(
          map((res: ApiResponse<RequestableItem[]>) => res?.data ?? []),
          catchError((err) => {
            console.error('Error fetching assets:', err);
            return of([]);
          })
        );

      case ItemType.Accessory:

        return this.accessoryService.fetchRequestableAccessories().pipe(
          map((res: ApiResponse<RequestableItem[]>) =>
            res?.data?.filter(item => item.isRequestable === true) ?? []
          ),
          catchError((err) => {
            console.error('Error fetching accessories:', err);
            return of([]);
          })
        );

      case ItemType.Software:
        return this.softwareService.fetchLicenceMaster().pipe(
          map((res: ApiResponse<RequestableItem[]>) => res?.data ?? []),
          catchError((err) => {
            console.error('Error fetching software licenses:', err);
            return of([]);
          })
        );

      default:
        console.warn('[RaiseRequestComponent] Unhandled ItemType:', type);
        return of([]);
    }
  }



  public async sendRequest(): Promise<void> {
    if (this.selectedItems.length === 0) {
      this.toastr.warning('Please add at least one item to the request.', 'No Items');
      return;
    }
    const result = await Swal.fire({
      title: 'Submit Requests?',
      text: 'Are you sure you want to submit requests?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes',
      cancelButtonText: 'No'
    });
    let payload = {
      id: 0,
      raiesRequestDetailsDto: this.selectedItems
    };
    if (result.isConfirmed) {
      const response = await this.raiseRequestService.submitRaiesRequestAsync(payload);

      // extract flag and items
      const isEligibleForRequest = (response.data as any).isEligibleForRequest ?? true;

      const items = (response.data as any).data || [];

      if (!isEligibleForRequest) {
        this.replacementCycle = items;
      } else {
        this.pendingItems = response.data;
        if (response.isSucceeded) {
          this.reloadGridData();
          this.isModalDismissed = true;
          this.toastr.success(response.message, 'Success!');
        } else {
          this.toastr.error(response.message, 'Error!');
        }
      }

      this.cdr.detectChanges();
    }


  }

  public async updateRequest(): Promise<void> {
    if (this.requestedItems.length === 0) {
      this.toastr.warning('Please add at least one item to the request.', 'No Items');
      return;
    }
    const result = await Swal.fire({
      title: 'Submit Requests?',
      text: 'Are you sure you want to update requests?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes',
      cancelButtonText: 'No'
    });

    let payload = {
      id: this.requestHeaderId,
      raiesRequestDetailsDto: this.requestedItems.map(item => ({
        itemType: typeof item.itemType === 'string'
          ? (item.itemType === 'Asset' ? 0
            : item.itemType === 'Accessory' ? 1
              : item.itemType === 'License' ? 2
                : null)
          : Number(item.itemType), // already numeric
        id: item.id,
        quantity: Number(item.quantity),
        remarks: item.remarks || ''
      }))
    };

    if (result.isConfirmed) {

      const response = await this.raiseRequestService.submitRaiesRequestAsync(payload);

      if (response.isSucceeded) {
        this.reloadGridData();
        this.isModalDismissed = true;
        this.toastr.success(response.message, 'Success!');
      } else {
        this.toastr.error(response.message, 'Error!');
      }
      this.cdr.detectChanges();
    }
  }
  //#endregion



  public gridHeight: string = '480px';


  //#region 🔹 Grid Setup

  // Default column settings
  public defaultColDef: ColDef = {
    editable: true,
    width: 135,
    filter: 'agTextColumnFilter',
    filterParams: { filterOptions: ['contains'], maxNumConditions: 1 },
  };

  // Grid options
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

  // Column definitions
  public columnDefs: ColDef[] = [

    {
      field: 'id',
      headerName: 'Actions',
      cellRenderer: ActionButtonsComponent,
      minWidth: 50,
      cellRendererParams: () => ({
        onEditModalOpen: this.initiateRequestUpdateModalAsync.bind(this),
        onItemDelete: this.executeRequestDeletionAsync.bind(this),
      }),
      pinned: 'left'
    },
    { field: 'requestNumber', pinned: 'left' },

    {
      field: 'requestDate',
      filter: false,
      editable: false,
      cellRenderer: (params: any) =>
        params.value ? this.datePipe.transform(params.value, 'dd-MM-yyyy hh:mm a') : '-'
    },

    { field: 'departmentHOD', headerName: 'HOD' },
    { field: 'departmentalApprovalStatus', headerName: 'Approval Status' },
    {
      field: 'departmentalApprovalDate',
      headerName: 'Approval Date',
      filter: false,
      cellRenderer: (params: any) =>
        params.value ? this.datePipe.transform(params.value, 'dd-MM-yyyy hh:mm a') : '-'
    },

    { field: 'ithod', headerName: 'IT HOD' },
    { field: 'itDepartmentHODApprovalStatus', headerName: 'IT Approval Status' },
    {
      field: 'itDepartmentHODApprovalDate',
      headerName: 'IT Approval Date',
      filter: false,
      cellRenderer: (params: any) =>
        params.value ? this.datePipe.transform(params.value, 'dd-MM-yyyy hh:mm a') : '-'
    },

    { field: 'departmentName' },
    { field: 'adminUser' },
    { field: 'adminApprovalStatus', headerName: 'Admin Approval Status' },
    {
      field: 'adminApprovalDate',
      headerName: 'Admin Approval Date',
      filter: false,
      cellRenderer: (params: any) =>
        params.value ? this.datePipe.transform(params.value, 'dd-MM-yyyy hh:mm a') : '-'
    },

    {
      field: 'createdDate',
      headerName: 'Created Date',
      filter: false,
      cellRenderer: (params: any) =>
        this.datePipe.transform(params.value, 'dd-MM-yyyy hh:mm a')
    }
  ];

  // Grid events
  public onGridReady(params: GridReadyEvent): void {
    this.gridApi = params.api;
    this.gridApi.setGridOption('datasource', this.buildDatasource());
  }

  // Data source builder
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

        this.raiseRequestService.fetchPaginatedRaiesRequest(pageIndex + 1, pageSize, sorting, filters).subscribe({
          next: response => {
            const totalItems = response.headers?.get('pagination')
              ? JSON.parse(response.headers.get('pagination')).totalItems
              : 0;
            console.log('Total Items:', response.body);
            params.successCallback(response.body, totalItems);
          },
          error: () => {
            this.toastr.error('Failed to fetch requests');
            params.failCallback();
          }
        });
      }
    };
  }

  // Reload grid data
  private reloadGridData(): void {
    if (this.gridApi) {
      this.gridApi.setGridOption('datasource', this.buildDatasource());
    }
  }

  // Window resize listener
  @HostListener('window:resize', ['$event'])
  onResize(event: any) {
    this.setGridHeight();
  }

  // Dynamic grid height
  setGridHeight() {
    const screenHeight = window.screen.height;
    const dynamicHeight = Math.floor(screenHeight * 0.7) - 60; // Adjust for header/other UI
    this.gridHeight = `${dynamicHeight}px`;
  }

  //#endregion

  public updateRequestModalConfig: ModalConfig = {
    modalTitle: 'Update Request',
    dismissButtonLabel: 'Update',
    closeButtonLabel: 'Cancel',
    size: 'xl',
    shouldDismiss: async () => {
      await this.updateRequest();
      return this.isModalDismissed;
    },

  };

  public async initiateRequestUpdateModalAsync(raiesRequest: any): Promise<void> {
    if (!this.modalUpdateRequest) {
      console.error('[RaiseRequestComponent] modalRaiseRequest reference not found.');
      return;
    }
    await this.getRaiesRequestDetailsByHeaderId(raiesRequest.id);
    this.modalUpdateRequest.modalConfig = {
      ...this.modalUpdateRequest.modalConfig,
      modalTitle: `Update Request (Request No: ${raiesRequest.requestNumber})`,
      dismissButtonLabel: 'Update',
    };

    await this.modalUpdateRequest.open();
  }

  async getRaiesRequestDetailsByHeaderId(raiesRequestHeaderId: number): Promise<void> {
    this.raiseRequestService.fetchRaiesRequestDetailsByHeaderId(raiesRequestHeaderId).subscribe({
      next: (response) => {
        this.requestedItems = response.data
        this.requestHeaderId = raiesRequestHeaderId;
        console.log('Request details:', this.requestedItems);
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching request details:', err);
      }
    });
  }

  removeRequestedItem(id: number) {
    const index = this.requestedItems.findIndex(item => item.id === id);
    if (index !== -1) {
      this.requestedItems.splice(index, 1);
    }
  }

  public async executeRequestDeletionAsync(raiesRequest: { id: number; requestNumber?: string }): Promise<void> {
    if (!raiesRequest?.id) {
      console.error('[RaiseRequestComponent] Missing raiesRequest or id.');
      this.toastr.error('Request reference not found.', 'Error');
      return;
    }

    const title = 'Delete Request?';
    const text = raiesRequest.requestNumber
      ? `You are about to delete request ${raiesRequest.requestNumber}. This action cannot be undone.`
      : 'You are about to delete this request. This action cannot be undone.';

    const result = await Swal.fire({
      title,
      text,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Delete',
      cancelButtonText: 'Cancel',
      reverseButtons: true,
      allowOutsideClick: false,
      focusCancel: true,
    });

    if (!result.isConfirmed) return;

    try {
      const res = await this.raiseRequestService.deleteRaiesRequestAsync(raiesRequest.id);
      if (res.isSucceeded) {
        this.toastr.success(res.message, 'Success!');
        this.reloadGridData();
      } else {
        this.toastr.error(res.message, 'Error!');
      }
    } catch (err) {
      console.error('[RaiseRequestComponent] executeRequestDeletionAsync error:', err);
      this.toastr.error('An unexpected error occurred while deleting the request.', 'Error');
    } finally {
      this.cdr?.detectChanges?.();
      this.isLoading$?.next?.(false);
    }
  }


}
