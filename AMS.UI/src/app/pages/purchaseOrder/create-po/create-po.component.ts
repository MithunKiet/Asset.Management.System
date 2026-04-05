import { ChangeDetectorRef, Component, ElementRef, OnInit, ViewChild, ViewEncapsulation } from '@angular/core';
import { ToastrService } from 'ngx-toastr';
import { ModalComponent, ModalConfig } from 'src/app/_metronic/partials';
import {
  AllCommunityModule,
  ColDef,
  GridApi,
  GridOptions,
  GridReadyEvent,
  IGetRowsParams,
  ModuleRegistry,
  RowSelectionModule,
  IDatasource,
  themeBalham,
} from 'ag-grid-community';
import { DatePipe } from '@angular/common';
import { DataEncryptionService } from 'src/app/services/shared/data-encryption.service';
import { PurchaseOrderService } from 'src/app/services/purchaseOrder/purchaseOrder.services';
import { VendorMasterReqDto } from 'src/app/models/dto/vendors/vendorMasterReqDto';
import { VendorService } from 'src/app/services/vendors/vendor.service';
import { DepartmentService } from 'src/app/services/department/department.service';
import { IDepartment } from 'src/app/models/dto/department/department';
import { IPurchaseOrderTypes } from 'src/app/models/dto/purchaseOrder/IPurchaseOrderTypes';
import { PurchaseOrderDetailsDto, PurchaseOrderReqDto, PurchaseOrderTermAndConditionsDto, ScopeOfWorkDto } from 'src/app/models/dto/purchaseOrder/purchaseOrderRequestDto';
import { ActionButtonsComponent } from 'src/app/_metronic/partials/agGrid/action-button/action-button.component';
import { IPurchaseOrder } from 'src/app/models/dto/purchaseOrder/IPurchaseOrderMaster';
import { firstValueFrom } from 'rxjs';
import Swal from 'sweetalert2';

import { Router } from '@angular/router';
import { MultipleActionButtonComponent } from 'src/app/_metronic/partials/agGrid/multiple-action-button/multiple-action-button.component';

// Register required AG Grid Modules
ModuleRegistry.registerModules([RowSelectionModule, AllCommunityModule]);

@Component({
  selector: 'app-create-po',
  templateUrl: './create-po.component.html',
  styleUrl: './create-po.component.scss',
  encapsulation: ViewEncapsulation.None
})
export class CreatePoComponent {
  @ViewChild('fileOas') fileOas!: ElementRef<HTMLInputElement>;
  public editorConfig = {
    height: 300,
    versionCheck: false,
    extraPlugins: 'colorbutton,font,justify,print,tableresize,uploadimage,uploadfile,pastefromword,scayt,autogrow,div,showblocks',
    removePlugins: 'notification',
    scayt_autoStartup: true,  // Enable SCAYT by default
    allowedContent: true,
    toolbar: [
      { name: 'document', items: ['Source', '-', 'Cut', 'Copy', 'Paste', 'PasteText', 'PasteFromWord', '-', 'Undo', 'Redo'] },
      { name: 'clipboard', items: ['Find', 'Replace', '-', 'SelectAll', 'RemoveFormat'] },
      { name: 'editing', items: ['Scayt'] },
      { name: 'styles', items: ['Styles', 'Format', 'Font', 'FontSize'] },
      { name: 'basicstyles', items: ['Bold', 'Italic', 'Underline', 'Strike', 'Subscript', 'Superscript'] },
      { name: 'colors', items: ['TextColor', 'BGColor'] },
      { name: 'paragraph', items: ['NumberedList', 'BulletedList', '-', 'Outdent', 'Indent', '-', 'Blockquote', 'CreateDiv'] },
      { name: 'align', items: ['JustifyLeft', 'JustifyCenter', 'JustifyRight', 'JustifyBlock'] },
      { name: 'insert', items: ['Image', 'ImageEnhanced', 'Table', 'HorizontalRule', 'Smiley', 'SpecialChar'] },
      { name: 'tools', items: ['Maximize', 'ShowBlocks'] }
    ],
  };

