import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { AssetInventoryView } from 'src/app/models/dto/assets/asset-inventory-view.dto';
import { AssetService } from 'src/app/services/assets/asset.service';
import { DataEncryptionService } from 'src/app/services/shared/data-encryption.service';
import { SearchUserDto } from 'src/app/models/dto/users/searchUserDto';
import { debounceTime, distinctUntilChanged, filter, Subject, switchMap } from 'rxjs';
import { TypeaheadMatch } from 'ngx-bootstrap/typeahead';
import { ToastrService } from 'ngx-toastr';
import { UsersService } from 'src/app/services/users/Users.service';
import { AvailableAccessories } from 'src/app/models/dto/accessories/available-accessories.dto';
import { AccessoryService } from 'src/app/services/accessories/accessory.service';
import { MasterDataService } from 'src/app/services/shared/master-data.service';
import { CriteriaJustification } from 'src/app/models/dto/masterData/criteria-justification.dto';
import { AssetAge } from 'src/app/models/dto/masterData/asset-age.dto';
import { AssetAllocationRequestDto } from 'src/app/models/dto/allocation/asset-allocation-request.dto';
import { TransactionService } from 'src/app/services/transaction/transaction.service';
import Swal from 'sweetalert2';
import { AvailablSoftware } from 'src/app/models/dto/softwareInventories/available-softwaredto';
import { SoftwareInventoriesService } from 'src/app/services/softwareInventories/softwareInventories.service';

@Component({
  selector: 'app-asset-allocation',
  templateUrl: './asset-allocation.component.html',
  styleUrl: './asset-allocation.component.scss'
})
export class AssetAllocationComponent {

  // #region Properties

  selectedItems: any[] = [];
  softwareselectedItems: any[] = [];
  availableFilterText: string = '';
  availableSoftwareFilterText: string = '';
  selectedFilterText: string = '';
  selectedSoftwareFilterText: string = '';
  originalOrder: Map<number, number> = new Map();

  accessories: AvailableAccessories[] = [];
  software: AvailablSoftware[] = [];
  selectedDate: Date = new Date();
  criteriaJustification: CriteriaJustification[] = [];
  assetAge: AssetAge[] = [];
  assetAllocationPayload: AssetAllocationRequestDto = new AssetAllocationRequestDto();


  searchTerm$ = new Subject<string>();
  searchUserDto: SearchUserDto[] = [];
  selectedUserObj: SearchUserDto = new SearchUserDto();
  selectedUser: string = '';
  asset: AssetInventoryView = {} as AssetInventoryView;
  // #endregion

  // #region Constructor
  constructor(
    private toastr: ToastrService,
    private route: ActivatedRoute,
    private encryption: DataEncryptionService,
    private assetService: AssetService,
    private accessoryService: AccessoryService,
    private softwareService: SoftwareInventoriesService,
    private userService: UsersService,
    private cdr: ChangeDetectorRef,
    private masterData: MasterDataService,
    private assetTransaction: TransactionService,

  ) {
    this.getAvailableAccessories();
    //this.getAvailableSoftware();
    this.setupSearch();
  }
  // #endregion

  // #region Lifecycle Hooks
  ngOnInit() {

    this.subscribeToQueryParams();
    this.getAssetAges();
    this.getCriteriaJustifications();
  }
  // #endregion

  // #region Item Movement Methods
  moveToSelected(item?: any): void {
    if (item) {
      this.selectedItems.push(item);
      this.accessories = this.accessories.filter(i => i.id !== item.id);
    } else {
      this.selectedItems = [...this.selectedItems, ...this.accessories];
      this.accessories = [];
    }
    this.cdr.detectChanges();
  }

  moveToSelectedSoftware(item?: any): void {
    if (item) {
      this.softwareselectedItems.push(item);
      this.software = this.software.filter(i => i.id !== item.id);
    } else {
      this.softwareselectedItems = [...this.softwareselectedItems, ...this.software];
      this.software = [];
    }
    this.cdr.detectChanges();
  }

  moveToAvailable(item?: any): void {
    if (item) {
      this.restoreItemToOriginalPosition(item);
      this.selectedItems = this.selectedItems.filter(i => i.id !== item.id);
    } else {
      this.selectedItems.forEach(i => this.restoreItemToOriginalPosition(i));
      this.selectedItems = [];
    }
    this.cdr.detectChanges();
  }

