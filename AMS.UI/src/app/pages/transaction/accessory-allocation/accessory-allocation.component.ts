import { DatePipe } from '@angular/common';
import { ChangeDetectorRef, Component, ViewChild } from '@angular/core';
import { TypeaheadMatch } from 'ngx-bootstrap/typeahead';
import { ToastrService } from 'ngx-toastr';
import { Subject, debounceTime, distinctUntilChanged, filter, switchMap } from 'rxjs';
import { ModalComponent, ModalConfig } from 'src/app/_metronic/partials';
import { AccessoryAllocationRequest } from 'src/app/models/dto/accessories/accessory-allocation-request.dto';
import { AvailableAccessories } from 'src/app/models/dto/accessories/available-accessories.dto';
import { AccessoryInventoryDetailReturnView } from 'src/app/models/dto/asset-return/accessory-inventory-detail-return-view.dto';
import { AssetInventoryReturnView } from 'src/app/models/dto/asset-return/asset-anventory-return-view.dto';
import { SearchUserDto } from 'src/app/models/dto/users/searchUserDto';
import { AccessoryService } from 'src/app/services/accessories/accessory.service';
import { TransactionService } from 'src/app/services/transaction/transaction.service';
import { UsersService } from 'src/app/services/users/Users.service';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-accessory-allocation',
  templateUrl: './accessory-allocation.component.html',
  styleUrl: './accessory-allocation.component.scss'
})
export class AccessoryAllocationComponent {

  clearSearch() {
    throw new Error('Method not implemented.');
  }

  // #region PROPERTIES

  // Typeahead search stream; debounced in setupSearch().
  searchTerm$ = new Subject<string>();
  searchUserDto: SearchUserDto[] = [];
  selectedUserObj: SearchUserDto = new SearchUserDto();
  selectedUser: string = '';
  selectedItems: any[] = [];
  selectedFilterText: string = '';
  availableFilterText: string = '';
  originalOrder: Map<number, number> = new Map();
  accessories: AvailableAccessories[] = [];
  allocationPayload: AccessoryAllocationRequest = new AccessoryAllocationRequest();
  accessoryInventories: AccessoryInventoryDetailReturnView[] = [];
  selectedDate: Date = new Date();

  // #endregion

  constructor(
    private toastrService: ToastrService,
    private userService: UsersService,
    private accessoryService: AccessoryService,
    private cdr: ChangeDetectorRef,
    private transactionService: TransactionService,
    private datepipe: DatePipe

  ) {
    this.getAvailableAccessories();
    this.setupSearch();
  }

  // #region USER SEARCH

  // Local search handler for the input field; enforces a minimum query length.
  public onSearch(event: Event): void {
    const searchText = (event.target as HTMLInputElement).value.trim();
    if (searchText.length < 2) {
      this.searchUserDto = [];
      return;
    }
    this.fetchUsersBySearch(searchText);
  }

  public onSelect(event: TypeaheadMatch): void {
    this.selectedUser = event.item.userName;
    this.selectedUserObj = event.item;
    this.allocationPayload.userId = event.item.id;
    this.getUserAssetsEligibleForReturn(event.item.id);
    this.getUserAccessoriesEligibleForReturn(event.item.id);
  }

  // Builds a resilient, debounced search pipeline to avoid spamming the API.
  private setupSearch(): void {
    this.searchTerm$
      .pipe(
        debounceTime(400),
        distinctUntilChanged(),
        filter((text) => text.length >= 2),
        switchMap((searchText) => this.userService.fatchActiveUsersBySearch(searchText))
      )
      .subscribe({
        next: (response) => this.handleSearchResponse(response),
        error: (err) => this.handleError('Error fetching users', err),
      });
  }

  private fetchUsersBySearch(searchText: string): void {
    this.userService.fatchActiveUsersBySearch(searchText).subscribe({
      next: (response) => this.handleSearchResponse(response),
      error: (err) => this.handleError('Error fetching users', err),
    });
  }

  private handleSearchResponse(response: any): void {
    if (response.data?.length > 0) {
      // Precompute a rich label to improve typeahead scanning.
      this.searchUserDto = response.data.map((user: any, index: number) => ({
        ...user,
        fullName: `${index + 1}. ${user.employeeCode} || ${user.workdayId} | ${user.firstName} ${user.lastName} | ${user.userName} | ${user.department} | ${user.branch} | ${user.location || ''}`,
      }));
    } else {
      this.toastrService.error('No user found.', 'Validation Error');
      this.searchUserDto = [];
    }
    this.cdr.detectChanges();
  }
  onModelChange() {
    this.selectedUserObj = new SearchUserDto();
    this.allocationPayload = new AccessoryAllocationRequest();
    this.cdr.detectChanges();
  }
  // #endregion

  // #region ACCESSORIES

  private getAvailableAccessories(): void {
    this.accessoryService.fetchAvailableAccessories().subscribe({
      next: (response) => {
        this.accessories = response?.data || [];
        this.initializeOriginalOrder();
        this.cdr.detectChanges();
      },
      error: (err) => console.error('Error fetching accessories:', err)
    });
  }

  private initializeOriginalOrder(): void {
    // Capture the initial order so we can restore items deterministically.
    this.accessories.forEach((item, index) => this.originalOrder.set(item.id, index));
  }

  private restoreItemToOriginalPosition(item: any): void {
    // Restore items to the original list order when moving back.
    const originalIndex = this.originalOrder.get(item.id);
    if (originalIndex !== undefined) {
      this.accessories.splice(originalIndex, 0, item);
    } else {
      this.accessories.push(item);
    }
  }