  public theme = themeBalham;
  public rowHeight = 30;
  public isModalDismissed = false;


  public vendorMaster: VendorMasterReqDto[];
  masterDepartment: IDepartment[] = [];
  masterPurchaseOrderType: IPurchaseOrderTypes[] = [];
  purchaseOrderReqDto: PurchaseOrderReqDto = new PurchaseOrderReqDto();

  purchaseOrderDetailsDto: PurchaseOrderDetailsDto[] = [];
  purchaseOrderTermAndConditionsDto: PurchaseOrderTermAndConditionsDto[] = [];
  scopeOfWorkDtos: ScopeOfWorkDto[] = [];
  updatePurchaseOrder: IPurchaseOrder;
  private idCounter = 1;

  addPurchaseOrderDetails() {
    this.purchaseOrderDetailsDto.push({
      quantity: 1,
      assetOrAccessory: '',
      description0: '',
      description1: '',
      unitPrice: 0,
    });
  }

  removePurchaseOrderDetails() {
    if (this.purchaseOrderDetailsDto.length > 0) {
      this.purchaseOrderDetailsDto.pop();
    }
  }




  addPurchaseOrderTermAndConditions() {
    this.purchaseOrderTermAndConditionsDto.push({
      id: this.idCounter++,
      descriptions: ''
    });
  }

  removePurchaseOrderTermAndConditions() {
    if (this.purchaseOrderTermAndConditionsDto.length > 0) {
      this.purchaseOrderTermAndConditionsDto.pop();
    }
  }

  addScopeOfWorks() {
    this.scopeOfWorkDtos.push({
      scopeOfWork: '',
    });
  }

  removeScopeOfWorks() {
    if (this.scopeOfWorkDtos.length > 0) {
      this.scopeOfWorkDtos.pop();
    }
  }

  constructor(
    private tostr: ToastrService,
    private datePipe: DatePipe,
    private cdr: ChangeDetectorRef,
    private encryption: DataEncryptionService,
    private purchaseService: PurchaseOrderService,
    private vendorService: VendorService,
    private departmentService: DepartmentService, private router: Router,
  ) { }

  ngOnInit(): void {
    const interval = setInterval(() => {
      const warningBox = document.querySelector('.cke_notification_warning');
      if (warningBox) {
        warningBox.remove(); // removes the alert box
        clearInterval(interval); // stop checking once removed
      }
    }, 0);
    this.purchaseOrderReqDto.status = '';
    this.loadVendorMaster();
    this.loadMasterDepartments();
    this.loadPurchaseOrderTypes();

  }

  loadDefaultTerms() {
    this.purchaseOrderTermAndConditionsDto = [
      {
        id: this.idCounter++,
        descriptions: 'Payment 30 days against material delivery and submission of invoices.'
      },
      {
        id: this.idCounter++,
        descriptions: 'Tax: Tax as applicable'
      },
      {
        id: this.idCounter++,
        descriptions: 'Delivery : Immediate delivery.'
      },
    ];

    this.purchaseOrderReqDto.reference1 = 'With reference to above, we are pleased to raise the Purchase Order for the following details.';
  }
  public gridApi!: GridApi;

  public defaultColDef: ColDef = {
    width: 120,
    suppressSizeToFit: true,
    filter: 'agTextColumnFilter',
    filterParams: { filterOptions: ['contains'], maxNumConditions: 1 }
  };