  moveToAvailableSoftware(item?: any): void {
    if (item) {
      this.restoreItemToOriginalPositionSoftware(item);
      this.softwareselectedItems = this.softwareselectedItems.filter(i => i.id !== item.id);
    } else {
      this.softwareselectedItems.forEach(i => this.restoreItemToOriginalPositionSoftware(i));
      this.softwareselectedItems = [];
    }
    this.cdr.detectChanges();
  }
  // #endregion

  // #region Filtering Methods
  filteredAvailableItems(): any[] {
    return this.accessories.filter(item =>
      item.accessory?.toLowerCase().includes(this.availableFilterText.toLowerCase())
    );
  }

  filteredSoftwareAvailableItems(): any[] {
    return this.software.filter(item =>
      item.softwareName?.toLowerCase().includes(this.availableSoftwareFilterText.toLowerCase())
    );
  }


  filteredSelectedItems(): any[] {
    return this.selectedItems.filter(item =>
      item.accessory?.toLowerCase().includes(this.selectedFilterText.toLowerCase())
    );
  }

  filteredSoftwareSelectedItems(): any[] {
    return this.softwareselectedItems.filter(item => {
      const search = this.selectedSoftwareFilterText.toLowerCase();
      return (
        item.softwareName?.toLowerCase().includes(search) ||
        item.invoiceNumber?.toLowerCase().includes(search)
      );
    });
  }
  // #endregion

  // #region Search and User Selection
  onSearch(event: Event): void {
    const searchText = (event.target as HTMLInputElement).value.trim();
    if (searchText.length < 2) {
      this.searchUserDto = [];
      return;
    }
    this.fetchUsersBySearch(searchText);
  }

  onSelect(event: TypeaheadMatch): void {
    this.selectedUser = event.item.userName;
    this.selectedUserObj = event.item;
    this.assetAllocationPayload.userId = event.item.id;
    console.log('Selected User:', event.item);
  }

  private setupSearch(): void {
    this.searchTerm$.pipe(
      debounceTime(400),
      distinctUntilChanged(),
      filter(text => text.length >= 2),
      switchMap(searchText => this.userService.fatchActiveUsersBySearch(searchText))
    ).subscribe({
      next: (response) => this.handleSearchResponse(response),
      error: (err) => console.error('Error fetching users:', err)
    });
  }
  // #endregion

  // #region Data Fetching Methods
  private getAssetById(id: number): void {
    this.assetService.fetchAssetById(id).subscribe({
      next: (response) => {
        this.asset = response.data;
        this.cdr.detectChanges();
      },
      error: () => this.toastr.error('Data could not be tampered with', 'Validation Error')
    });
  }

  private getAvailableAccessories(): void {
    this.accessoryService.fetchAvailableAccessories().subscribe({
      next: (response) => {
        this.accessories = response?.data || [];
        console.log(this.accessories);
        this.initializeOriginalOrder();
        this.cdr.detectChanges();
      },
      error: (err) => console.error('Error fetching accessories:', err)
    });
  }

  private getAvailableSoftware(): void {
    this.softwareService.fetchAvailableSoftware().subscribe({
      next: (response) => {
        this.software = response?.data || [];
        console.log(this.software);
        this.initializeOriginalOrder();
        this.cdr.detectChanges();
      },
      error: (err) => console.error('Error fetching accessories:', err)
    });
  }
  // #endregion

  // #region Helper Methods
  private initializeOriginalOrder(): void {
    this.accessories.forEach((item, index) => this.originalOrder.set(item.id, index));
  }

  private restoreItemToOriginalPosition(item: any): void {
    const originalIndex = this.originalOrder.get(item.id);
    if (originalIndex !== undefined) {
      this.accessories.splice(originalIndex, 0, item);
    } else {
      this.accessories.push(item);
    }
  }

  private restoreItemToOriginalPositionSoftware(item: any): void {
    const originalIndex = this.originalOrder.get(item.id);
    if (originalIndex !== undefined) {
      this.software.splice(originalIndex, 0, item);
    } else {
      this.software.push(item);
    }
  }

  private subscribeToQueryParams(): void {
    this.route.queryParams.subscribe(params => {
      const encryptedId = params['id'];
      if (encryptedId) {
        const decryptedId = this.encryption.decryptData(encryptedId);
        this.assetAllocationPayload.assetId = decryptedId;
        if (decryptedId === null) {
          this.toastr.error('Data could not be tampered with', 'Validation Error');
          this.cdr.detectChanges();
          return;
        }
        this.getAssetById(decryptedId);
      }
    });
  }

