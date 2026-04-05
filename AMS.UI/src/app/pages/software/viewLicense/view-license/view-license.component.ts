import { DatePipe } from '@angular/common';
import { ChangeDetectorRef, Component, ViewChild} from '@angular/core';
import {
  AllCommunityModule, ColDef,
  GridApi, GridOptions, GridReadyEvent,
  IDatasource, IGetRowsParams, ModuleRegistry, RowSelectionModule, themeBalham
} from 'ag-grid-community';
import { ToastrService } from 'ngx-toastr';
import { SoftwareInventoriesService } from 'src/app/services/softwareInventories/softwareInventories.service';
import { IUserLicenseView } from 'src/app/models/dto/licenseView/Return/userLicenseView';
import { LicenceReturnActionButtonComponent } from 'src/app/_metronic/partials/agGrid/license-return-action-button/license-return-action-button.component';
import { ModalComponent,ModalConfig } from 'src/app/_metronic/partials';
import { UserLicenceRequestDto } from 'src/app/models/dto/licenseView/userLicenceRequestDto';

ModuleRegistry.registerModules([RowSelectionModule, AllCommunityModule]);

@Component({
  selector: 'app-view-license',
  templateUrl: './view-license.component.html',
  styleUrl: './view-license.component.scss'
})
export class ViewLicenseComponent {

  public theme = themeBalham;
  public rowHeight = 30;
  public isModalDismissed = true;

  userTransaction:IUserLicenseView[];
  userLicenceView: UserLicenceRequestDto = new UserLicenceRequestDto();
  

  @ViewChild('modalViewLicence') private modalViewLicence: ModalComponent | undefined;

  @ViewChild('modalReturnLicence') private modalReturnLicence: ModalComponent | undefined;


  modalViewLicenceConfig: ModalConfig = {
    modalTitle: 'View User Licence',
    dismissButtonLabel: 'View ',
    closeButtonLabel: 'Cancel',
    size: 'xl',
    shouldDismiss: async () => {
      // await this.handleCreateUser();
      console.log('Checking if dismiss is allowed... for Users');
      return this.isModalDismissed;
    },
  };

  modalReturnLicenceConfig: ModalConfig = {
    modalTitle: 'Return User Licence',
    dismissButtonLabel: 'Return  Licence',
    closeButtonLabel: 'Cancel',
    size: 'xl',
    shouldDismiss: async () => {
      await this.handleReturnUserLicense();
      console.log('Checking if dismiss is allowed... for Users');
      return this.isModalDismissed;
    },
  };



  constructor(
    private tostr: ToastrService,
    private datePipe: DatePipe,
    private cdr: ChangeDetectorRef,
    private softwareinventoryServices: SoftwareInventoriesService,
    
  ) { }


  // ngOnInit(): void {
  //   this.loadOrgnizationMaster();

  // }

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
           width: 75,
           cellRenderer: LicenceReturnActionButtonComponent,
           cellRendererParams: (params: any) => ({
              onViewModalOpen: this.handleOpenViewModal.bind(this),
              onReturn: this.handleReturnClick.bind(this),
           }),
         },
    { field: 'transactionType', editable: true, width: 150 },
    { field: 'organizationName', editable: true, width: 150 },
    { field: 'departmentName', editable: true, width: 150 },
    { field: 'remark', editable: true, width: 150 },
    { field: 'systemCode', editable: true, width: 150 },
    { field: 'sapCode', editable: true, width: 150 },
    { field: 'adminAssetCode', editable: true, width: 150 },
    { field: 'departmentAssetCode', editable: true, width: 150 },
    { field: 'licenceNumber', editable: true, width: 150 },
    { field: 'userName', editable: true, width: 150 }
   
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
        // const sorting = this.gridApi.getColumnState().filter(col => col.sort).map(col => `${col.colId} ${col.sort}`).join(',');

        console.log('Grid Requested Rows:', {
          startRow: params.startRow,
          endRow: params.endRow,
          pageIndex: pageIndex + 1,
          pageSize,
          filters,
        });

        this.softwareinventoryServices
          .fetchPaginatedUserLicenseTransaction(pageIndex + 1, pageSize, '', filters)
          .subscribe({
            next: (response) => {
              const totalItems = response.headers?.get('pagination')
                ? JSON.parse(response.headers.get('pagination')).totalItems
                : 0;
              params.successCallback(response.body, totalItems);
            },
            error: (error) => {
              console.error('Error fetching paginated user license  Transaction:', error);
              this.tostr.error('Failed to fetch user');
              params.failCallback();
            },
          });
      }
    };
  }


  private reloadGridData(): void {
    if (this.gridApi) {
      this.gridApi.setGridOption('datasource', this.buildDatasource());
    }
  }

   public async handleOpenViewModal(viewUserLicence: IUserLicenseView): Promise<void> {
    console.log('Opening update modal for view User Licence:', viewUserLicence);

    this.userLicenceView = { ...viewUserLicence };


    if(this.modalViewLicence){
        await this.modalViewLicence.open();
    }else{
      console.error("View Modal is not avilable");
    }

   }


   public async handleReturnClick(viewUserLicence: IUserLicenseView): Promise<void> {

    console.log('Opening  modal for Return User Licence:', viewUserLicence);

    this.userLicenceView = { ...viewUserLicence };
    this.userLicenceView.remark='';

    console.log(this.userLicenceView);

    if(this.modalReturnLicence){
      await this.modalReturnLicence.open();
     }else
     {
      console.error("Return Modal is not avilable");
     }
   }

   public async handleReturnUserLicense(): Promise<boolean> {
       try {
        
          if(!this.userLicenceView.remark){
            this.tostr.error('Please enter remark', 'Validation Error');
            return false;
          }

         const response = await this.softwareinventoryServices.returnUserLicese(this.userLicenceView);
         this.isModalDismissed = response.isSucceeded;
   
         if (response.isSucceeded) {
           this.tostr.success(response.message, 'Success!');
           this.reloadGridData();
           this.userLicenceView = new UserLicenceRequestDto();
           return true;
         } else {
           this.tostr.error(response.message, 'Error!');
           return false;
         }
       }
       catch (error) {
         console.error('Error return user license:', error);
         this.tostr.error('Failed to return user license', 'Error!');
         return false;
       }
     }
}
