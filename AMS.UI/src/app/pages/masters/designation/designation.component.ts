import { ChangeDetectorRef, Component, viewChild, ViewChild } from '@angular/core';
import { ToastrService } from 'ngx-toastr';
import { ModalComponent, ModalConfig } from 'src/app/_metronic/partials';
import Swal from 'sweetalert2';
import { DatePipe } from '@angular/common';
import { Designation } from 'src/app/models/dto/designation/designation';
import { DesignationRequestDto } from 'src/app/models/dto/designation/designationRequestDto';
import { DesignationService } from 'src/app/services/designation/designation.service';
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
} from 'ag-grid-community';
import { StatusCheckBoxComponent } from 'src/app/_metronic/partials/agGrid/status-check-box/status-check-box.component';
import { ActionButtonsComponent } from 'src/app/_metronic/partials/agGrid/action-button/action-button.component';
import { IDepartment } from 'src/app/models/dto/department/department';
import { DepartmentService } from 'src/app/services/department/department.service';
import { DesignationDepartmentRequestDto } from 'src/app/models/dto/designation/designationDepartmentRequestDto';
import { DesignationDepartmentMapping } from 'src/app/models/dto/designation/designationDepartmentMapping';

// Register required AG Grid Modules
ModuleRegistry.registerModules([RowSelectionModule, AllCommunityModule]);




@Component({
  selector: 'app-designation',

  templateUrl: './designation.component.html',
  styleUrl: './designation.component.scss'
})
export class DesignationComponent {
  //#region Properties
  activeTab: string = 'designation';

  public gridApi!: GridApi;
  gridApiDesignationDepartment!: GridApi;

  public columnDefs: ColDef[] = [
    {
      field: 'id',
      headerName: 'Actions',
      cellRenderer: ActionButtonsComponent,
      minWidth: 50,
      cellRendererParams: () => ({
        onEditModalOpen: this.handleOpenUpdateDesignationModal.bind(this),
        onItemDelete: this.handleDeleteDesignation.bind(this),
      }),
    },
    {
      field: 'name',
      headerName: 'Designation Name',
      editable: true,
      minWidth: 300,
      filter: 'agTextColumnFilter',
      filterParams: { filterOptions: ['contains'], maxNumConditions: 1 },
    },
    {
      field: 'code',
      headerName: 'Designation Code',
      minWidth: 300,
      filter: 'agTextColumnFilter',
      filterParams: { filterOptions: ['contains'], maxNumConditions: 1 },
    },
    {
      field: 'isActive',
      headerName: 'Status',
      cellRenderer: StatusCheckBoxComponent,
      minWidth: 10,
      cellRendererParams: (params: any) => ({
        onStatusToggle: this.handleUpdateDesignationStatus.bind(this),
      }),
    },
    {
      field: 'createdDate',
      headerName: 'Created Date',
      cellRenderer: (params: any) =>
        this.datepipe.transform(params.value, 'dd-MM-yyyy'),
    },
  ];

  public defaultColDef: ColDef = {
    flex: 1,
    minWidth: 100,
    filter: false,
  };

  public designationDepartmentColumnDefs: ColDef[] = [
     
    {
      field: 'departmentName',
      headerName: 'Designation',
      filter: 'agTextColumnFilter',
      filterParams: { filterOptions: ['contains'], maxNumConditions: 1 },
    },
    {
      field: 'designationName',
      headerName: 'Department',
      editable: true,
      minWidth: 500,
      filter: 'agTextColumnFilter',
      filterParams: { filterOptions: ['contains'], maxNumConditions: 1 },
    },
  ];

  public gridOptions: GridOptions = {
    rowModelType: 'infinite',
    pagination: true,
    paginationPageSize: 20,
    paginationPageSizeSelector: [10, 20, 50, 100],
    cacheBlockSize: 10,
    maxBlocksInCache: 5,
  };

  newDesignation: DesignationRequestDto = new DesignationRequestDto();
  designations: Designation[] = [];
  isDismmissed = true;
  public designationFormData: DesignationRequestDto = new DesignationRequestDto();
  masterDepartment: IDepartment[] = [];

  newdesignationDepartmentMapping: DesignationDepartmentRequestDto = new DesignationDepartmentRequestDto();
  newdesignationDepartment: DesignationDepartmentRequestDto = new DesignationDepartmentRequestDto();
  designationDepartmnets: DesignationDepartmentMapping[] = [];
  public designationDepartmentFormData: DesignationDepartmentRequestDto = new DesignationDepartmentRequestDto();
  mappedDesignations: any[] = [];

