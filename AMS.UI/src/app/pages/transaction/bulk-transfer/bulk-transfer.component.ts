import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { TypeaheadMatch } from 'ngx-bootstrap/typeahead';
import { ToastrService } from 'ngx-toastr';
import { Subject } from 'rxjs';
import { AccessoryInventoryDetailReturnView } from 'src/app/models/dto/asset-return/accessory-inventory-detail-return-view.dto';
import { AssetInventoryReturnView } from 'src/app/models/dto/asset-return/asset-anventory-return-view.dto';
import { DatacardInventoryReturnView } from 'src/app/models/dto/datacard/datacard-inventory-return-view.dto';
import { SoftwareLicenseReturnView } from 'src/app/models/dto/licenseAllocation/license-allocation-return-view.dto';
import { ReturnRequest } from 'src/app/models/dto/return/return-request.dto';
import { SelectSoftware } from 'src/app/models/dto/softwareInventories/select-software-dto';
import { SoftwareInventories } from 'src/app/models/dto/softwareInventories/swInventories';


import { SelectDatacard } from 'src/app/models/dto/tranfer/select-datacard.dto';
import { SelectesAssetAccessory } from 'src/app/models/dto/tranfer/selectes-asset-accessory.dto';
import { TranferRequest } from 'src/app/models/dto/tranfer/tranfer-request.dto';
import { SearchUserDto } from 'src/app/models/dto/users/searchUserDto';
import { TransactionService } from 'src/app/services/transaction/transaction.service';
import { UsersService } from 'src/app/services/users/Users.service';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-bulk-transfer',
  templateUrl: './bulk-transfer.component.html',
  styleUrl: './bulk-transfer.component.scss'
})
export class BulkTransferComponent {
  //#region Properties
  fromUserSearch: string = '';
  toUserSearch: string = '';
  searchUserDto: SearchUserDto[] = [];

  fromUserObj: SearchUserDto = {} as SearchUserDto;
  toUserObj: SearchUserDto = {} as SearchUserDto;

  accessoryInventories: AccessoryInventoryDetailReturnView[] = [];
  assetsInventory: AssetInventoryReturnView[] = [];
  assetsInventory_: AssetInventoryReturnView[] = [];
  datacardInventory: DatacardInventoryReturnView[]=[];
  softwareInventory: SoftwareLicenseReturnView[]=[];


  selectedAssets: string[] = [];
  selectedAccessory: string[] = [];
  selectedAssetAccessories: SelectesAssetAccessory[] = [];
  selectDatacard:SelectDatacard[]=[];
  selectSoftware:SelectSoftware[]=[];
  selectedSoftwareTargetAssetObj: { [softwareTransId: number]: number | null } = {};


  tranferRequestPayload: TranferRequest = {} as TranferRequest;

  transferDate: string = new Date().toISOString().split('T')[0];
  transferRemark: string = '';

  minDate: Date = new Date();
  maxDate: Date = new Date(new Date().setFullYear(new Date().getFullYear() + 1));
  //#endregion

  //#region Constructor
  constructor(
    private toastrService: ToastrService,
    private transactionService: TransactionService,
    private userService: UsersService,
    private cdr: ChangeDetectorRef
  ) { }
  //#endregion

  //#region Search and Selection Handlers

  public onSearch(event: Event, type: 'from' | 'to'): void {
    const searchText = (event.target as HTMLInputElement).value.trim();
    if (searchText.length < 2) {
      this.searchUserDto = [];
      return;
    }
    this.fetchUsersBySearch(searchText);
  }

  private fetchUsersBySearch(searchText: string): void {
    this.userService.fatchUsersBySearch(searchText).subscribe({
      next: (response) => this.handleSearchResponse(response),
      error: (err) => this.handleError('Error fetching users', err),
    });
  }

  private handleSearchResponse(response: any): void {
    if (response.data?.length > 0) {
      this.searchUserDto = response.data.map((user: any, index: number) => ({
        ...user,
        fullName: `${index + 1}. ${user.employeeCode} || ${user.workdayId} | ${user.firstName} ${user.lastName} | ${user.userName} | ${user.department} | ${user.branch} | ${user.location || ''}`,
      }));
    } else {
      this.toastrService.error(response.message, 'Validation Error');
      this.searchUserDto = [];
    }
    this.cdr.detectChanges();
  }

  public onSelect(event: TypeaheadMatch, type: 'from' | 'to'): void {
    if (type === 'from') {
      this.fromUserObj = event.item;
      this.fromUserSearch = event.item.userName;
      this.getUserAssetsEligibleForReturn(event.item.id);
      this.getUserAccessoriesEligibleForReturn(event.item.id);
      this.getUserDatacardEligibleForReturn(event.item.id);
      this.getUserSoftwareEligibleForReturn(event.item.id);


    } else {
      this.toUserObj = event.item;
      this.toUserSearch = event.item.userName;
       if (this.selectSoftware.length > 0) {
      this.preloadSoftwareDropdownsForToUser();
    }
    }
  }

