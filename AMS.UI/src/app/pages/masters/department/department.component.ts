import { ChangeDetectorRef, Component, ViewChild } from '@angular/core';
import { ToastrService } from 'ngx-toastr';
import { DatePipe } from '@angular/common';
import { ModalComponent, ModalConfig } from 'src/app/_metronic/partials';
import Swal from 'sweetalert2';
import { DepartmentRequestDto } from 'src/app/models/dto/department/departmentRequestDto';
import { IDepartment } from 'src/app/models/dto/department/department';
import { DepartmentService } from 'src/app/services/department/department.service';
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



// Register required AG Grid Modules
ModuleRegistry.registerModules([RowSelectionModule, AllCommunityModule]);



@Component({
  selector: 'app-department',
  templateUrl: './department.component.html',
  styleUrl: './department.component.scss',
})

export class DepartmentComponent {

  /**
 * AG Grid API reference, set after onGridReady.
 */
  public gridApi!: GridApi;

  public columnDefs: ColDef[] = [
    {
      field: 'id',
      headerName: 'Actions',
      cellRenderer: ActionButtonsComponent,
      minWidth: 50,
      cellRendererParams: () => ({
        onEditModalOpen: this.handleOpenUpdateDepartmentModal.bind(this),
        onItemDelete: this.handleDeleteDepartment.bind(this),
      }),
    },
    {
      field: 'name',
      headerName: 'Department Name',
      editable: true,
      minWidth: 500,
      filter: 'agTextColumnFilter',
      filterParams: { filterOptions: ['contains'], maxNumConditions: 1 },
    },
    {
      field: 'code',
      headerName: 'Department Code',
      filter: 'agTextColumnFilter',
      filterParams: { filterOptions: ['contains'], maxNumConditions: 1 },
    },

    {
      field: 'isActive',
      headerName: 'Status',
      cellRenderer: StatusCheckBoxComponent,
      minWidth: 10,
      cellRendererParams: (params: any) => ({
        onStatusToggle: this.handleUpdateDepartmentStatus.bind(this),
      }),
    },
    {
      field: 'createdDate',
      headerName: 'Created Date',
      cellRenderer: (params: any) =>
        this.datepipe.transform(params.value, 'dd-MM-yyyy'),
    },
  ];

  /**
  * Default column definitions for the AG Grid.
  */
  public defaultColDef: ColDef = {
    flex: 1,
    minWidth: 100,
    filter: false,
  };

  /**
  * Global grid options.
  */
  public gridOptions: GridOptions = {
    rowModelType: 'infinite',
    pagination: true,
    paginationPageSize: 20,
    paginationPageSizeSelector: [10, 20, 50, 100],
    cacheBlockSize: 10,
    maxBlocksInCache: 5,
  };


  newDepartment: DepartmentRequestDto = new DepartmentRequestDto();
  departments: IDepartment[] = [];
  isDismmissed = true;

  public departmentFormData: DepartmentRequestDto = new DepartmentRequestDto();

  /**
    * Flag to control modal dismissal in `shouldDismiss`.
   */
  public isModalDismissed = true;

  /**
   * Modal reference for updating a department.
   */
  @ViewChild('modalUpdateDepartment') private modalUpdateDepartment?: ModalComponent;

  @ViewChild('modalCreateDepartment') private modalCreateDepartment?: ModalComponent;