  public isModalDismissed = true;

  @ViewChild('modalUpdateDesignation') private modalUpdateDesignation?: ModalComponent;
  @ViewChild('modalCreateDesignation') private modalCreateDesignation?: ModalComponent;
  @ViewChild('modalCreateDesignationDepartment') private modalCreateDesignationDepartment?: ModalComponent;
  @ViewChild('modalUpdateDesignationDepartment') private modalUpdateDesignationDepartment?: ModalComponent;

  public createDesignationModalConfig: ModalConfig = {
    modalTitle: 'Create Designation',
    dismissButtonLabel: 'Add Designation',
    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      await this.handleCreateDesignation();
      return this.isModalDismissed;
    },
  };

  public updateDesignationModalConfig: ModalConfig = {
    modalTitle: 'Update Designation',
    dismissButtonLabel: 'Update',
    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      await this.handleCreateDesignation();
      return this.isModalDismissed;
    },
  };

  public createDesignationDepartmentModalConfig: ModalConfig = {
    modalTitle: 'Map Designation Department',
    dismissButtonLabel: 'Map Designation Department',
    closeButtonLabel: 'Cancel',
    size: 'lg',
    shouldDismiss: async () => {
      await this.handleCreateDesignationDepartmentMapping();
      return this.isModalDismissed;
    },
  };

  public updateDesignationDepartmentModalConfig: ModalConfig = {
    modalTitle: 'Update Designation Department',
    dismissButtonLabel: 'Update',
    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      await this.handleCreateDesignation();
      return this.isModalDismissed;
    },
  };
  //#endregion

  constructor(
    private cdr: ChangeDetectorRef,
    private tostr: ToastrService,
    private designationService: DesignationService,
    private datepipe: DatePipe,
    private departmentService: DepartmentService,
  ) { }

  //#region Init Methods
  async ngOnInit(): Promise<void> {
    await this.fetchDepartmentsByUserContext();
  }
  //#endregion

  //#region UI Methods
  setActiveTab(tab: string) {
    this.activeTab = tab;
  }
  //#endregion

  //#region Grid Ready Handlers
  public onGridReady(params: GridReadyEvent): void {
    this.gridApi = params.api;
    this.gridApi.setGridOption('datasource', this.buildDatasource());
  }

  public onDesignationDepartmentGridReady(params: GridReadyEvent): void {
    this.gridApiDesignationDepartment = params.api;
    this.gridApiDesignationDepartment.setGridOption('datasource', this.getDesignationDepartmentDataSource());
  }
  //#endregion

  //#region Datasource Builders
  private buildDatasource(): IDatasource {
    return {
      getRows: (params: IGetRowsParams) => {
        const pageIndex = params.startRow / (params.endRow - params.startRow);
        const pageSize = params.endRow - params.startRow;
        const filters = this.gridApi.getFilterModel();

        this.designationService
          .fetchPaginatedDesignation(pageIndex + 1, pageSize, '', filters)
          .subscribe({
            next: (response) => {
              console.log('Response Headers:', response);
              const totalItems = response.headers?.get('pagination')
                ? JSON.parse(response.headers.get('pagination')).totalItems
                : 0;
              params.successCallback(response.body, totalItems);
            },
            error: (error) => {
              console.error('Error fetching paginated department:', error);
              this.tostr.error('Failed to fetch designation');
              params.failCallback();
            },
          });
      },
    };
  }

  private getDesignationDepartmentDataSource(): IDatasource {
    return {
      getRows: (params: IGetRowsParams) => {
        const pageIndex = params.startRow / (params.endRow - params.startRow);
        const pageSize = params.endRow - params.startRow;
        const filters = this.gridApi.getFilterModel();

        this.designationService
          .fetchDepartmentDesignationPaginated(pageIndex + 1, pageSize, '', filters)
          .subscribe({
            next: (response) => {
              const totalItems = response.headers?.get('pagination')
                ? JSON.parse(response.headers.get('pagination')).totalItems
                : 0;
              params.successCallback(response.body, totalItems);
            },
            error: (error) => {
              console.error('Error fetching paginated designation Department:', error);
              this.tostr.error('Failed to fetch designation Department');
              params.failCallback();
            },
          });
      },
    };
  }
  //#endregion

  //#region Grid Reload
  private reloadGridData(): void {
    if (this.gridApi) {
      this.gridApi.setGridOption('datasource', this.buildDatasource());
    }
  }

  private reloadDesignationDepartmentGridData(): void {
    if (this.gridApiDesignationDepartment) {
      this.gridApiDesignationDepartment.setGridOption('datasource', this.getDesignationDepartmentDataSource());
    }
  }
  //#endregion

  //#region Dropdown/Event Handlers
  onDepartmentChange($event: Event): void {
    const selectedValue = Number(($event.target as HTMLSelectElement).value);
    this.getMappedDesignationByDepartment(selectedValue);
  }

  selectAll(event: Event) {
    const target = event.target as HTMLInputElement;
    const isChecked = target.checked;
    this.mappedDesignations.forEach(item => item.isSelected = isChecked);
  }
  //#endregion

  //#region Server Fetch Methods
  async fetchDepartmentsByUserContext(): Promise<void> {
    this.departmentService.fetchDepartmentsByUserContext().subscribe({
      next: (response) => {
        this.masterDepartment = response.data;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching masterBranches:', err);
      },
    });
  }


  async getMappedDesignationByDepartment(departmentId: number): Promise<void> {
    this.designationService.getMappedDesignationByDepartment(departmentId).subscribe({
      next: (response) => {
        //this.mappedDesignations = response.data;
        this.mappedDesignations = response.data.map((item: any) => ({
          ...item,
          isSelected: item.designationId > 0 // 👈 Add your new field here
        }));
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching masterBranches:', err);
      },
    });
  }
  //#endregion

  //#region Download Methods
  downloadDesignationsExcel(): void {
    this.designationService.exportDepartmentsExcelFile().subscribe({
      next: (data: Blob) => {
        const fileName = `Designations_${new Date().getTime()}.xlsx`;
        const blobUrl = URL.createObjectURL(data);
        const link = document.createElement('a');
        link.href = blobUrl;
        link.download = fileName;
        link.click();
        URL.revokeObjectURL(blobUrl);
      },
      error: (error) => {
        console.error('Error downloading Excel file:', error);
      },
    });
  }

  downloadDesignationDepartmentsExcel(): void {
    this.designationService.exportDesignationDepartmentMappingsExcelFile().subscribe({
      next: (data: Blob) => {
        const fileName = `DesignationDepartmentMapping_${new Date().getTime()}.xlsx`;
        const blobUrl = URL.createObjectURL(data);
        const link = document.createElement('a');
        link.href = blobUrl;
        link.download = fileName;
        link.click();
        URL.revokeObjectURL(blobUrl);
      },
      error: (error) => {
        console.error('Error downloading Excel file:', error);
      },
    });
  }
  //#endregion

  //#region CRUD Operations
  public async handleCreateDesignation(): Promise<boolean> {
    this.isModalDismissed = false;

    // if (this.designationFormData.code.trim().length < 2) {
    //   this.tostr.error('Department code must be at least 2 characters long.', 'Validation Error');
    //   return false;
    // }
    if (this.designationFormData.name.trim().length < 2) {
      this.tostr.error('Department name must be at least 2 characters long.', 'Validation Error');
      return false;
    }

    try {
      const response = await this.designationService.addDesignation(this.designationFormData);
      this.isModalDismissed = response.isSucceeded;

      if (response.isSucceeded) {
        this.tostr.success(response.message, 'Success!');
        this.reloadGridData();
        this.designationFormData = new DesignationRequestDto();
        return true;
      } else {
        this.tostr.error(response.message, 'Error!');
        return false;
      }
    } catch (error) {
      console.error('Error creating/updating Designation:', error);
      this.tostr.error('Failed to create/update Designation', 'Error!');
      return false;
    }
  }

  public async handleUpdateDesignationStatus(designationId: number): Promise<void> {
    try {
      const response = await this.designationService.updateStatus(designationId);
      if (response.isSucceeded) {
        this.tostr.success('Designation status updated successfully!');
      } else {
        this.tostr.error(response.message, 'Error!');
      }
    } catch (error) {
      this.tostr.error('Failed to update designation status');
      console.error('Error updating designation status:', error);
    }
  }

  public async handleDeleteDesignation(designation: Designation): Promise<void> {
    const result = await Swal.fire({
      title: 'Confirm Deletion',
      text: 'This action will permanently delete the item. Are you sure you want to proceed?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes!',
      cancelButtonColor: '#d33',
      cancelButtonText: 'No, cancel!',
    });

    if (result.isConfirmed) {
      try {
        const response = await this.designationService.deleteDesignation(designation.id);
        if (response.isSucceeded) {
          this.tostr.success(response.message, 'Success!');
          this.reloadGridData();
        } else {
          this.tostr.error(response.message, 'Error!');
        }
      } catch (error) {
        this.tostr.error('Failed to delete designation', 'Error!');
        console.error('Error deleting designation:', error);
      }
    }
  }

  public async handleCreateDesignationDepartmentMapping(): Promise<boolean> {
    this.isModalDismissed = false;

    const selectedDtos: DesignationDepartmentRequestDto[] = this.mappedDesignations
      .filter(item => item.isSelected === true)
      .map(item => new DesignationDepartmentRequestDto(item.id, Number(this.newdesignationDepartmentMapping.departmentId)));


    if (this.newdesignationDepartmentMapping.departmentId == 0) {
      this.tostr.error('Please Select Department Drop down.', 'Validation Error');
      return false;
    }
    if (selectedDtos.length == 0) {
      this.tostr.error('Please Select at least one Designation.', 'Validation Error');
      return false;
    }

    try {
      const response = await this.designationService.addDesignationDepartmentMapping(selectedDtos);
      this.isModalDismissed = response.isSucceeded;

      if (response.isSucceeded) {
        this.tostr.success(response.message, 'Success!');
        this.reloadDesignationDepartmentGridData();
        this.designationDepartmentFormData = new DesignationDepartmentRequestDto();
        return true;
      } else {
        this.tostr.error(response.message, 'Error!');
        return false;
      }
    } catch (error) {
      console.error('Error creating/updating Designation-Department:', error);
      this.tostr.error('Failed to create/update Designation-Department', 'Error!');
      return false;
    }
  }
  //#endregion




  //#region Modal Open Handlers

  public async openCreateDesignationModal(): Promise<void> {
    this.designationFormData = new DesignationRequestDto();
    if (this.modalCreateDesignation) {
      await this.modalCreateDesignation.open();
    } else {
      console.error('Create Designation modal is not available.');
    }
  }

  public async openCreateDesignationDepartmentModal(): Promise<void> {
    this.designationFormData = new DesignationRequestDto();
    if (this.modalCreateDesignationDepartment) {
      await this.modalCreateDesignationDepartment.open();
    } else {
      console.error('Create Designation Department modal is not available.');
    }
  }

  public async handleOpenUpdateDesignationModal(designation: Designation): Promise<void> {
    console.log('Opening update modal for designation:', designation);
    this.designationFormData = { ...designation };
    if (this.modalUpdateDesignation) {
      await this.modalUpdateDesignation.open();
    } else {
      console.error('Update modal is not available.');
    }
  }

  public async handleOpenUpdateDesignationDepartmentModal(designation: Designation): Promise<void> {
    console.log('Opening update modal for designation department:', designation);
    this.designationFormData = { ...designation };
    if (this.modalUpdateDesignationDepartment) {
      await this.modalUpdateDesignationDepartment.open();
    } else {
      console.error('Update modal is not available.');
    }
  }

  //#endregion
}


