import { Component } from '@angular/core';
import { ChangeDetectorRef, ViewChild } from '@angular/core';
import { ToastrService } from 'ngx-toastr';
import { DatePipe } from '@angular/common';
import { ModalComponent, ModalConfig } from 'src/app/_metronic/partials';
import Swal from 'sweetalert2';
import { Location } from 'src/app/models/dto/location/location';
import { IBranch } from 'src/app/models/dto/branch/branch';
import { LocationRequestDto } from 'src/app/models/dto/location/locationRequestDto';
import { LocationBranchMapping } from 'src/app/models/dto/location/locationBranchMapping';
import { LocationBranchRequestDto } from 'src/app/models/dto/location/locationBranchRequestDto';
import { LocationService } from 'src/app/services/locations/location.service';
import { BranchService } from 'src/app/services/branches/branch.service';
import { StatusCheckBoxComponent } from 'src/app/_metronic/partials/agGrid/status-check-box/status-check-box.component';
import { ActionButtonsComponent } from 'src/app/_metronic/partials/agGrid/action-button/action-button.component';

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



// Register required AG Grid Modules
ModuleRegistry.registerModules([RowSelectionModule, AllCommunityModule]);

@Component({
  selector: 'app-location',
  templateUrl: './location.component.html',
  styleUrl: './location.component.scss'
})
export class LocationComponent {
  mappedLocations: any[] = [];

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
        onEditModalOpen: this.handleOpenUpdateLocationModal.bind(this),
        onItemDelete: this.handleDeleteLocation.bind(this),
      }),
    },
    {
      field: 'code',
      filter: 'agTextColumnFilter',
      filterParams: { filterOptions: ['contains'], maxNumConditions: 1 },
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
        onStatusToggle: this.handleUpdateLocationStatus.bind(this),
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

  newLocation: LocationRequestDto = new LocationRequestDto();
  locations: Location[] = [];
  masterBranchs: IBranch[] = [];
  masterLocations: Location[] = [];
  newlocationBranchMappingFormData: LocationBranchRequestDto = new LocationBranchRequestDto();
 

  isDismmissed = true;
  locationBranchs: LocationBranchMapping[] = [];

  //code for modal Pop-Up data binding //

  modelFormData = {
    brandId: 0,    // Ensure this property exists
    locationId: 0,  // Ensure this property exists
  };

  public locationFormData: LocationRequestDto = new LocationRequestDto();

  /**
 * Flag to control modal dismissal in `shouldDismiss`.
*/
  public isModalDismissed = true;

  /**
     * Modal reference for updating a locations.
     */
  @ViewChild('modalUpdateLocation') private modalUpdateLocation?: ModalComponent;

  @ViewChild('modalCreateLocation') private modalCreateLocation?: ModalComponent;

  @ViewChild('modalCreateLocationBranch') private modalCreateLocationBranch?: ModalComponent;


  async ngOnInit(): Promise<void> {
    await this.loadMasterBranchs();   // this code is for  load the MasterBranchs.
    await this.loadMasterLocations(); // this code is for  load the MasterLocations.
  }
  /**
* Modal config for creating a locations.
*/
  public createLocationModalConfig: ModalConfig = {
    modalTitle: 'Create Location',
    dismissButtonLabel: 'Add Location',
    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      await this.handleCreateLocation();
      return this.isModalDismissed;
    },
  };

  /**
  * Modal config for updating a location.
  */
  public updateLocationModalConfig: ModalConfig = {
    modalTitle: 'Update Location',
    dismissButtonLabel: 'Update',
    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      await this.handleCreateLocation(); // Reusing same method to create/update
      return this.isModalDismissed;
    },
  };

  /**
  * Modal config for Location Branch Mapping.
  */
  public createLocationBranchModalConfig: ModalConfig = {

    modalTitle: 'Map Location and Branch',
    dismissButtonLabel: 'Map Location Branch',
    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      await this.handleCreateLocationBranchMapping(); // used for mapping of location branch mapping.
      return this.isModalDismissed;
    },
  };

  constructor(
    private cdr: ChangeDetectorRef,
    private tostr: ToastrService,
    private locationService: LocationService,
    private datepipe: DatePipe,
    private branchService: BranchService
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

        this.locationService
          .fetchPaginatedLocation(pageIndex + 1, pageSize, '', filters)
          .subscribe({
            next: (response) => {
              const totalItems = response.headers?.get('pagination')
                ? JSON.parse(response.headers.get('pagination')).totalItems
                : 0;
              params.successCallback(response.body, totalItems);
            },
            error: (error) => {
              console.error('Error fetching paginated location:', error);
              this.tostr.error('Failed to fetch location');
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
    * Opens the create-locations modal (resets form data).
  */
  public async openCreateLocationModal(): Promise<void> {
    this.locationFormData = new LocationRequestDto();
    if (this.modalCreateLocation) {
      await this.modalCreateLocation.open();
    } else {
      console.error('Create Location modal is not available.');
    }
  }

  /**
    * Opens the update-locations modal and pre-fills data.
     * @param locations The locations to be updated
  */
  public async handleOpenUpdateLocationModal(location: Location): Promise<void> {
    console.log('Opening update modal for location:', location);
    this.locationFormData = { ...location };
    if (this.modalUpdateLocation) {
      await this.modalUpdateLocation.open();
    } else {
      console.error('Update modal is not available.');
    }
  }


  /**
   * Opens the Branch-locations modal .
   * @param locations The locations to be updated
   */
  public async openBranchLocationMappingModal(): Promise<void> {
    console.log('Opening Location Branch mapping modal:', location);

    if (this.modalCreateLocationBranch) {
      await this.modalCreateLocationBranch.open();
    } else {
      console.error('Location Branch Mapping modal is not available.');
    }
  }

  // =========================================================================
  // =======================     CRUD OPERATIONS     ==========================
  // =========================================================================


  /**
  * Creates or Updates a locations based on `locationsFormData`.
  * Used by both create and update modals.
  */
  public async handleCreateLocation(): Promise<boolean> {
    this.isModalDismissed = false;

    // Basic validation
    if (this.locationFormData.code.trim().length < 2) {
      this.tostr.error('Location code must be at least 2 characters long.', 'Validation Error');
      return false;
    }
    if (this.locationFormData.name.trim().length < 2) {
      this.tostr.error('Location name must be at least 2 characters long.', 'Validation Error');
      return false;
    }

    try {
      const response = await this.locationService.addLocation(this.locationFormData);
      this.isModalDismissed = response.isSucceeded;

      if (response.isSucceeded) {
        this.tostr.success(response.message, 'Success!');
        // Refresh grid data
        this.reloadGridData();

        // Reset form data
        this.locationFormData = new LocationRequestDto();
        return true;
      } else {
        this.tostr.error(response.message, 'Error!');
        return false;
      }
    } catch (error) {
      console.error('Error creating/updating Location:', error);
      this.tostr.error('Failed to create/update Location', 'Error!');
      return false;
    }
  }


  /**
  * Updates the "isActive" status of a brand by ID.
  * @param locationsId The brand ID to update
  */
  public async handleUpdateLocationStatus(locationId: number): Promise<void> {
    try {
      const response = await this.locationService.updateStatus(locationId);
      if (response.isSucceeded) {
        this.tostr.success('Location status updated successfully!');
      } else {
        this.tostr.error(response.message, 'Error!');
      }
    } catch (error) {
      this.tostr.error('Failed to update location status');
      console.error('Error updating location status:', error);
    }
  }

  /**
   * Deletes a locations from the server.
   * @param locations The locations to delete
   */

  public async handleDeleteLocation(location: Location): Promise<void> {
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
        const response = await this.locationService.deleteLocation(location.id);
        if (response.isSucceeded) {
          this.tostr.success(response.message, 'Success!');
          // Refresh grid data
          this.reloadGridData();
        } else {
          this.tostr.error(response.message, 'Error!');
        }
      } catch (error) {
        this.tostr.error('Failed to delete location', 'Error!');
        console.error('Error deleting location:', error);
      }
    }
  }


  downloadLocationsExcel(): void {
    this.locationService.exportLocationssExcelFile().subscribe({
      next: (data: Blob) => {
        // Construct a name for the downloaded file
        const fileName = `Locations${new Date().getTime()}.xlsx`;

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

  // Location Branch Mapping Code

  public async handleCreateLocationBranchMapping(): Promise<boolean> {
    this.isModalDismissed = false;

    if (this.newlocationBranchMappingFormData.branchId == 0) {
      this.tostr.error('Please Select Branch Drop down.', 'Validation Error');
      return false;
    }

    if (this.newlocationBranchMappingFormData.locationId == 0) {
      this.tostr.error('Please Select Location Drop down.', 'Validation Error');
      return false;
    }

    try {
      const response = await this.locationService.addLocationBranchMapping(this.newlocationBranchMappingFormData);
      //this.isModalDismissed = response.isSucceeded;

      if (response.isSucceeded) {
        this.tostr.success(response.message, 'Success!');
        // Refresh grid data
        this.reloadGridData();

        // Reset form data
        this.locationFormData = new LocationRequestDto();
        return true;
      } else {
        this.tostr.error(response.message, 'Error!');
        return false;
      }
    } catch (error) {
      console.error('Error creating/updating Location:', error);
      this.tostr.error('Failed to create/update Location', 'Error!');
      return false;
    }
    return true;
  }

  //Load Pop Up branch Data on modal opening   
  async loadMasterBranchs(): Promise<void> {

    this.branchService.fetchBranches().subscribe({
      next: (response) => {
        this.masterBranchs = response.data;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching masterBranches:', err);
      },
    });
  }

  //Load Pop Up location Data on modal opening   
  async loadMasterLocations(): Promise<void> {

    this.masterLocations = [];

    this.locationService.fetchLocations().subscribe({
      next: (response) => {
        this.masterLocations = response.data;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching masterlocations:', err);
      },
    });
  }



    

  async getLocationsForBranch(branchId: number): Promise<void> {
    this.branchService.getLocationsForBranch(branchId).subscribe({
      next: (response) => {
        //this.mappedLocations = response.data;
        this.mappedLocations = response.data.map((item: any) => ({
          ...item,
          isSelected: item.branchId > 0 // 👈 Add your new field here
        }));
        console.log('Mapped Locations:', this.mappedLocations);
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching masterBranches:', err);
      },
    });
  }

  selectAll(event: Event) {
    const target = event.target as HTMLInputElement;
    const isChecked = target.checked;
    this.mappedLocations.forEach(item => item.isSelected = isChecked);
  }
onBranchChange($event: Event): void {
    const selectedValue = Number(($event.target as HTMLSelectElement).value);
    this.getLocationsForBranch(selectedValue);
  }

public async handleCreateDesignationDepartmentMapping(): Promise<boolean> {
    this.isModalDismissed = false;


     
    const selectedDtos: LocationBranchRequestDto[] = this.mappedLocations
      .filter(item => item.isSelected === true)
      .map(item => new LocationBranchRequestDto(item.id, Number(this.newlocationBranchMappingFormData.branchId)));


    if (this.newlocationBranchMappingFormData.branchId == 0) {
      this.tostr.error('Please Select branch.', 'Validation Error');
      return false;
    }
    if (selectedDtos.length == 0) {
      this.tostr.error('Please Select at least one Designation.', 'Validation Error');
      return false;
    }
 
     
    try {
      const response = await this.locationService.addBranchLocationMapping(selectedDtos);
      this.isModalDismissed = response.isSucceeded;

      if (response.isSucceeded) {
        this.tostr.success(response.message, 'Success!');
        //this.reloadDesignationDepartmentGridData();
        this.newlocationBranchMappingFormData = new LocationBranchRequestDto();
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



}