  moveToSelected(item?: any): void {
    if (
      this.allocationPayload.userId === undefined ||
      this.allocationPayload.userId === null
    ) {
      this.toastrService.error('Please select a user.', 'Validation Error');
      return;
    }

    if (item) {
      // Ensure the optional asset mapping field exists for the dropdown.
      if ((item as any).assetInventoryId === undefined) {
        (item as any).assetInventoryId = 0;
      }

      this.selectedItems = [...this.selectedItems, item];
      this.accessories = this.accessories.filter(
        i => i.id !== item.id
      );

    } else {
      // Bulk select uses the same asset mapping default for each accessory.
      const updatedAccessories = this.accessories.map(i => ({
        ...i,
        assetInventoryId: (i as any).assetInventoryId ?? 0
      }));

      this.selectedItems = [
        ...this.selectedItems,
        ...updatedAccessories
      ];

      this.accessories = [];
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




  filteredAvailableItems(): any[] {
    // Keep filtering logic on the client to avoid unnecessary API calls.
    const filterText = this.availableFilterText.toLowerCase();
    return this.accessories.filter(item =>
      item.accessory?.toLowerCase().includes(filterText) ||
      item.serialNumber?.toLowerCase().includes(filterText)
    );
  }

  filteredSelectedItems(): any[] {
    const filtered = this.selectedItems.filter(item =>
      item.accessory?.toLowerCase().includes(this.selectedFilterText.toLowerCase()),
    );
    return filtered;
  }






  accessoryReplacementCycleObj: any[] = [];

  async saveAllocation() {
    // Build a single mapping array for the API payload.
    this.allocationPayload.accessoryMappings = this.selectedItems.map(item => ({
      accessoryId: item.id,
      assetInventoryId: Number(item.assetInventoryId) || 0
    }));
    this.allocationPayload.assignedDate = this.selectedDate.toLocaleDateString('en-CA');

    if (!this.allocationPayload.userId) {
      this.toastrService.error('Please select a user.', 'Validation Error');
      return;
    }
    if (this.allocationPayload.accessoryMappings.length === 0) {
      this.toastrService.error('Please select at least one accessory.', 'Validation Error');
      return;
    }
    console.log('Allocation Payload:', this.allocationPayload);

    const result = await Swal.fire({
      title: 'Are you sure?',
      text: 'Do you want to allocate to selected user?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes',
      cancelButtonText: 'Cancel',
    });
    if (result.isConfirmed) {
      const response = await this.transactionService.userAccessoryAllocation(this.allocationPayload);
      if (response.isSucceeded) {
        this.toastrService.success(response.message, 'Success!');
        console.log('Allocation successful:', response);

        const targetUrl = this.buildIssueUrl(response.data.requestId);
        window.open(
          targetUrl,
          'IssueFormPopup',
          'width=1200,height=800,scrollbars=yes,resizable=yes'
        );



        this.selectedUser = '';
        this.selectedUserObj = new SearchUserDto();
        this.allocationPayload = new AccessoryAllocationRequest();
        this.selectedItems = [];
      } else {
        this.accessoryReplacementCycle?.open();
        this.accessoryReplacementCycleObj = response.data;
        console.error('Error allocating accessories:', this.accessoryReplacementCycleObj);
        this.cdr.detectChanges();
        this.toastrService.error(response.message, 'Error!');
      }



    }
  }
  public getUserAccessoriesEligibleForReturn(userId: number): void {
    this.transactionService.fetchUserAccessoriesEligibleForReturn(userId).subscribe({
      next: (response) => {
        if (response?.data) {
          this.accessoryInventories = response.data;
          this.cdr.detectChanges();
        } else {
          console.warn(`No department asset code found for assetId: ${userId}`);
        }
      },
      error: (err) => console.error('Error fetching department asset code:', err),
    });
  }



  // #endregion

  assetInventories: AssetInventoryReturnView[] = [];
  public getUserAssetsEligibleForReturn(userId: number): void {
    this.transactionService.fetchUserAssetsEligibleForReturn(userId).subscribe({
      next: (response) => {
        if (response?.data) {
          this.assetInventories = response.data;
          this.cdr.detectChanges();
        } else {
          console.warn(`No department asset code found for assetId: ${userId}`);
        }
      },
      error: (err) => console.error('Error fetching department asset code:', err),
    });
  }

  public openIssueForm(requestId?: string, event?: MouseEvent): void {
    if (event) {
      event.preventDefault();
    }
    if (!requestId) {
      this.toastrService.error('Request ID not available.', 'Validation Error');
      return;
    }

    const targetUrl = this.buildIssueUrl(requestId);
    window.open(
      targetUrl,
      'IssueFormPopup',
      'width=1200,height=800,scrollbars=yes,resizable=yes'
    );
  }

  public buildIssueUrl(requestId: string): string {
    const baseUrl = window.location.origin;
    return `${baseUrl}/it-consumables/issue?data=${encodeURIComponent(requestId)}`;
  }


  // #region ERROR HANDLING

  private handleError(message: string, error: any): void {
    console.error(`${message}:`, error);
    this.toastrService.error('An error occurred while processing your request.', 'Error');
  }

  // #endregion

  @ViewChild('accessoryReplacementCycle') private accessoryReplacementCycle?: ModalComponent;

  public accessoryReplacementModel: ModalConfig = {
    modalTitle: 'Accessory Replacement Cycle',
    hideDismissButton: () => true,
    closeButtonLabel: 'Cancel',
    size: 'lg',
    // shouldDismiss: async () => {
    //   await this.importAssetInventoryAsync();
    //   return this.isModalDismissed;
    // },
  };
}