// export class DesignationComponent {



//   activeTab: string = 'designation'; // Default tab


//   setActiveTab(tab: string) {
//     this.activeTab = tab;
//   }

//   /**
//   * AG Grid API reference, set after onGridReady.
//   */
//   public gridApi!: GridApi;
//   gridApiDesignationDepartment!: GridApi;


//   public columnDefs: ColDef[] = [
//     {
//       field: 'id',
//       headerName: 'Actions',
//       cellRenderer: ActionButtonsComponent,
//       minWidth: 50,
//       cellRendererParams: () => ({
//         onEditModalOpen: this.handleOpenUpdateDesignationModal.bind(this),
//         onItemDelete: this.handleDeleteDesignation.bind(this),
//       }),
//     },
//     {
//       field: 'name',
//       headerName: 'Designation Name',
//       editable: true,
//       minWidth: 300,
//       filter: 'agTextColumnFilter',
//       filterParams: { filterOptions: ['contains'], maxNumConditions: 1 },
//     },
//     {
//       field: 'code',
//       headerName: 'Designation Code',
//       minWidth: 300,
//       filter: 'agTextColumnFilter',
//       filterParams: { filterOptions: ['contains'], maxNumConditions: 1 },
//     },

//     {
//       field: 'isActive',
//       headerName: 'Status',
//       cellRenderer: StatusCheckBoxComponent,
//       minWidth: 10,
//       cellRendererParams: (params: any) => ({
//         onStatusToggle: this.handleUpdateDesignationStatus.bind(this),
//       }),
//     },
//     {
//       field: 'createdDate',
//       headerName: 'Created Date',
//       cellRenderer: (params: any) =>
//         this.datepipe.transform(params.value, 'dd-MM-yyyy'),
//     },
//   ];