  /**
  * Modal config for creating a Department.
  */
  public createDepartmentModalConfig: ModalConfig = {
    modalTitle: 'Create Department',
    dismissButtonLabel: 'Add Department',
    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      await this.handleCreateDepartment();
      return this.isModalDismissed;
    },
  };

  /**
  * Modal config for updating a department.
  */
  public updateDepartmentModalConfig: ModalConfig = {
    modalTitle: 'Update Department',
    dismissButtonLabel: 'Update',
    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      await this.handleCreateDepartment(); // Reusing same method to create/update
      return this.isModalDismissed;
    },
  };


  departmentsOrganizationMappingData: any[] = []; // This will hold the fetched departments with organization mapping

  constructor(
    private cdr: ChangeDetectorRef,
    private tostr: ToastrService,
    private departmentService: DepartmentService,
    private datepipe: DatePipe
  ) { }

  async ngOnInit(): Promise<void> {
    await this.fetchDepartmentsWithOrganizationMapping();   // this code is for  load the MasterDepartments.

  }
  /**
  * Lifecycle hook triggered after AG Grid is initialized.
  * Sets up the datasource for infinite scrolling.
  */
  public onGridReady(params: GridReadyEvent): void {
    this.gridApi = params.api;
    this.gridApi.setGridOption('datasource', this.buildDatasource());
  }


  /**
* Builds the datasource for infinite scrolling.
* This function is called on grid init and after certain updates.
*/
  private buildDatasource(): IDatasource {
    return {
      getRows: (params: IGetRowsParams) => {
        const pageIndex = params.startRow / (params.endRow - params.startRow);
        const pageSize = params.endRow - params.startRow;
        const filters = this.gridApi.getFilterModel();

        this.departmentService
          .fetchPaginatedDepartment(pageIndex + 1, pageSize, '', filters)
          .subscribe({
            next: (response) => {
              const totalItems = response.headers?.get('pagination')
                ? JSON.parse(response.headers.get('pagination')).totalItems
                : 0;
              params.successCallback(response.body, totalItems);
            },
            error: (error) => {
              console.error('Error fetching paginated department:', error);
              this.tostr.error('Failed to fetch department');
              params.failCallback();
            },
          });
      },
    };
  }

  /**
 * Rebuilds the datasource to reload the grid data.
 */
  private reloadGridData(): void {
    if (this.gridApi) {
      this.gridApi.setGridOption('datasource', this.buildDatasource());
    }
  }

  // =========================================================================
  // =======================    MODAL HANDLERS   ==============================
  // =========================================================================


  /**
  * Opens the create-department modal (resets form data).
  */
  public async openCreateDepartmentModal(): Promise<void> {
    this.departmentFormData = new DepartmentRequestDto();
    if (this.modalCreateDepartment) {
      await this.modalCreateDepartment.open();
    } else {
      console.error('Create Department modal is not available.');
    }
  }

  /**
   * Opens the update-department modal and pre-fills data.
   * @param department The department to be updated
   */
  public async handleOpenUpdateDepartmentModal(department: IDepartment): Promise<void> {
    console.log('Opening update modal for department:', department);
    this.departmentFormData = { ...department };
    if (this.modalUpdateDepartment) {
      await this.modalUpdateDepartment.open();
    } else {
      console.error('Update modal is not available.');
    }
  }

  // =========================================================================
  // =======================     CRUD OPERATIONS     ==========================
  // =========================================================================

  /**
   * Creates or Updates a department based on `departmentFormData`.
   * Used by both create and update modals.
   */
  public async handleCreateDepartment(): Promise<boolean> {
    this.isModalDismissed = false;

    // Basic validation
    //  if (this.departmentFormData.code.trim().length < 2) {
    //    this.tostr.error('Department code must be at least 2 characters long.', 'Validation Error');
    //    return false;
    //  }
    if (this.departmentFormData.name.trim().length < 2) {
      this.tostr.error('Department name must be at least 2 characters long.', 'Validation Error');
      return false;
    }

    try {
      const response = await this.departmentService.addDepartments(this.departmentFormData);
      this.isModalDismissed = response.isSucceeded;

      if (response.isSucceeded) {
        this.tostr.success(response.message, 'Success!');
        // Refresh grid data
        this.reloadGridData();

        // Reset form data
        this.departmentFormData = new DepartmentRequestDto();
        return true;
      } else {
        this.tostr.error(response.message, 'Error!');
        return false;
      }
    } catch (error) {
      console.error('Error creating/updating Department:', error);
      this.tostr.error('Failed to create/update Department', 'Error!');
      return false;
    }
  }

  /**
* Updates the "isActive" status of a brand by ID.
* @param departmentId The brand ID to update
*/
  public async handleUpdateDepartmentStatus(departmentId: number): Promise<void> {
    try {
      const response = await this.departmentService.updateStatus(departmentId);
      if (response.isSucceeded) {
        this.tostr.success('Department status updated successfully!');
      } else {
        this.tostr.error(response.message, 'Error!');
      }
    } catch (error) {
      this.tostr.error('Failed to update department status');
      console.error('Error updating department status:', error);
    }
  }


  /**
 * Deletes a department from the server.
 * @param department The department to delete
 */

  public async handleDeleteDepartment(department: IDepartment): Promise<void> {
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
        const response = await this.departmentService.deleteDepartment(department.id);
        if (response.isSucceeded) {
          this.tostr.success(response.message, 'Success!');
          // Refresh grid data
          this.reloadGridData();
        } else {
          this.tostr.error(response.message, 'Error!');
        }
      } catch (error) {
        this.tostr.error('Failed to delete department', 'Error!');
        console.error('Error deleting department:', error);
      }
    }
  }


  downloadDepartmentsExcel(): void {
    this.departmentService.exportDepartmentsExcelFile().subscribe({
      next: (data: Blob) => {
        // Construct a name for the downloaded file
        const fileName = `Departments_${new Date().getTime()}.xlsx`;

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
  async fetchDepartmentsWithOrganizationMapping(): Promise<void> {
    this.departmentService.fetchDepartmentsWithOrganizationMapping().subscribe({
      next: (response) => {
        this.departmentsOrganizationMappingData = response.data || [];
        console.log('Departments with organization mapping:', response.data);
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching masterBranches:', err);
      },
    });
  }


  public async mapDepartmentToOrganization(item: any): Promise<void> {


    try {
      const response = await this.departmentService.mapDepartmentToOrganization(item.id).subscribe({
        next: (response) => {
          if (response.isSucceeded) {
            this.fetchDepartmentsWithOrganizationMapping(); // Refresh the list after mapping
            this.tostr.success(response.message, 'Success');
          } else {
            this.tostr.error(response.message, 'Error');
          }
        },
        error: (err) => {
          this.tostr.error('Something went wrong while mapping.', 'Error');
        }
      });



    } catch (error) {
      console.error('Error creating/updating Department:', error);
      this.tostr.error('Failed to create/update Department', 'Error!');
    }
  }
  unmapDepartmentFromOrganization(item: any) {
    Swal.fire({
      title: 'Confirm Deletion',
      text: `This action will permanently delete the item. Are you sure you want to proceed?`,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes!',
      cancelButtonColor: "#d33",
      cancelButtonText: 'No, cancel!',
    }).then(async (result) => {
      if (result.isConfirmed) {
        const response = this.departmentService.unmapDepartmentFromOrganization(item.id).subscribe({
          next: (response) => {
            if (response.isSucceeded) {
              this.fetchDepartmentsWithOrganizationMapping(); // Refresh the list after mapping
              this.tostr.success(response.message, 'Success');
            } else {
              this.tostr.error(response.message, 'Error');
            }
          },
          error: (err) => {
            this.tostr.error('Something went wrong while mapping.', 'Error');
          }
        });
      }
    });
  }

}
