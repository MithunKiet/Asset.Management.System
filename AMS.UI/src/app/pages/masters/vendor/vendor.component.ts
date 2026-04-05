import { DatePipe } from '@angular/common';
import { ChangeDetectorRef, Component, ElementRef, ViewChild } from '@angular/core';
import {
  ColDef, GridApi, GridOptions, GridReadyEvent, IDatasource, IGetRowsParams,
  themeBalham, ICellRendererParams
} from 'ag-grid-community';
import { ToastrService } from 'ngx-toastr';
import { ModalComponent, ModalConfig } from 'src/app/_metronic/partials';
import { ActionButtonsComponent } from 'src/app/_metronic/partials/agGrid/action-button/action-button.component';
import { StatusCheckBoxComponent } from 'src/app/_metronic/partials/agGrid/status-check-box/status-check-box.component';
import { State } from 'src/app/models/dto/states/state';
import { VendorMasterReqDto } from 'src/app/models/dto/vendors/vendorMasterReqDto';
import { StateService } from 'src/app/services/states/state.service';
import { VendorService } from 'src/app/services/vendors/vendor.service';
import Swal from 'sweetalert2';
@Component({
  selector: 'app-vendor',
  templateUrl: './vendor.component.html',
  styleUrl: './vendor.component.scss'
})
export class VendorComponent {
  //#region Properties
  isModalDismissed = true;
  selectedDate: Date = new Date();
  isShowEndDate: boolean = false;
 
  vendorPayload: VendorMasterReqDto = new VendorMasterReqDto();
  public theme = themeBalham;
  public rowHeight = 30;
  states: State[];

  @ViewChild('vendorModal') private vendorModal?: ModalComponent;
  @ViewChild('fileImport') fileImport!: ElementRef<HTMLInputElement>;

  public gridApi!: GridApi;
  //#endregion

  //#region Constructor
  constructor(
    private stateService: StateService,
    private cdr: ChangeDetectorRef,
    private vendorService: VendorService,
    private toastr: ToastrService,
    private datePipe: DatePipe,

  ) { }
  //#endregion

  //#region Lifecycle Hooks
  async ngOnInit(): Promise<void> {
    this.vendorPayload.agreementEndDate = this.selectedDate;
    this.vendorPayload.agreementStartDate=this.selectedDate;
    await this.loadStates();
  }
  //#endregion

  //#region Grid Configuration
  public defaultColDef: ColDef = {
    width: 120,
    suppressSizeToFit: true,
    filter: 'agTextColumnFilter',
    filterParams: { filterOptions: ['contains'], maxNumConditions: 1 },
  };

