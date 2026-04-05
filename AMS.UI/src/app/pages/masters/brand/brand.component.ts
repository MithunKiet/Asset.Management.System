import { Component, ViewChild } from '@angular/core';
import { DatePipe } from '@angular/common';
import { ToastrService } from 'ngx-toastr';
import { ModalComponent, ModalConfig } from 'src/app/_metronic/partials';
import { Brand } from 'src/app/models/dto/brands/brand';
import { BrandRequestDto } from 'src/app/models/dto/brands/brandRequestDto';
import { BrandService } from 'src/app/services/brand/brand.service';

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
import Swal from 'sweetalert2';

// Register required AG Grid Modules
ModuleRegistry.registerModules([RowSelectionModule, AllCommunityModule]);

/**
 * Manages the list, creation, update, and deletion of Brand entities.
 */
@Component({
  selector: 'app-brand',
  templateUrl: './brand.component.html',
  styleUrls: ['./brand.component.scss'],
})
export class BrandComponent {
  /**
   * AG Grid API reference, set after onGridReady.
   */
  public gridApi!: GridApi;

  /**
   * Column definitions for the AG Grid.
   */
  public columnDefs: ColDef[] = [
    {
      field: 'id',
      headerName: 'Actions',
      cellRenderer: ActionButtonsComponent,
      minWidth: 50,
      cellRendererParams: () => ({
        onEditModalOpen: this.handleOpenUpdateBrandModal.bind(this),
        onItemDelete: this.handleDeleteBrand.bind(this),
      }),
    },
    {
      field: 'name',
      editable: true,
      minWidth: 500,
      filter: 'agTextColumnFilter',
      filterParams: { filterOptions: ['contains'], maxNumConditions: 1 },
    },
    {
      field: 'isActive',
      headerName: 'Status',
      cellRenderer: StatusCheckBoxComponent,
      minWidth: 10,
      cellRendererParams: (params: any) => ({
        onStatusToggle: this.handleUpdateBrandStatus.bind(this),
      }),
    },
    {
      field: 'createdDate',
      headerName: 'Created Date',
      cellRenderer: (params: any) =>
        this.datePipe.transform(params.value, 'dd-MM-yyyy'),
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

  /**
   * Holds data for creating or updating a brand.
   */
  public brandFormData: BrandRequestDto = new BrandRequestDto();

  /**
   * Flag to control modal dismissal in `shouldDismiss`.
   */
  public isModalDismissed = true;

  /**
   * Modal reference for creating a brand.
   */
  @ViewChild('modalCreateBrand') private modalCreateBrand?: ModalComponent;

  /**
   * Modal reference for updating a brand.
   */
  @ViewChild('modalUpdateBrand') private modalUpdateBrand?: ModalComponent;

  /**
   * Modal config for creating a brand.
   */
  public createBrandModalConfig: ModalConfig = {
    modalTitle: 'Create Brand',
    dismissButtonLabel: 'Add Brand',
    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      await this.handleCreateBrand();
      return this.isModalDismissed;
    },
  };

  /**
   * Modal config for updating a brand.
   */
  public updateBrandModalConfig: ModalConfig = {
    modalTitle: 'Update Brand',
    dismissButtonLabel: 'Update',
    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      await this.handleCreateBrand(); // Reusing same method to create/update
      return this.isModalDismissed;
    },
  };

  /**
   * Constructor for dependency injection.
   */
  constructor(
    private toastr: ToastrService,
    private brandService: BrandService,
    private datePipe: DatePipe
  ) { }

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

        this.brandService
          .fetchPaginatedBrands(pageIndex + 1, pageSize, '', filters)
          .subscribe({
            next: (response) => {
              const totalItems = response.headers?.get('pagination')
                ? JSON.parse(response.headers.get('pagination')).totalItems
                : 0;
              params.successCallback(response.body, totalItems);
            },
            error: (error) => {
              console.error('Error fetching paginated brands:', error);
              this.toastr.error('Failed to fetch brands');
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
   * Opens the create-brand modal (resets form data).
   */
  public async openCreateBrandModal(): Promise<void> {
    this.brandFormData = new BrandRequestDto();
    if (this.modalCreateBrand) {
      await this.modalCreateBrand.open();
    } else {
      console.error('Create Brand modal is not available.');
    }
  }

  /**
   * Opens the update-brand modal and pre-fills data.
   * @param brand The brand to be updated
   */
  public async handleOpenUpdateBrandModal(brand: Brand): Promise<void> {
    console.log('Opening update modal for brand:', brand);
    this.brandFormData = { ...brand };
    if (this.modalUpdateBrand) {
      await this.modalUpdateBrand.open();
    } else {
      console.error('Update modal is not available.');
    }
  }

  // =========================================================================
  // =======================     CRUD OPERATIONS     ==========================
  // =========================================================================

  /**
   * Creates or Updates a brand based on `brandFormData`.
   * Used by both create and update modals.
   */
  public async handleCreateBrand(): Promise<boolean> {
    this.isModalDismissed = false;

    // Basic validation
    if (this.brandFormData.code.trim().length < 2) {
      this.toastr.error('Brand code must be at least 2 characters long.', 'Validation Error');
      return false;
    }
    if (this.brandFormData.name.trim().length < 2) {
      this.toastr.error('Brand name must be at least 2 characters long.', 'Validation Error');
      return false;
    }

    try {
      const response = await this.brandService.addBrands(this.brandFormData);
      this.isModalDismissed = response.isSucceeded;

      if (response.isSucceeded) {
        this.toastr.success(response.message, 'Success!');
        // Refresh grid data
        this.reloadGridData();

        // Reset form data
        this.brandFormData = new BrandRequestDto();
        return true;
      } else {
        this.toastr.error(response.message, 'Error!');
        return false;
      }
    } catch (error) {
      console.error('Error creating/updating brand:', error);
      this.toastr.error('Failed to create/update brand', 'Error!');
      return false;
    }
  }

  /**
   * Updates the "isActive" status of a brand by ID.
   * @param brandId The brand ID to update
   */
  public async handleUpdateBrandStatus(brandId: number): Promise<void> {
    try {
      const response = await this.brandService.updateStatus(brandId);
      if (response.isSucceeded) {
        this.toastr.success('Brand status updated successfully!');
      } else {
        this.toastr.error(response.message, 'Error!');
      }
    } catch (error) {
      this.toastr.error('Failed to update brand status');
      console.error('Error updating brand status:', error);
    }
  }

  /**
   * Deletes a brand from the server.
   * @param brand The brand to delete
   */
  public async handleDeleteBrand(brand: Brand): Promise<void> {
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
        const response = await this.brandService.delete(brand.id);
        if (response.isSucceeded) {
          this.toastr.success(response.message, 'Success!');
          // Refresh grid data
          this.reloadGridData();
        } else {
          this.toastr.error(response.message, 'Error!');
        }
      } catch (error) {
        this.toastr.error('Failed to delete brand', 'Error!');
        console.error('Error deleting brand:', error);
      }
    }
  }


  downloadBrandsExcel(): void {
    this.brandService.exportBrandsExcelFile().subscribe({
      next: (data: Blob) => {
        // Construct a name for the downloaded file
        const fileName = `Brands_${new Date().getTime()}.xlsx`;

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