  private fetchUsersBySearch(searchText: string): void {
    this.userService.fatchActiveUsersBySearch(searchText).subscribe({
      next: (response) => this.handleSearchResponse(response),
      error: (err) => console.error('Error fetching users:', err)
    });
  }

  private handleSearchResponse(response: any): void {
    if (response.data?.length > 0) {
      this.searchUserDto = response.data.map((user: any, index: number) => ({
        ...user,
        fullName: `${index + 1}. ${user.employeeCode} || ${user.workdayId} | ${user.firstName} ${user.lastName} | ${user.userName} | ${user.department} | ${user.branch} | ${user.location || ''}`
      }));
      // this.searchUserDto = response.data.map((user: any) => ({
      //   ...user,
      //   fullName: `${index + 1}. ${user.employeeCode} || ${user.workdayId} | ${user.firstName} ${user.lastName} | ${user.userName} | ${user.department} | ${user.branch} | ${user.location || ''}`
      // }));
    } else {
      this.toastr.error('No user found.', 'Validation Error');
      this.searchUserDto = [];
    }
    this.cdr.detectChanges();
  }
  // #endregion


  //#region Master Data Fetching
  async getAssetAges(): Promise<void> {
    this.masterData.fetchAssetAges().subscribe({
      next: (response) => {
        this.assetAge = response.data;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching type:', err);
      },
    });
  }

  async getCriteriaJustifications(): Promise<void> {
    this.masterData.fetchCriteriaJustifications().subscribe({
      next: (response) => {
        this.criteriaJustification = response.data;
        this.cdr.detectChanges();

      },
      error: (err) => {
        console.error('Error fetching type:', err);
      },
    });
  }
  //#endregion


  async assetAllocation() {
    this.assetAllocationPayload.accessoriesIds = this.selectedItems.map(i => i.id);
    this.assetAllocationPayload.softwareIds = this.softwareselectedItems.map(i => i.id);
    // Validate asset allocation payload
    if (!this.validateAssetAllocationPayload()) {
      return;
    }
    console.log('Asset Allocation Payload:', this.assetAllocationPayload);
    const date = new Date(this.assetAllocationPayload.assignedDate);
    this.assetAllocationPayload.assignedDate = date.toLocaleString('sv-SE', { timeZone: 'Asia/Kolkata' }).replace(' ', 'T');
    // Output: "2025-08-31T23:59:59"
    const allocationDate = new Date(this.assetAllocationPayload.assignedDate)
      .toLocaleDateString('en-GB', { day: '2-digit', month: 'short', year: 'numeric' });
    console.log('Asset Allocation Payload:', this.assetAllocationPayload);
    // Base Swal HTML
    let htmlMessage = `
    <div style="font-size:14px; line-height:1.6; text-align:left;">
      Do you want to allocate to the selected user on 
      <br><b style="color:#d9534f; font-size:15px;">${allocationDate}</b>?
    </div>
  `;

    // 🔥 If no accessories → Add this message in SAME Swal
    if (!this.assetAllocationPayload.accessoriesIds || this.assetAllocationPayload.accessoriesIds.length === 0) {
      htmlMessage = `
      <div style="font-size:15px; color:#d9534f; margin-bottom:8px;">
        ⚠ Accessory not selected
      </div>
    ` + htmlMessage;
    }
    const result = await Swal.fire({
      title: 'Are you sure?',
      html: htmlMessage,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes',
      cancelButtonText: 'Cancel',
    });
    if (result.isConfirmed) {
      const response = await this.assetTransaction.userAssetAllocation(this.assetAllocationPayload);
      if (response.isSucceeded) {
        this.toastr.success(response.message, 'Success!');
      } else {
        this.toastr.error(response.message, 'Error!');
      }
    }
  }

  // Validation method for asset allocation request
  validateAssetAllocationPayload(): boolean {
    if (!this.assetAllocationPayload.assetId || this.assetAllocationPayload.assetId <= 0) {
      this.toastr.error('Please select a valid asset.', 'Validation Error!');
      return false;
    }
    if (!this.assetAllocationPayload.userId || this.assetAllocationPayload.userId === '') {
      this.toastr.error('User ID is required.', 'Validation Error!');
      return false;
    }
    // if (this.assetAllocationPayload.isDataCardEligible === -1) {
    //   this.toastr.error('Please specify Data Card eligibility.', 'Validation Error!');
    //   return false;
    // }

    return true;
  }



}