//   /**
//    * Default column definitions for the AG Grid.
//    */
//   public defaultColDef: ColDef = {
//     flex: 1,
//     minWidth: 100,
//     filter: false,
//   };


//   public designationDepartmentColumnDefs: ColDef[] = [
//     {
//       field: 'id',
//       headerName: 'Actions',
//       cellRenderer: ActionButtonsComponent,
//       minWidth: 50,
//       cellRendererParams: () => ({
//         onEditModalOpen: this.handleOpenUpdateDesignationDepartmentModal.bind(this),
//         onItemDelete: this.handleDeleteDesignation.bind(this),
//       }),
//     },
//     {
//       field: 'departmentName',
//       headerName: 'Designation',
//       filter: 'agTextColumnFilter',
//       filterParams: { filterOptions: ['contains'], maxNumConditions: 1 },
//     },
//     {
//       field: 'designationName',
//       headerName: 'Department',
//       editable: true,
//       minWidth: 500,
//       filter: 'agTextColumnFilter',
//       filterParams: { filterOptions: ['contains'], maxNumConditions: 1 },
//     },
//   ];

//   /**
//    * Global grid options.
//    */
//   public gridOptions: GridOptions = {
//     rowModelType: 'infinite',
//     pagination: true,
//     paginationPageSize: 20,
//     paginationPageSizeSelector: [10, 20, 50, 100],
//     cacheBlockSize: 10,
//     maxBlocksInCache: 5,
//   };