  public columnDefs: ColDef[] = [

    {
      field: 'id',
      headerName: 'Actions',
      editable: false,
      cellRenderer: MultipleActionButtonComponent,
      minWidth: 100,
      cellRendererParams: () => ({
        onEditModalOpen: this.handleOpenUpdatePOModal.bind(this),
        onViewClick: this.handleNavigateToViewPage.bind(this),
        onItemDelete: this.handleDeletePurchaseOrder.bind(this),
      }),
    },
    {
      field: 'orderPurchaseCode', headerName: 'Purchase Code',
      cellRenderer: this.downloadRenderer,
      editable: true, width: 150
    },
    {
      field: 'purchaseOrderDate',
      headerName: 'Purchase Date',
      editable: true,
      width: 150,
      valueFormatter: (params) => {
        const date = new Date(params.value);
        const day = String(date.getDate()).padStart(2, '0');
        const month = String(date.getMonth() + 1).padStart(2, '0'); // Month is 0-indexed
        const year = date.getFullYear();
        return `${day}-${month}-${year}`;
      }
    },
    { field: 'status', editable: true, width: 150 },
    { field: 'vendorName', editable: true, width: 150 },
    { field: 'shippingAddress', editable: true, width: 150 },
    { field: 'reference0', headerName: 'Subject', editable: true, width: 150 },
    { field: 'reference1', headerName: 'Detail', editable: true, width: 150 },
    { field: 'orderTypeName', editable: true, width: 150 },
    { field: 'oasCode', headerName: 'OAS Code', editable: true, width: 150 },
    { field: 'departmentName', headerName: 'Department', editable: true, width: 150 },
    { field: 'billingAddress', headerName: 'Billing Address', editable: true, width: 150 },
    { field: 'remark', headerName: 'Remark', editable: true, width: 150 },
    { field: 'amount', headerName: 'Amount', editable: true, width: 150 },
  ];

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
        const sorting = this.gridApi.getColumnState().filter(col => col.sort).map(col => `${col.colId} ${col.sort}`).join(',');

