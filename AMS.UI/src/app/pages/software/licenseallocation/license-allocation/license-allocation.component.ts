import { Component } from '@angular/core';
import { DatePipe } from '@angular/common';
import { ChangeDetectorRef, ElementRef, QueryList, ViewChild, ViewChildren } from '@angular/core';
import { ToastrService } from 'ngx-toastr';
import { ActivatedRoute } from '@angular/router';
import { DataEncryptionService } from 'src/app/services/shared/data-encryption.service';
import { SoftwareInventoriesService } from 'src/app/services/softwareInventories/softwareInventories.service';
import { LicenseAllocationRequestDto } from 'src/app/models/dto/licenseAllocation/license-allocation-requestDto';
import { ILicenseAllocationView } from 'src/app/models/dto/licenseAllocation/license-allocationView';
import { SearchUserDto } from 'src/app/models/dto/users/searchUserDto';
import { debounceTime, distinctUntilChanged, filter, Subject, switchMap } from 'rxjs';
import { UsersService } from 'src/app/services/users/Users.service';
import { TypeaheadMatch } from 'ngx-bootstrap/typeahead';
import { AssetAllocationRequestDto } from 'src/app/models/dto/allocation/asset-allocation-request.dto';
import { ILicenceType } from 'src/app/models/dto/licenseAllocation/licenseType';
import { ITransactionType } from 'src/app/models/dto/licenseAllocation/transactionType';
import { AssetInventoryReturnView } from 'src/app/models/dto/asset-return/asset-anventory-return-view.dto';
import { TransactionService } from 'src/app/services/transaction/transaction.service';
import { SelectesAssetAccessory } from 'src/app/models/dto/tranfer/selectes-asset-accessory.dto';




@Component({
  selector: 'app-license-allocation',
  templateUrl: './license-allocation.component.html',
  styleUrl: './license-allocation.component.scss'
})
export class LicenseAllocationComponent {

    public isModalDismissed = true;

    searchTerm$ = new Subject<string>();
    searchUserDto: SearchUserDto[] = [];
    selectedUserObj: SearchUserDto = new SearchUserDto();
    selectedUser: string = '';
    licenseType : ILicenceType[] =[];
    transactionType : ITransactionType[] =[];
    assetsInventory: AssetInventoryReturnView[] = [];
    selectedTransactionId: number | null = null;

 selectedAssetAccessories: SelectesAssetAccessory[] = [];

//#region 
    viewLicesenceallocation: ILicenseAllocationView = {} as ILicenseAllocationView;
    licenseAllocation:LicenseAllocationRequestDto = new LicenseAllocationRequestDto();
//#endregion


  constructor(
      private tostr: ToastrService,
      private datePipe: DatePipe,
      private cdr: ChangeDetectorRef,
      private route: ActivatedRoute,
      private encryption: DataEncryptionService,
      private allocationService : SoftwareInventoriesService,
      private userService: UsersService,
       private transactionService: TransactionService,
     
    ) {  this.setupSearch(); }


   // #region Lifecycle Hooks
  ngOnInit() {
    this.subscribeToQueryParams();
    this.loadLicenseMaster();
    this.loadTransactionMaster();
  }
  // #endregion

  //#region  view license Information

  private subscribeToQueryParams(): void {
    this.route.queryParams.subscribe(params => {
      const encryptedId = params['id'];
      console.log(encryptedId);
      if (encryptedId) {
        const decryptedId = this.encryption.decryptData(encryptedId);
        console.log(decryptedId);
        this.licenseAllocation.softwareId = decryptedId;
        console.log('softwareid',decryptedId);
        if (decryptedId === null) {
          console.log(encryptedId);
          this.tostr.error('Data could not be tampered with encryption error', 'Validation Error');
          this.cdr.detectChanges();
          return;
        }
         this.getLicenceById(decryptedId);
      }
    });
  }