  public columnDefs: ColDef[] = [
    {
      field: 'id', headerName: 'Actions', width: 75,
      cellRenderer: ActionButtonsComponent,
      cellRendererParams: (params: any) => ({
        onEditModalOpen: this.handleOpenUpdateVendor.bind(this),
        onItemDelete: this.handleDeleteVendor.bind(this)
      })


    },
    { field: 'sapCode', headerName: 'SAP Code', editable: true },
    {
      field: 'name', headerName: 'Vendor Name', editable: true,
      cellRenderer: this.downloadRenderer
    },
    { field: 'pan', headerName: 'PAN', editable: true },
    { field: 'gstNumber', headerName: 'GST', editable: true },
    { field: 'address', editable: true },
    { field: 'stateName', editable: true },
    { field: 'contactPerson', editable: true },
    { field: 'contactNumber', editable: true },
    { field: 'emailId', editable: true },
    {
      field: 'isMSME',
      headerName: 'MSME',
      editable: true,
      cellRenderer: (params: ICellRendererParams) => params.value ? 'Yes' : 'No'
    },
    {
      field: 'isAgreement',
      headerName: 'Agreement',
      editable: true,
      cellRenderer: (params: ICellRendererParams) => params.value ? 'Yes' : 'No'
    },
    
    { field: 'agreementStartDate', filter: false, cellRenderer: (params: any) => this.datePipe.transform(params.value, 'dd-MM-yyyy') },
    { field: 'agreementEndDate', filter: false, cellRenderer: (params: any) => this.datePipe.transform(params.value, 'dd-MM-yyyy') },
    {
      field: 'isActive', 
      headerName: 'Status',
      cellRenderer: StatusCheckBoxComponent,
      minWidth: 10,
      cellRendererParams: (params: any) => ({
        onStatusToggle: this.handleUpdateModelStatus.bind(this),
        marginStyle: '6px',
        size: 'xs',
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

  private buildDatasource(): IDatasource {
    return {
      getRows: (params: IGetRowsParams) => {
        const pageIndex = params.startRow / (params.endRow - params.startRow);
        const pageSize = params.endRow - params.startRow;
        const filters = this.gridApi.getFilterModel();
        const sorting = this.gridApi
          .getColumnState()
          .filter((col) => col.sort)
          .map((col) => `${col.colId} ${col.sort}`)
          .join(',');

        this.vendorService.fetchPaginatedVendors(pageIndex + 1, pageSize, sorting, filters).subscribe({
          next: (response) => {
            const totalItems = response.headers?.get('pagination')
              ? JSON.parse(response.headers.get('pagination')).totalItems
              : 0;
            params.successCallback(response.body, totalItems);
          },
          error: () => {
            this.toastr.error('Failed to fetch models');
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

  //#region Methods
  async loadStates(): Promise<void> {
    this.stateService.getActiveStates().subscribe({
      next: (response) => {
        this.states = response.data;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching organizations:', err);
      },
    });
  }

  public vendorModalConfig: ModalConfig = {
    modalTitle: 'New Vendor',
    dismissButtonLabel: 'Add',
    closeButtonLabel: 'Cancel',
    size: 'lg',
    shouldDismiss: async () => {
      await this.createVendor();
      return this.isModalDismissed;
    },
  };

  async openVendorCreationModal() {
     this.vendorPayload = new VendorMasterReqDto();
    if (this.vendorModal) {
      this.vendorModal.modalConfig.modalTitle = 'New Vendor';
      this.vendorModal.modalConfig.dismissButtonLabel = 'Add';
      await this.vendorModal.open();

    } else {
      console.error('Create Asset modal is not available.');
    }
  }

  onAgreementChange(event: Event) {
    const isChecked = (event.target as HTMLInputElement).checked;
    console.log('Agreement checkbox changed:', isChecked);
    this.isShowEndDate = isChecked;
    this.vendorPayload.agreementEndDate = new Date()
  }

  async createVendor(): Promise<void> {
   
    this.isModalDismissed = false;
    if (!this.vendorPayload.isAgreement) {
      this.vendorPayload.agreementEndDate = undefined;
    }
    try {
      const response = await this.vendorService.createVendor(this.vendorPayload);
      this.isModalDismissed = response.isSucceeded;
      if (response.isSucceeded) {
        let file = this.fileImport?.nativeElement?.files?.[0];
        if (file) {
          const res = await this.vendorService.uploadVendorIdFile(file, response.data.id);
          this.fileImport.nativeElement.value = '';
        }
        this.toastr.success(response.message, 'Success!');
         
        this.vendorPayload = new VendorMasterReqDto();
        this.reloadGridData();
      } else {
        this.toastr.error(response.message, 'Error!');
      }
    } catch (error: any) {
      if (error?.error?.errors) {
        const errorMessages = Object.values(error.error.errors).flat().join('\n');
        this.toastr.error(errorMessages, 'Validation Error!');
      } else {
        this.toastr.error('An unexpected error occurred.', 'Error!');
      }

      console.error('Error creating vendor:', error);
    }
  }

  public async handleUpdateModelStatus(modelId: number): Promise<void> {
    try {
      const response = await this.vendorService.updateStatus(modelId);
      if (response.isSucceeded) {
        this.toastr.success('Model status updated successfully!');
      } else {
        this.toastr.error(response.message, 'Error!');
      }
    } catch (error) {
      this.toastr.error('Failed to update model status');
      console.error('Error updating model status:', error);
    }
  }



  exportVendors() {
    const filters = this.gridApi.getFilterModel();
    const sorting = this.gridApi.getColumnState().filter(col => col.sort).map(col => `${col.colId} ${col.sort}`).join(',');

    this.vendorService.exportExcelFile(sorting, filters).subscribe({
      next: (data: Blob) => {
        // Construct a name for the downloaded file
        const fileName = `vendors_${new Date().getTime()}.xlsx`;

        // Create a Blob URL from the response
        const blobUrl = URL.createObjectURL(data);

        // Create a hidden anchor element and trigger the download
        const link = document.createElement('a');
        link.href = blobUrl;
        link.download = fileName;
        link.click();

        // Clean up memory
        URL.revokeObjectURL(blobUrl);
      },
      error: (error) => {
        console.error('Error downloading Excel file:', error);
      },
    });
  }
  downloadRenderer(params: any): string {
    if (!params.data || !params.data.docPath) {
      return params.value || ''; // Return value if file is not available
    }
    return `
        <a href="${params.data.docPath}" target="_blank" download>
            ${params.value}
        </a>
    `;
  }
  public async handleOpenUpdateVendor(vendor: VendorMasterReqDto): Promise<void> {
    this.vendorPayload = { ...vendor };
    this.isShowEndDate = this.vendorPayload.isAgreement;
    if (this.vendorModal) {
      this.vendorModal.modalConfig.modalTitle = 'Update';
      this.vendorModal.modalConfig.dismissButtonLabel = 'Update';
      await this.vendorModal.open();
    } else {
      console.error('Update modal is not available.');
    }
  }
 
  public async handleDeleteVendor(vendor: VendorMasterReqDto): Promise<void> {
      const result = await Swal.fire({
        title: 'Confirm Deletion',
        text: 'This action will permanently delete the item. Are you sure?',
        icon: 'warning',
        showCancelButton: true,
        confirmButtonText: 'Yes',
        cancelButtonText: 'No',
      });
      if (result.isConfirmed) {
        const response = await this.vendorService.delete(vendor.id);
        if (response.isSucceeded) {
          this.toastr.success(response.message);
          this.reloadGridData();
        } else {
          this.toastr.error(response.message);
        }
      }
    }
  //#endregion
}