//   /**
//  * Lifecycle hook triggered after AG Grid is initialized.
//  * Sets up the datasource for infinite scrolling.
//  */
//   public onGridReady(params: GridReadyEvent): void {
//     this.gridApi = params.api;
//     this.gridApi.setGridOption('datasource', this.buildDatasource());
//   }

//   /**
// * Builds the datasource for infinite scrolling.
// * This function is called on grid init and after certain updates.
// */
//   private buildDatasource(): IDatasource {
//     return {
//       getRows: (params: IGetRowsParams) => {
//         const pageIndex = params.startRow / (params.endRow - params.startRow);
//         const pageSize = params.endRow - params.startRow;
//         const filters = this.gridApi.getFilterModel();

//         this.designationService
//           .fetchPaginatedDesignation(pageIndex + 1, pageSize, '', filters)
//           .subscribe({
//             next: (response) => {
//               const totalItems = response.headers?.get('pagination')
//                 ? JSON.parse(response.headers.get('pagination')).totalItems
//                 : 0;
//               params.successCallback(response.body, totalItems);
//             },
//             error: (error) => {
//               console.error('Error fetching paginated department:', error);
//               this.tostr.error('Failed to fetch designation');
//               params.failCallback();
//             },
//           });
//       },
//     };
//   }

//   /**
// * Rebuilds the datasource to reload the grid data.
// */
//   private reloadGridData(): void {
//     if (this.gridApi) {
//       this.gridApi.setGridOption('datasource', this.buildDatasource());
//     }
//   }



//   public onDesignationDepartmentGridReady(params: GridReadyEvent): void {
//     this.gridApiDesignationDepartment = params.api;
//     this.gridApiDesignationDepartment.setGridOption('datasource', this.getDesignationDepartmentDataSource());
//   }


//   private getDesignationDepartmentDataSource(): IDatasource {
//     return {
//       getRows: (params: IGetRowsParams) => {
//         const pageIndex = params.startRow / (params.endRow - params.startRow);
//         const pageSize = params.endRow - params.startRow;
//         const filters = this.gridApi.getFilterModel();

//         this.designationService
//           .fetchDepartmentDesignationPaginated(pageIndex + 1, pageSize, '', filters)
//           .subscribe({
//             next: (response) => {
//               const totalItems = response.headers?.get('pagination')
//                 ? JSON.parse(response.headers.get('pagination')).totalItems
//                 : 0;
//               params.successCallback(response.body, totalItems);
//             },
//             error: (error) => {
//               console.error('Error fetching paginated designation Department:', error);
//               this.tostr.error('Failed to fetch designation Department');
//               params.failCallback();
//             },
//           });
//       },
//     };
//   }