  private getLicenceById(id: number): void {
    this.licenseAllocation.softwareId=0;
    this.allocationService.fetchLicenseById(id).subscribe({
      next: (response) => {
        this.viewLicesenceallocation = response.data;
        this.licenseAllocation.softwareId =this.viewLicesenceallocation.softwareModelId;
        console.log('this.viewLicesenceallocation',this.viewLicesenceallocation);
        this.cdr.detectChanges();
      },
      error: () => this.tostr.error('Data could not be tampered with API error', 'Validation Error')
    });
  }
  //#endregion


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
      this.licenseAllocation.userId = event.item.id;
      this.getUserAssetsEligibleForReturn(event.item.id);
      console.log('Selected User:', event.item);
       
    }

      public getUserAssetsEligibleForReturn(userId: number): void {
    this.transactionService.fetchUserAssetsEligibleForLicense(userId).subscribe({
      next: (response) => {
        if (response?.data) {
          this.assetsInventory = response.data.map((item: AssetInventoryReturnView) => ({
            ...item,
            selected: false,
          }));
          this.cdr.detectChanges();
        } else {
          console.warn(`No department asset code found for assetId: ${userId}`);
        }
      },
      error: (err) => console.error('Error fetching department asset code:', err),
    });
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

    private fetchUsersBySearch(searchText: string): void {
      this.userService.fatchActiveUsersBySearch(searchText).subscribe({
        next: (response) => this.handleSearchResponse(response),
        error: (err) => console.error('Error fetching users:', err)
      });
    }


    
  toggleAssetSelection(type: string = 'Asset', assetId: number, event: Event): void {
    const checkbox = event.target as HTMLInputElement;
    const isChecked = checkbox.checked;

    if (isChecked) {
      const exists = this.selectedAssetAccessories = [{ transactionId: assetId, type }];
      if (!exists) {
        this.selectedAssetAccessories.push({ transactionId: assetId, type });
      }
    } else {
      this.removeAssetSelection(assetId, type);
    }
  }

    removeAssetSelection(assetId: number, type: string): void {
    this.selectedAssetAccessories = this.selectedAssetAccessories.filter(
      item => !(item.transactionId === assetId && item.type === type)
    );

    const checkboxes = document.querySelectorAll(`input[type="checkbox"][value="${assetId}"]`);
    checkboxes.forEach((checkbox) => {
      (checkbox as HTMLInputElement).checked = false;
    });
  }
  isAccessorySelected(id: number, type: string): boolean {
    return this.selectedAssetAccessories.some(item => item.transactionId === id && item.type === type);
  }

  isDisabled(transactionId: number, type: string): boolean {
  // Disable all other rows if something is selected
  return this.isAnySelected() && !this.isAccessorySelected(transactionId, type);
}

isAnySelected(): boolean {
  return this.selectedAssetAccessories.length > 0;
}

    private handleSearchResponse(response: any): void {
      if (response.data?.length > 0) {
        this.searchUserDto = response.data.map((user: any, index: number) => ({
          ...user,
          fullName: `${index + 1}. ${user.employeeCode} || ${user.workdayId} | ${user.firstName} ${user.lastName} | ${user.userName} | ${user.department} | ${user.branch} | ${user.location || ''}`
      }));
      } else {
        this.tostr.error('No user found.', 'Validation Error');
        this.searchUserDto = [];
      }
      this.cdr.detectChanges();
    }

    async loadLicenseMaster(): Promise<void> {
      this.licenseType = [];
      this.allocationService.fetchLicenseType().subscribe({
        next: (response) => {
          this.licenseType = response.data;
          console.log(this.licenseType)
          this.cdr.detectChanges();
        },
        error: (err) => {
          console.error('Error fetching license Master:', err);
        },
      });
    }

    async loadTransactionMaster(): Promise<void> {
      this.transactionType = [];
      this.allocationService.fetchTransactionType().subscribe({
        next: (response) => {
          this.transactionType = response.data;
          console.log(this.licenseType)
          this.cdr.detectChanges();
        },
        error: (err) => {
          console.error('Error fetching transaction Master:', err);
        },
      });
    }

    async allocateLicense(): Promise<boolean> {
        this.isModalDismissed = false;

       if (!this.licenseAllocation.userId) {
    this.tostr.error('Please select User for allocation', 'Validation Error');
    return false;
  }

  // ✅ Check if Accessories list is empty
  if (!this.selectedAssetAccessories || this.selectedAssetAccessories.length === 0) {
    this.tostr.error('Please select at least one Asset Accessory for allocation', 'Validation Error');
    return false;
  }

  // ✅ Check if any transactionId is blank/null
  const invalidAccessory = this.selectedAssetAccessories.some(item => !item.transactionId);
  if (invalidAccessory) {
    this.tostr.error('Each Asset Accessory must have a valid Transaction Id', 'Validation Error');
    return false;
  }
        this.licenseAllocation = {
          softwareId:this.viewLicesenceallocation.id,
          softwarename:this.viewLicesenceallocation.softwareName,
      userId: this.selectedUserObj.id,
      assignedDate: this.licenseAllocation.assignedDate,
      remarks: this.licenseAllocation.remarks,
      selectedAssetAccessories: this.selectedAssetAccessories.map(item => ({
        transactionId: item.transactionId,
        type: item.type,
      }))
    };
   
       
        try {
          const response = await this.allocationService.allocateUserLicence(this.licenseAllocation);
          this.isModalDismissed = response.isSucceeded;
    
          if (response.isSucceeded) {
            this.tostr.success(response.message, 'Success!');
    
        
            return true;
    
          } else {
            this.tostr.error(response.message, 'Error');
            return false;
          }
        } catch (error) {
          console.error('Error creating/updating user:', error);
          this.tostr.error('Failed to create/update user', 'Error!');
          return false;
        }
      }

}