 public preloadSoftwareDropdownsForToUser(): void {
  if (!this.toUserObj?.id) return;
  this.transactionService.fetchUserAssetsEligibleForLicense(this.toUserObj.id).subscribe({
    next: (response) => {
      if (response?.data) {
        
        console.log('assetdata-',response.data);
        this.assetsInventory_ = response.data.map((item: AssetInventoryReturnView) => ({
          ...item,
          selected: false,
        }));

        // If some software already selected, default each to the first asset (optional)
        // if (this.assetsInventory_.length > 0) {
        //   for (const sw of this.selectSoftware) {
        //     if (this.selectedSoftwareTargetAssetObj[sw.softwareTransId] == null) {
        //       this.selectedSoftwareTargetAssetObj[sw.softwareTransId] = this.assetsInventory_[0].id;
        //     }
        //   }
        // }

        this.cdr.detectChanges();
      } else {
        console.warn(`No eligible assets found for userId: ${this.toUserObj?.id}`);
      }
    },
    error: (err) => console.error('Error fetching eligible assets:', err),
  });
}





  //#endregion

  //#region Data Fetching

  public getUserAssetsEligibleForReturn(userId: number): void {
    this.transactionService.fetchUserAssetsEligibleForReturn(userId).subscribe({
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

  public getUserAccessoriesEligibleForReturn(userId: number): void {
    this.transactionService.fetchUserAccessoriesEligibleForReturn(userId).subscribe({
      next: (response) => {
        if (response?.data) {
          this.accessoryInventories = response.data
          // ✅ Exclude assetInventoryId > 0
          .filter((item: AccessoryInventoryDetailReturnView) => item.assetInventoryId === 0)
          // ✅ Add UI-only fields
          .map((item: AccessoryInventoryDetailReturnView) => ({
            ...item,
            selected: false,
            remarks: '',
          }));

        this.cdr.detectChanges();
          this.cdr.detectChanges();
        } else {
          console.warn(`No department asset code found for assetId: ${userId}`);
        }
      },
      error: (err) => console.error('Error fetching department asset code:', err),
    });
  }

   public getUserDatacardEligibleForReturn(userId: number): void {
    this.transactionService.fetchUserDatacardEligibleForReturn(userId).subscribe({
      next: (response) => {
        if (response?.data) {
          this.datacardInventory = response.data.map((item: DatacardInventoryReturnView) => ({
            ...item,
            selected: false,
          }));
          this.cdr.detectChanges();
        } else {
          console.warn(`No department datacard found for assetId: ${userId}`);
        }
      },
      error: (err) => console.error('Error fetching department datacard:', err),
    });
  }


     public getUserSoftwareEligibleForReturn(userId: number): void {
    this.transactionService.fetchUserSoftwareEligibleForReturn(userId).subscribe({
      next: (response) => {
        if (response?.data) {
          this.softwareInventory = response.data.map((item: SoftwareLicenseReturnView) => ({
            ...item,
            selected: false,
          }));
          this.cdr.detectChanges();
        } else {
          console.warn(`No Software found for assetId: ${userId}`);
        }
      },
      error: (err) => console.error('Error fetching Software:', err),
    });
  }

  //#endregion

  //#region Asset & Accessory Selection

  toggleAssetSelection(type: string = 'Asset', assetId: number, event: Event): void {
    const checkbox = event.target as HTMLInputElement;
    const isChecked = checkbox.checked;

    if (isChecked) {
      const exists = this.selectedAssetAccessories.some(item => item.transactionId === assetId && item.type === type);
      if (!exists) {
        this.selectedAssetAccessories.push({ transactionId: assetId, type });
      }
    } else {
      this.removeAssetSelection(assetId, type);
    }
  }

    toggleDatacardSelection(type: string = 'Datacard', assetId: number, event: Event): void {
    const checkbox = event.target as HTMLInputElement;
    const isChecked = checkbox.checked;

    if (isChecked) {
      const exists = this.selectDatacard.some(item => item.dataTranId === assetId && item.type === type);
      if (!exists) {
        this.selectDatacard.push({ dataTranId: assetId, type });
      }
    } else {
      this.removeDatacardSelection(assetId, type);
    }
  }

    toggleSoftwareSelection(type: string = 'Software', assetId: number, event: Event): void {
    const checkbox = event.target as HTMLInputElement;
    const isChecked = checkbox.checked;

    if (isChecked) {
      const exists = this.selectSoftware.some(item => item.softwareTransId === assetId && item.type === type);
      if (!exists) {
        this.selectSoftware.push({ softwareTransId: assetId, type });
         if (this.toUserObj?.id && this.assetsInventory.length > 0
        && this.selectedSoftwareTargetAssetObj[assetId] == null) {
      this.selectedSoftwareTargetAssetObj[assetId] = this.assetsInventory[0].id;
    }
      }
    } else {
      this.removeSoftwareSelection(assetId, type);
    }
  }


    removeDatacardSelection(assetId: number, type: string): void {
    this.selectDatacard = this.selectDatacard.filter(
      item => !(item.dataTranId === assetId && item.type === type)
    );
    

    const checkboxes = document.querySelectorAll(`input[type="checkbox"][value="${assetId}"]`);
    checkboxes.forEach((checkbox) => {
      (checkbox as HTMLInputElement).checked = false;
    });
  }

      removeSoftwareSelection(assetId: number, type: string): void {
    this.selectSoftware = this.selectSoftware.filter(
      item => !(item.softwareTransId === assetId && item.type === type)
    );

    const checkboxes = document.querySelectorAll(`input[type="checkbox"][value="${assetId}"]`);
    checkboxes.forEach((checkbox) => {
      (checkbox as HTMLInputElement).checked = false;
    });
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

  getAssetAccessoryById(inventoryId: string | number, type: string): any {
    const normalizedType = type.toLowerCase();
    if (normalizedType === 'asset') {
      return this.assetsInventory.find(asset => asset.transactionId.toString() === inventoryId.toString());
    } else if (normalizedType === 'accessory') {
      return this.accessoryInventories.find(accessory => accessory.transactionId.toString() === inventoryId.toString());
    }
    else if(normalizedType === 'datacard'){
      return this.datacardInventory.find(accessory => accessory.dataTranId.toString() === inventoryId.toString());
    }
     else if(normalizedType === 'software'){
      return this.softwareInventory.find(accessory => accessory.softwareTransId.toString() === inventoryId.toString());
    }
    return null;
  }



  isAccessorySelected(id: number, type: string): boolean {
    return this.selectedAssetAccessories.some(item => item.transactionId === id && item.type === type);
  }

    isDatacardSelected(id: number, type: string): boolean {
    return this.selectDatacard.some(item => item.dataTranId === id && item.type === type);
  }

      isSoftwareSelected(id: number, type: string): boolean {
    return this.selectSoftware.some(item => item.softwareTransId === id && item.type === type);
  }

  //#endregion

  //#region Transfer Logic

  isFormValid(): boolean {
    return !!(
      this.fromUserObj.workdayId &&
      this.toUserObj.workdayId &&
      this.selectedAssets.length > 0 &&
      this.transferDate
    );
  }

  async confirmTransfer(): Promise<void> {
    
    if (this.fromUserObj?.id === this.toUserObj?.id) {
      this.toastrService.warning('Source and destination users must be different.', 'Validation Error');
      return;
    }

    if (this.selectSoftware?.length > 0) {
    const missing = this.selectSoftware.filter(
      sw => this.selectedSoftwareTargetAssetObj[sw.softwareTransId] == null // catches undefined or null
    );

    if (missing.length > 0) {
      // optional: build a list to show which ones are missing
      // const ids = missing.map(m => m.softwareTransId).join(', ');
      this.toastrService.error('Please select a target asset for all selected software and map with the user.', 'Software Mapping Required');
      return;
    }
  }

    this.tranferRequestPayload = {
      fromUserId: this.fromUserObj.id,
      toUserId: this.toUserObj.id,
      transferDate: this.transferDate,
      transferRemark: this.transferRemark,
      selectedAssetAccessories: this.selectedAssetAccessories.map(item => ({
        transactionId: item.transactionId,
        type: item.type,
      })),
      selectedDatacard: this.selectDatacard.map(item => ({
        dataTranId: item.dataTranId,
        type: item.type,
      })),
        selectedSoftware: this.selectSoftware.map(sw => ({
    softwareTransId: sw.softwareTransId,
    transactionId: this.selectedSoftwareTargetAssetObj[sw.softwareTransId] ?? undefined,
    type: sw.type,
  })),
    };

    const result = await Swal.fire({
      title: 'Confirm Transfer',
      text: 'Are you sure you want to transfer the selected items?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes, transfer',
      cancelButtonText: 'Cancel',
    });

    if (result.isConfirmed) {
      const response = await this.transactionService.assetAccessoryTransferAsync(this.tranferRequestPayload);
      if (response.isSucceeded) {
        this.toastrService.success(response.message, 'Success!');
      } else {
        this.toastrService.error(response.message, 'Error!');
      }
    }
  }

  submitTransfer(): void {
    if (!this.isFormValid()) return;

    const transferData = {
      fromUser: this.fromUserObj,
      toUser: this.toUserObj,
      transferDate: this.transferDate,
      notes: this.transferRemark,
    };

    console.log('Transfer submitted:', transferData);
    this.resetForm();
  }

  //#endregion

  //#region Form Management

  resetForm(): void {
    this.fromUserSearch = '';
    this.toUserSearch = '';
    this.fromUserObj = {} as SearchUserDto;
    this.toUserObj = {} as SearchUserDto;
    this.assetsInventory = [];
    this.selectedAssets = [];
    this.transferDate = new Date().toISOString().split('T')[0];
    this.transferRemark = '';
    this.tranferRequestPayload = {} as TranferRequest;
    this.selectedAssetAccessories = [];
    this.selectDatacard = [];
  }

  //#endregion

  //#region Error Handling

  private handleError(message: string, error: any): void {
    console.error(`${message}:`, error);
    this.toastrService.error('An error occurred while processing your request.', 'Error');
  }

  //#endregion
}


 