//   private reloadDesignationDepartmentGridData(): void {
//     if (this.gridApiDesignationDepartment) {
//       this.gridApiDesignationDepartment.setGridOption('datasource', this.getDesignationDepartmentDataSource());
//     }
//   }



//   newDesignation: DesignationRequestDto = new DesignationRequestDto();
//   designations: Designation[] = [];
//   isDismmissed = true;
//   public designationFormData: DesignationRequestDto = new DesignationRequestDto();
//   masterDesignation: Designation[] = [];
//   masterDepartment: IDepartment[] = [];

//   newdesignationDepartmentMapping: DesignationDepartmentRequestDto = new DesignationDepartmentRequestDto();
//   newdesignationDepartment: DesignationDepartmentRequestDto = new DesignationDepartmentRequestDto();
//   designationDepartmnets: DesignationDepartmentMapping[] = [];

//   public designationDepartmentFormData: DesignationDepartmentRequestDto = new DesignationDepartmentRequestDto();

//   async ngOnInit(): Promise<void> {
//     await this.fetchDepartmentsByUserContext();   // this code is for  load the MasterDepartments.
//     await this.loadMasterDesignations(); // this code is for  load the MasterDesignations.

//   }


//   /**
//    * Flag to control modal dismissal in `shouldDismiss`.
//   */
//   public isModalDismissed = true;

//   /**
//  * Modal reference for updating a department.
//  */
//   @ViewChild('modalUpdateDesignation') private modalUpdateDesignation?: ModalComponent;

//   @ViewChild('modalCreateDesignation') private modalCreateDesignation?: ModalComponent;


//   @ViewChild('modalCreateDesignationDepartment') private modalCreateDesignationDepartment?: ModalComponent;

//   @ViewChild('modalUpdateDesignationDepartment') private modalUpdateDesignationDepartment?: ModalComponent;


//   /**
// * Modal config for creating a Designation.
// */
//   public createDesignationModalConfig: ModalConfig = {
//     modalTitle: 'Create Designation',
//     dismissButtonLabel: 'Add Designation',
//     closeButtonLabel: 'Cancel',
//     size: 'md',
//     shouldDismiss: async () => {
//       await this.handleCreateDesignation();
//       return this.isModalDismissed;
//     },
//   };

//   /**
//    * Modal config for updating a department.
//    */
//   public updateDesignationModalConfig: ModalConfig = {
//     modalTitle: 'Update Designation',
//     dismissButtonLabel: 'Update',
//     closeButtonLabel: 'Cancel',
//     size: 'md',
//     shouldDismiss: async () => {
//       await this.handleCreateDesignation(); // Reusing same method to create/update
//       return this.isModalDismissed;
//     },
//   };

//   /**
//     * Modal config for creating a Designation.
//     */
//   public createDesignationDepartmentModalConfig: ModalConfig = {
//     modalTitle: 'Map Designation Department',
//     dismissButtonLabel: 'Map Designation Department',
//     closeButtonLabel: 'Cancel',
//     size: 'lg',
//     shouldDismiss: async () => {
//       await this.handleCreateDesignationDepartmentMapping();
//       return this.isModalDismissed;
//     },
//   };

//   public updateDesignationDepartmentModalConfig: ModalConfig = {

//     modalTitle: 'Update Designation Department',
//     dismissButtonLabel: 'Update',
//     closeButtonLabel: 'Cancel',
//     size: 'md',
//     shouldDismiss: async () => {
//       await this.handleCreateDesignation(); // Reusing same method to create/update
//       return this.isModalDismissed;
//     },
//   }

//   constructor(
//     private cdr: ChangeDetectorRef,
//     private tostr: ToastrService,
//     private designationService: DesignationService,
//     private datepipe: DatePipe,
//     private departmentService: DepartmentService,
//   ) { }



//   //#region for Designation Department grid


//   // public onDesignationDepartmentGridReady(params: GridReadyEventnt):void{
//   //   this.gridApi = params.api;
//   //   this.gridApi.setGridOption('datasource', this.buildDatasource());

//   // }


//   //#endregion

//   // =========================================================================
//   // =======================    MODAL HANDLERS   ==============================
//   // =========================================================================