        this.purchaseService
          .fetchPaginatedPurchaseOrders(pageIndex + 1, pageSize, '', filters)
          .subscribe({
            next: (response) => {
              const totalItems = response.headers?.get('pagination')
                ? JSON.parse(response.headers.get('pagination')).totalItems
                : 0;
              params.successCallback(response.body, totalItems);
            },
            error: (error) => {
              console.error('Error fetching paginated licence Inventory:', error);
              this.tostr.error('Failed to fetch licence Inventory');
              params.failCallback();
            },
          });
      }
    };
  }

  downloadRenderer(params: any): string {
    if (!params.data || !params.data.oasFile) {
      return params.value || ''; // Return value if file is not available
    }
    return `
        <a href="${params.data.oasFile}" target="_blank" download>
            ${params.value}
        </a>
    `;
  }

  private reloadGridData(): void {
    if (this.gridApi) {
      this.gridApi.setGridOption('datasource', this.buildDatasource());
    }
  }

  //#region  Child Modal  

  @ViewChild('modalNewPurchaseOrder') private modalNewPurchaseOrder?: ModalComponent;

  @ViewChild('modalUpdatePurchaseOrder') private modalUpdatePurchaseOrder?: ModalComponent;

  //#endregion  

  //#region Configuer Modal

  public createPurchaseOrderModalConfig: ModalConfig = {
    modalTitle: 'New Purchase Order',
    dismissButtonLabel: 'Draft',
    closeButtonLabel: 'Cancel',
    size: 'xl',
    shouldDismiss: async () => {

      const result = await this.createPurchaseOrder();
      return result;
    },
  };

  public updatePurchaseOrderModalConfig: ModalConfig = {
    modalTitle: 'Update Purchase Order',
    dismissButtonLabel: 'Update',
    closeButtonLabel: 'Cancel',
    size: 'xl',
    shouldDismiss: async () => {
      await this.createPurchaseOrder();
      return this.isModalDismissed;
    },
  };


  //#endregion 


  //#region  open 

  async loadVendorMaster(): Promise<void> {
    this.vendorMaster = [];
    this.vendorService.fatchActiveVendors().subscribe({
      next: (response) => {
        this.vendorMaster = response.data;
        console.log(this.vendorMaster);
        this.cdr.detectChanges();
        this.purchaseOrderReqDto.vendorId = 0;
        const today = new Date();
        this.purchaseOrderReqDto.purchaseOrderDate = today.toISOString().split('T')[0]; // "yyyy-MM-dd"
      },
      error: (err) => {
        console.error('Error fetching vendors Master:', err);
      },
    });
  }

  async loadMasterDepartments(): Promise<void> {
    this.departmentService.fetchDepartments().subscribe({
      next: (response) => {
        this.masterDepartment = response.data;
        this.cdr.detectChanges();
        this.purchaseOrderReqDto.departmentId = 0;
      },
      error: (err) => {
        console.error('Error fetching master Departments:', err);
      },
    });
  }

  async loadPurchaseOrderTypes(): Promise<void> {
    this.purchaseService.fetchPurchaseOrderTypes().subscribe({
      next: (response) => {
        this.masterPurchaseOrderType = response.data;
        this.cdr.detectChanges();
        this.purchaseOrderReqDto.orderType = 0;
      },
      error: (err) => {
        console.error('Error fetching purchase Order Type:', err);
      },
    });
  }

  async CreatePO() {
    this.purchaseOrderDetailsDto = [];
    this.scopeOfWorkDtos = [];
    this.loadDefaultTerms();
    if (this.modalNewPurchaseOrder) {
      const interval = setInterval(() => {
        const warningBox = document.querySelector('.cke_notification_warning');
        if (warningBox) {
          warningBox.remove(); // removes the alert box
          clearInterval(interval); // stop checking once removed
        }
      }, 0);
      await this.modalNewPurchaseOrder.open();
    }
  }

  //#endregion

  resetFormData(): void {
    this.purchaseOrderReqDto = new PurchaseOrderReqDto();

    // Set dropdowns and defaults explicitly
    this.purchaseOrderReqDto.vendorId = 0;
    this.purchaseOrderReqDto.departmentId = 0;
    this.purchaseOrderReqDto.status = '';
    this.purchaseOrderReqDto.orderType = 0;
    this.purchaseOrderReqDto.purchaseOrderDate = new Date().toISOString().split('T')[0];

    // Reset table details
    this.purchaseOrderDetailsDto = [];
    this.scopeOfWorkDtos = [];
    this.loadDefaultTerms();
    this.cdr.detectChanges(); // Force update if needed
  }



  //#region purchase order

  public async createPurchaseOrder(): Promise<boolean> {

    try {
      if (!this.purchaseOrderReqDto.vendorId || this.purchaseOrderReqDto.vendorId === 0) {
        this.tostr.error('Vendor Name is required', 'Validation Error');
        return false;
      }

      if (this.purchaseOrderReqDto.orderType === 0) {
        this.tostr.error('Please add at least one Purchase Order Detail', 'Validation Error');
        return false;
      }

      // if (!this.purchaseOrderReqDto.shippingAddress || this.purchaseOrderReqDto.shippingAddress === '') {
      //   this.tostr.error('Shipping Address is required', 'Validation Error');
      //   return false;
      // }

      // if (!this.purchaseOrderReqDto.billingAddress || this.purchaseOrderReqDto.billingAddress === '') {
      //   this.tostr.error('Billing Address is required', 'Validation Error');
      //   return false;
      // }

      // if (!this.purchaseOrderReqDto.oasCode || this.purchaseOrderReqDto.oasCode.trim() === '') {
      //   this.tostr.error('OAS Code is required', 'Validation Error');
      //   return false;
      // }



      if (!this.purchaseOrderReqDto.departmentId || this.purchaseOrderReqDto.departmentId === 0) {
        this.tostr.error('Department is required', 'Validation Error');
        return false;
      }

      if (!this.purchaseOrderReqDto.reference0 || this.purchaseOrderReqDto.reference0.trim() === '') {
        this.tostr.error('Reference is required', 'Validation Error');
        return false;
      }

      if (!this.purchaseOrderReqDto.reference1 || this.purchaseOrderReqDto.reference1.trim() === '') {
        this.tostr.error('Reference 1 is required', 'Validation Error');
        return false;
      }
      this.purchaseOrderReqDto.reqstatus = 1;
      // if (this.purchaseOrderDetailsDto.length === 0) {
      //   this.tostr.error('Please add at least one Purchase Order Detail', 'Validation Error');
      //   return false;
      // }
      // Optional: Check if there is at least one purchase order detail



      this.purchaseOrderReqDto.purchaseOrderDetailsDtos = this.purchaseOrderDetailsDto;
      this.purchaseOrderReqDto.purchaseOrderTermAndConditionsDtos = this.purchaseOrderTermAndConditionsDto;
      this.purchaseOrderReqDto.scopeOfWorkDtos = this.scopeOfWorkDtos;

      console.log(this.purchaseOrderReqDto);
      const response = await this.purchaseService.createPurchaseOrder(this.purchaseOrderReqDto);
      this.isModalDismissed = response.isSucceeded;

      if (response.isSucceeded) {
        console.log('response', response);
        let file = this.fileOas?.nativeElement?.files?.[0];
        if (file) {
          const res = await this.purchaseService.uploadInventoryOASFile(file, response.data.id);
          this.fileOas.nativeElement.value = '';
        }
        this.tostr.success(response.message, 'Success!');
        this.reloadGridData();
        this.resetFormData();

        return true;
      } else {
        this.tostr.error(response.message, 'Error!');
        return false;
      }
    }
    catch (error) {
      console.error('Error return create purchase :', error);
      this.tostr.error('Failed to return create purchase', 'Error!');
      return false;
    }
  }


  //#endregion
  autoResize(event: Event): void {
    const textarea = event.target as HTMLTextAreaElement;
    textarea.style.height = 'auto';
    textarea.style.height = textarea.scrollHeight + 'px';
  }


  //#region editbutton
  public async handleOpenUpdatePOModal(purchaseOrder: IPurchaseOrder): Promise<void> {
    console.log('Opening update modal for Purchase Order:', purchaseOrder);

    try {
      const response = await firstValueFrom(this.purchaseService.fetchPODetailsById(purchaseOrder.id));
      if (response?.data) {
        this.updatePurchaseOrder = response.data;

        // Now carefully map it
        this.purchaseOrderReqDto = new PurchaseOrderReqDto();

        Object.assign(this.purchaseOrderReqDto, this.updatePurchaseOrder);

        console.log('Header Data', this.purchaseOrderReqDto);

        // Now map the nested arrays properly:  purchaseOrderDetailsDto
        this.purchaseOrderDetailsDto =
          (this.updatePurchaseOrder.purchaseOrderDetailsDtos ?? []).map(detail => Object.assign(new PurchaseOrderDetailsDto(), detail));

        console.log('Details Data', this.purchaseOrderDetailsDto);

        // Now map the nested arrays properly:  purchaseOrderTermAndConditionsDto
        this.purchaseOrderTermAndConditionsDto =
          (this.updatePurchaseOrder.purchaseOrderTermAndConditionsDtos ?? []).map(term => Object.assign(new PurchaseOrderTermAndConditionsDto(), term));

        console.log('Terma and Conditions Data', this.purchaseOrderTermAndConditionsDto);

        // Now map the nested arrays properly:  scopeOfWorkDtos
        this.scopeOfWorkDtos =
          (this.updatePurchaseOrder.scopeOfWorkDtos ?? []).map(scope => Object.assign(new ScopeOfWorkDto(), scope));

        console.log('Scope of work Data', this.scopeOfWorkDtos);

        this.cdr.detectChanges();

        if (this.modalUpdatePurchaseOrder) {
          const interval = setInterval(() => {
            const warningBox = document.querySelector('.cke_notification_warning');
            if (warningBox) {
              warningBox.remove(); // removes the alert box
              clearInterval(interval); // stop checking once removed
            }
          }, 0);
          this.modalUpdatePurchaseOrder.open();
        } else {
          console.error('Purchase modal is not available.');
        }
      } else {
        console.error('No data found for Purchase Order.');
      }
    } catch (err) {
      console.error('Error fetching purchaseOrderDetails:', err);
    }
  }
  //#endregion

  //#region delete button
  public async handleDeletePurchaseOrder(purchaseOrder: IPurchaseOrder): Promise<void> {

    const result = await Swal.fire({
      title: 'Confirm Deletion',
      text: 'This action will permanently delete the Purchase Order. Are you sure you want to proceed?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes!',
      cancelButtonColor: '#d33',
      cancelButtonText: 'No, cancel!',
    });

    if (result.isConfirmed) {
      try {
        const response = await this.purchaseService.deletePurchaseOrder(purchaseOrder.id);
        if (response.isSucceeded) {
          this.tostr.success(response.message, 'Success!');

          this.reloadGridData();
        } else {
          this.tostr.error(response.message, 'Error!');
        }
      } catch (error) {
        this.tostr.error('Failed to delete Purchase Order', 'Error!');
        console.error('Error deleting Purchase Order:', error);
      }
    }
  }
  //#endregion


  //#region Remove delete from loop

  removePurchaseorder(indexitem: number) {
    this.purchaseOrderDetailsDto.splice(indexitem, 1);
  }

  removeScopeWork(indexitem: number) {
    this.scopeOfWorkDtos.splice(indexitem, 1);
  }

  removeTermCondition(indexitem: number) {
    this.purchaseOrderTermAndConditionsDto.splice(indexitem, 1);
  }
  //#endregion


  onpurchaseorderChange(event: Event): void {
    const selectedOrderId = Number((event.target as HTMLSelectElement).value);

    if (isNaN(selectedOrderId) || selectedOrderId <= 0) {
      console.warn("Invalid asset selection. Resetting model data.");
      return;
    }

    if (this.purchaseOrderReqDto.orderType === selectedOrderId) return; // Avoid redundant calls
    this.purchaseOrderReqDto.orderType = selectedOrderId;
    this.getPurchaseOrderCode(selectedOrderId);
  }

  getPurchaseOrderCode(orderId: number): void {
    if (!orderId || orderId <= 0) {
      console.warn("Invalid assetId:", orderId);
      return;
    }

    this.purchaseService.fatchPurchaseOrderCode(orderId).subscribe({
      next: (response) => {
        if (response?.data) {
          this.purchaseOrderReqDto.OrderPurchaseCode = response.data;
          this.cdr.detectChanges()
        } else {
          console.warn(`No Purchase Order code found for assetId: ${orderId}`);
        }
      },
      error: (err: any) => console.error("Error fetching Purchase Order code:", err),
    });
  }

  public handleNavigateToViewPage(Purchase: IPurchaseOrder): void {
    const orderCode = Purchase?.orderPurchaseCode;
    if (!orderCode) {
      console.warn('Order Purchase Code missing');
      return;
    }
    this.purchaseService.generatePoInfoPdf(orderCode).subscribe({

      next: (data: Blob) => {
        // Construct a name for the downloaded file
        // const fileName = `purchaseorderInfo_${new Date().getTime()}.pdf`;

        // Create a Blob URL from the response
        const blobUrl = URL.createObjectURL(data);

        window.open(blobUrl, '_blank');
        // Optional: Clean up memory after short delay
        setTimeout(() => URL.revokeObjectURL(blobUrl), 5000);
      },
      error: (err) => {
        console.error('Failed to open asset info PDF:', err);
      },
    });

    // if (orderPurchaseCode?.purchaseOrderNumber) {
    //   const encryptedId = this.encryption.encryptData(orderPurchaseCode.orderPurchaseCode);
    //   const baseUrl = window.location.origin;

    //   const targetUrl = `${baseUrl}/purchaseOrder/view-po?data=${encodeURIComponent(encryptedId)}`;

    //   // Open popup
    //   window.open(
    //     targetUrl,
    //     'ViewPOPopup',
    //     'width=1200,height=800,scrollbars=yes,resizable=yes'
    //   );
    // } else {
    //   console.warn('purchaseOrderNumber is missing!');
    // }
  }

  downloadPurchaseoderInventoryExcel() {
    const filters = this.gridApi.getFilterModel();
    const sorting = this.gridApi.getColumnState().filter(col => col.sort).map(col => `${col.colId} ${col.sort}`).join(',');

    this.purchaseService.exportExcelFile(sorting, filters).subscribe({
      next: (data: Blob) => {
        // Construct a name for the downloaded file
        const fileName = `PurchaseOrder_${new Date().getTime()}.xlsx`;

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
}
