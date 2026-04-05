import { ChangeDetectorRef, Component } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { TypeaheadMatch } from 'ngx-bootstrap/typeahead';
import { ToastrService } from 'ngx-toastr';
import { debounceTime, distinctUntilChanged, filter, Subject, switchMap } from 'rxjs';
import { DatacardAllocationRequestDto } from 'src/app/models/dto/allocation/datacard-allocation-request.dto';
import { ViewDatacardInventoryView } from 'src/app/models/dto/datacard/datacard-view.dto';
import { DataCardDto } from 'src/app/models/dto/datacard/datacardDto';
import { SearchUserDto } from 'src/app/models/dto/users/searchUserDto';
import { DatacardService } from 'src/app/services/datacard/datacard.service';
import { DataEncryptionService } from 'src/app/services/shared/data-encryption.service';
import { MasterDataService } from 'src/app/services/shared/master-data.service';
import { TransactionService } from 'src/app/services/transaction/transaction.service';
import { UsersService } from 'src/app/services/users/Users.service';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-datacard-allocation',
  templateUrl: './datacard-allocation.component.html',
  styleUrl: './datacard-allocation.component.scss'
})
export class DatacardAllocationComponent {

  selectedItems: any[] = [];
  availableFilterText: string = '';
  selectedFilterText: string = '';
  originalOrder: Map<number, number> = new Map();
  datacardAllocationPayload: DatacardAllocationRequestDto = new DatacardAllocationRequestDto();
  datacard: ViewDatacardInventoryView = {} as ViewDatacardInventoryView;
  searchTerm$ = new Subject<string>();
  searchUserDto: SearchUserDto[] = [];
  selectedUserObj: SearchUserDto = new SearchUserDto();
  selectedUser: string = '';

  // #region Constructor
  constructor(
    private toastr: ToastrService,
    private route: ActivatedRoute,
    private encryption: DataEncryptionService,
    private datacardService: DatacardService,
    private userService: UsersService,
    private cdr: ChangeDetectorRef,
    private masterData: MasterDataService,
    private assetTransaction: TransactionService,

  ) {
    //this.getAvailableAccessories();

    this.setupSearch();
  }
  // #endregion
  ngOnInit() {
  
    this.subscribeToQueryParams();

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

  private subscribeToQueryParams(): void {
    this.route.queryParams.subscribe(params => {
      const encryptedId = params['id'];
      if (encryptedId) {
        const decryptedId = this.encryption.decryptData(encryptedId);
        this.datacardAllocationPayload.datacardId = decryptedId;
        if (decryptedId === null) {
          this.toastr.error('Data could not be tampered with', 'Validation Error');
          this.cdr.detectChanges();
          return;
        }
        this.getAssetById(decryptedId);
      }
    });
  }

  private getAssetById(id: number): void {
    this.datacardService.fetchdatacardById(id).subscribe({
      next: (response: any) => {
        this.datacard = response.data;
        this.cdr.detectChanges();
      },
      error: () => this.toastr.error('Data could not be tampered with', 'Validation Error')
    });
  }

  onSearch(event: Event): void {
    const searchText = (event.target as HTMLInputElement).value.trim();
    if (searchText.length < 2) {
      this.searchUserDto = [];
      return;
    }
    this.fetchUsersBySearch(searchText);
  }

  private fetchUsersBySearch(searchText: string): void {
    this.userService.fatchActiveUsersBySearch(searchText).subscribe({
      next: (response) => this.handleSearchResponse(response),
      error: (err) => console.error('Error fetching users:', err)
    });
  }

  onSelect(event: TypeaheadMatch): void {
    this.selectedUser = event.item.userName;
    this.selectedUserObj = event.item;
    this.datacardAllocationPayload.userId = event.item.id;
    console.log('Selected User:', event.item);
  }

    async assetAllocation() {
      
      // Validate asset allocation payload
      if (!this.validateAssetAllocationPayload()) {
        return;
      }
      console.log('Asset Allocation Payload:', this.datacardAllocationPayload);
      const result = await Swal.fire({
        title: 'Are you sure?',
        text: 'Do you want to allocate to selected user?',
        icon: 'warning',
        showCancelButton: true,
        confirmButtonText: 'Yes',
        cancelButtonText: 'Cancel',
      });
      if (result.isConfirmed) {
        const response = await this.assetTransaction.userDatacardAllocation(this.datacardAllocationPayload);
        if (response.isSucceeded) {
          this.toastr.success(response.message, 'Success!');
          //this.assetAllocationPayload = new AssetAllocationRequestDto();
        } else {
          this.toastr.error(response.message, 'Error!');
        }
      }
    }

    validateAssetAllocationPayload(): boolean {
    if (!this.datacardAllocationPayload.datacardId || this.datacardAllocationPayload.datacardId <= 0) {
      this.toastr.error('Please select a valid asset.', 'Validation Error!');
      return false;
    }
    if (!this.datacardAllocationPayload.userId || this.datacardAllocationPayload.userId === '') {
      this.toastr.error('User ID is required.', 'Validation Error!');
      return false;
    }
    return true;
  }
}