//   /**
//    * Opens the create-designation modal (resets form data).
//    */
//   public async openCreateDesignationModal(): Promise<void> {
//     this.designationFormData = new DesignationRequestDto();
//     if (this.modalCreateDesignation) {
//       await this.modalCreateDesignation.open();
//     } else {
//       console.error('Create Designation modal is not available.');
//     }
//   }


//   public async handleOpenUpdateDesignationModal(designation: Designation): Promise<void> {
//     console.log('Opening update modal for designation:', designation);
//     this.designationFormData = { ...designation };
//     if (this.modalUpdateDesignation) {
//       await this.modalUpdateDesignation.open();
//     } else {
//       console.error('Update modal is not available.');
//     }
//   }

//   public async openCreateDesignationDepartmentModal(): Promise<void> {
//     this.designationFormData = new DesignationRequestDto();
//     if (this.modalCreateDesignationDepartment) {
//       await this.modalCreateDesignationDepartment.open();
//     } else {
//       console.error('Create Designation Department modal is not available.');
//     }
//   }

//   public async handleOpenUpdateDesignationDepartmentModal(designation: Designation): Promise<void> {
//     console.log('Opening update modal for designation department:', designation);
//     this.designationFormData = { ...designation };
//     if (this.modalUpdateDesignationDepartment) {
//       await this.modalUpdateDesignationDepartment.open();
//     } else {
//       console.error('Update modal is not available.');
//     }
//   }


//   // =========================================================================
//   // =======================     CRUD OPERATIONS     ==========================
//   // =========================================================================

//   /**
//      * Creates or Updates a department based on `departmentFormData`.
//      * Used by both create and update modals.
//      */
//   public async handleCreateDesignation(): Promise<boolean> {
//     this.isModalDismissed = false;

//     // Basic validation
//     if (this.designationFormData.code.trim().length < 2) {
//       this.tostr.error('Department code must be at least 2 characters long.', 'Validation Error');
//       return false;
//     }
//     if (this.designationFormData.name.trim().length < 2) {
//       this.tostr.error('Department name must be at least 2 characters long.', 'Validation Error');
//       return false;
//     }

//     try {
//       const response = await this.designationService.addDesignation(this.designationFormData);
//       this.isModalDismissed = response.isSucceeded;

//       if (response.isSucceeded) {
//         this.tostr.success(response.message, 'Success!');
//         // Refresh grid data
//         this.reloadGridData();

//         // Reset form data
//         this.designationFormData = new DesignationRequestDto();
//         return true;
//       } else {
//         this.tostr.error(response.message, 'Error!');
//         return false;
//       }
//     } catch (error) {
//       console.error('Error creating/updating Designation:', error);
//       this.tostr.error('Failed to create/update Designation', 'Error!');
//       return false;
//     }
//   }

//   /**
// * Updates the "isActive" status of a brand by ID.
// * @param designation The brand ID to update
// */
//   public async handleUpdateDesignationStatus(designationId: number): Promise<void> {
//     try {
//       const response = await this.designationService.updateStatus(designationId);
//       if (response.isSucceeded) {
//         this.tostr.success('Designation status updated successfully!');
//       } else {
//         this.tostr.error(response.message, 'Error!');
//       }
//     } catch (error) {
//       this.tostr.error('Failed to update designation status');
//       console.error('Error updating designation status:', error);
//     }
//   }

//   /**
//     * Deletes a department from the server.
//     * @param designation The department to delete
//     */

//   public async handleDeleteDesignation(designation: Designation): Promise<void> {
//     const result = await Swal.fire({
//       title: 'Confirm Deletion',
//       text: 'This action will permanently delete the item. Are you sure you want to proceed?',
//       icon: 'warning',
//       showCancelButton: true,
//       confirmButtonText: 'Yes!',
//       cancelButtonColor: '#d33',
//       cancelButtonText: 'No, cancel!',
//     });

//     if (result.isConfirmed) {
//       try {
//         const response = await this.designationService.deleteDesignation(designation.id);
//         if (response.isSucceeded) {
//           this.tostr.success(response.message, 'Success!');
//           // Refresh grid data
//           this.reloadGridData();
//         } else {
//           this.tostr.error(response.message, 'Error!');
//         }
//       } catch (error) {
//         this.tostr.error('Failed to delete designation', 'Error!');
//         console.error('Error deleting designation:', error);
//       }
//     }
//   }

//   downloadDesignationsExcel(): void {
//     this.designationService.exportDepartmentsExcelFile().subscribe({
//       next: (data: Blob) => {
//         // Construct a name for the downloaded file
//         const fileName = `Designations_${new Date().getTime()}.xlsx`;

//         // Create a Blob URL from the response
//         const blobUrl = URL.createObjectURL(data);

//         // Create a hidden anchor element and trigger the download
//         const link = document.createElement('a');
//         link.href = blobUrl;
//         link.download = fileName;
//         link.click();

//         // Clean up memory
//         URL.revokeObjectURL(blobUrl);
//       },
//       error: (error) => {
//         console.error('Error downloading Excel file:', error);
//       },
//     });
//   }

//   async fetchDepartmentsByUserContext(): Promise<void> {
//     this.departmentService.fetchDepartmentsByUserContext().subscribe({
//       next: (response) => {
//         this.masterDepartment = response.data;
//         this.cdr.detectChanges();
//       },
//       error: (err) => {
//         console.error('Error fetching masterBranches:', err);
//       },
//     });
//   }



//   async loadMasterDesignations(): Promise<void> {
//     this.designationService.fetchDesignations().subscribe({
//       next: (response) => {
//         this.masterDesignation = response.data;
//         this.cdr.detectChanges();
//       },
//       error: (err) => {
//         console.error('Error fetching masterBranches:', err);
//       },
//     });
//   }

//   mappedDesignations: any[] = [];
//   async getMappedDesignationByDepartment(departmentId: number): Promise<void> {
//     this.designationService.getMappedDesignationByDepartment(departmentId).subscribe({
//       next: (response) => {
//         this.mappedDesignations = response.data;
//         console.log('Mapped Designations:', this.mappedDesignations);
//         this.cdr.detectChanges();
//       },
//       error: (err) => {
//         console.error('Error fetching masterBranches:', err);
//       },
//     });
//   }

//   // Designation Department Mapping Code
//   public async handleCreateDesignationDepartmentMapping(): Promise<boolean> {
//     this.isModalDismissed = false;

//     if (this.newdesignationDepartmentMapping.designationId == 0) {
//       this.tostr.error('Please Select Designation Drop down.', 'Validation Error');
//       return false;
//     }

//     if (this.newdesignationDepartmentMapping.departmentId == 0) {
//       this.tostr.error('Please Select Department Drop down.', 'Validation Error');
//       return false;
//     }

//     try {
//       const response = await this.designationService.addDesignationDepartmentMapping(this.newdesignationDepartmentMapping);
//       this.isModalDismissed = response.isSucceeded;

//       if (response.isSucceeded) {
//         this.tostr.success(response.message, 'Success!');
//         // Refresh grid data
//         this.reloadGridData();

//         // Reset form data
//         this.designationDepartmentFormData = new DesignationDepartmentRequestDto();
//         return true;
//       } else {
//         this.tostr.error(response.message, 'Error!');
//         return false;
//       }
//     } catch (error) {
//       console.error('Error creating/updating Designation-Department:', error);
//       this.tostr.error('Failed to create/update Designation-Department', 'Error!');
//       return false;
//     }
//     return true;
//   }

//   downloadDesignationDepartmentsExcel(): void {

//     this.designationService.exportDesignationDepartmentMappingsExcelFile().subscribe({
//       next: (data: Blob) => {
//         // Construct a name for the downloaded file
//         const fileName = `DesignationDepartmentMapping_${new Date().getTime()}.xlsx`;

//         // Create a Blob URL from the response
//         const blobUrl = URL.createObjectURL(data);

//         // Create a hidden anchor element and trigger the download
//         const link = document.createElement('a');
//         link.href = blobUrl;
//         link.download = fileName;
//         link.click();

//         // Clean up memory
//         URL.revokeObjectURL(blobUrl);
//       },
//       error: (error) => {
//         console.error('Error downloading Excel file:', error);
//       },
//     });

//   }
//   onDepartmentChange($event: Event): void {
//     const selectedValue = Number(($event.target as HTMLSelectElement).value);
//     console.log('Selected Department ID:', selectedValue);

//     // You can call a method with this value
//     this.getMappedDesignationByDepartment(selectedValue);
//   }
// selectAll(event: Event) {
//   const target = event.target as HTMLInputElement;
//   const isChecked = target.checked;
//   this.mappedDesignations.forEach(item => item.selected = isChecked);
// }
// }
