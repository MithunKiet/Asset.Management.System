import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { TypeaheadMatch } from 'ngx-bootstrap/typeahead';
import { ToastrService } from 'ngx-toastr';
import { debounceTime, distinctUntilChanged, filter, Subject, switchMap } from 'rxjs';
import { AccessoryInventoryDetailReturnView } from 'src/app/models/dto/asset-return/accessory-inventory-detail-return-view.dto';
import { AssetInventoryReturnView } from 'src/app/models/dto/asset-return/asset-anventory-return-view.dto';
import { AssetStatus, ConditionMaster } from 'src/app/models/dto/masterData/condition-master.dto';
import { StockCategory } from 'src/app/models/dto/masterData/stock-category.dto';
import { ReturnItem } from 'src/app/models/dto/return/return-item.dto';
import { ReturnRequest } from 'src/app/models/dto/return/return-request.dto';
import { SearchUserDto } from 'src/app/models/dto/users/searchUserDto';
import { TransactionService } from 'src/app/services/transaction/transaction.service';
import { MasterDataService } from 'src/app/services/shared/master-data.service';
import { UsersService } from 'src/app/services/users/Users.service';
import Swal from 'sweetalert2';
import { DatacardInventoryReturnView } from 'src/app/models/dto/datacard/datacard-inventory-return-view.dto';
import { SoftwareLicenseReturnView } from 'src/app/models/dto/licenseAllocation/license-allocation-return-view.dto';

@Component({
  selector: 'app-asset-return',
  templateUrl: './asset-return.component.html',
  styleUrls: ['./asset-return.component.scss']
})
export class AssetReturnComponent implements OnInit {

  // #region Properties

  searchTerm$ = new Subject<string>();
  searchUserDto: SearchUserDto[] = [];
  selectedUserObj: SearchUserDto = new SearchUserDto();
  selectedUser: string = '';
  returnRequestPayload: ReturnRequest = {} as ReturnRequest;
  datacardInventories: DatacardInventoryReturnView[] = [];
  softwareInventories: SoftwareLicenseReturnView[] = [];

  stockCategories: StockCategory[] = [];
  conditions: ConditionMaster[] = [];
  assetstatus: AssetStatus[] = [];

  assetInventories: AssetInventoryReturnView[] = [];
  accessoryInventories: AccessoryInventoryDetailReturnView[] = [];
  today: string = new Date().toISOString().substring(0, 10);

  // #endregion

  // #region Constructor

  constructor(
    private toastrService: ToastrService,
    private transactionService: TransactionService,
    private userService: UsersService,
    private masterDataService: MasterDataService,

    private cdr: ChangeDetectorRef
  ) { }

  // #endregion

  // #region Lifecycle Hooks

  ngOnInit(): void {
    this.setupSearch();
    this.getStockCategories();
    this.getConditions();
    this.getAssetStatus();

  }

  // #endregion

  // #region Search and User Selection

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
    console.log('Selected User:', event.item);

    this.getUserAssetsEligibleForReturn(event.item.id);
    this.getUserAccessoriesEligibleForReturn(event.item.id);
    this.getUserDatacardEligibleForReturn(event.item.id);
    this.getUserSoftwareEligibleForReturn(event.item.id);
  }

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

  // #endregion

  // #region Asset Management

  public getUserAssetsEligibleForReturn(userId: number): void {
    this.transactionService.fetchUserAssetsEligibleForReturn(userId).subscribe({
      next: (response) => {
        if (response?.data) {
          this.assetInventories = response.data.map((item: AssetInventoryReturnView) => ({
            ...item,
            selected: false,
            stockCategoryId: 1,
            originalStatusId: item.assetStatusId,
            returnedDate: item.returnedDate ?? this.today,  // If returnedDate is null/undefined, set current date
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


          this.accessoryInventories = response.data.map((item: AccessoryInventoryDetailReturnView) => ({
            ...item,
            selected: false,
            remarks: '',
            returnDate: item.returnDate ?? this.today  // If returnDate is null/undefined, set current date
          }));

          this.cdr.detectChanges();
        } else {
          console.warn(`No department asset code found for assetId: ${userId}`);
        }
      },
      error: (err) => console.error('Error fetching department asset code:', err),
    });
  }

  public getUserAccessoriesEligibleForReturn1(userId: number): void {
    this.transactionService.fetchUserAccessoriesEligibleForReturn(userId).subscribe({
      next: (response) => {
        if (response?.data) {
          this.accessoryInventories = response.data.map((item: AccessoryInventoryDetailReturnView) => ({
            ...item,
            selected: false,
            remarks: ''
          }));

          this.cdr.detectChanges();
        } else {
          console.warn(`No department asset code found for assetId: ${userId}`);
        }
      },
      error: (err) => console.error('Error fetching department asset code:', err),
    });
  }
  getStockCategories(): void {
    this.masterDataService.fetchStockCategories().subscribe({
      next: (response) => {
        if (response?.data) {
          this.stockCategories = response.data;
          console.log(this.stockCategories)
          this.cdr.detectChanges();
        }
      },
      error: (err) => console.error('Error fetching department asset code:', err),
    });
  }

  getConditions(): void {
    this.masterDataService.fetchConditionMaster().subscribe({
      next: (response) => {
        if (response?.data) {
          this.conditions = response.data;
          console.log(this.stockCategories)
          this.cdr.detectChanges();
        }
      },
      error: (err) => console.error('Error fetching department asset code:', err),
    });
  }

  getAssetStatus(): void {
    this.masterDataService.fetchAssetStatus().subscribe({
      next: (response) => {
        if (response?.data) {
          this.assetstatus = response.data;
          console.log(this.assetstatus)
          this.cdr.detectChanges();
        }
      },
      error: (err) => console.error('Error fetching asset status:', err),
    });
  }


  async submitReturns() {
    const returnItems = this.allocateAssetAccessories();

    if (!returnItems.length) {
      console.warn('No items selected for return.');
      return;
    }

    console.log('Items to be returned:', returnItems);

    // Create an array of ItemReturnRequest
    const returnRequests: ReturnItem[] = returnItems.map(item => ({
      type: item.type,
      Id: item.id, // Updated to match the interface
      stockCategoryId: item.stockCategoryId,
      conditionId: item.conditionId,
      remarks: item.remarks ?? '',
      returnedOn: new Date(item.returnedDate),
      transactionId: item.transactionId,
      assetStatusId: item.assetStatusId
    }));
    this.returnRequestPayload.userId = this.selectedUserObj.id;
    this.returnRequestPayload.returnedItems = returnRequests;

    // Now you can use returnRequests for your API call or further processing
    console.log('Return requests:', returnRequests);
     
    const result = await Swal.fire({
      title: 'Are you sure?',
      text: 'Do you want to proceed with returning these items?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes',
      cancelButtonText: 'Cancel',
    });
    if (result.isConfirmed) {
      const response = await this.transactionService.returnUserItems(this.returnRequestPayload);
      this.toastrService.success(response.message, 'Success!');
    }
  }

  allocateAssetAccessories() {
    const selectedAssets = this.assetInventories.filter(a => a.selected);
    const selectedAccessories = this.accessoryInventories.filter(a => a.selected);
    const selecteddatacard = this.datacardInventories.filter(a => a.selected);
    const selectedsoftware = this.softwareInventories.filter(a => a.selected);
    const today = new Date().toISOString().split('T')[0];

    return [
      ...selectedAssets.map(asset => ({
        type: 1, // Asset
        transactionId: asset.transactionId,
        id: asset.id,
        stockCategoryId: asset.stockCategoryId ?? 0,
        conditionId: asset.conditionId ?? 0,
        remarks: asset.remark ?? null,
        returnedDate: asset.returnedDate ? asset.returnedDate : today,
        assetStatusId: asset.assetStatusId ?? 0
      })),
      ...selectedAccessories.map(accessory => ({
        type: 0, // Accessory
        transactionId: accessory.transactionId,
        id: accessory.id,
        stockCategoryId: 0,
        conditionId: accessory.isDamage ? 2 : 0, // Assuming conditionId 4 represents damaged condition
        remarks: accessory.remarks ?? null,
        returnedDate: accessory.returnDate ? accessory.returnDate : today,
        assetStatusId: 0
      })),
      ...selecteddatacard.map(datacard => ({
        type: 2, // Accessory
        transactionId: datacard.dataTranId,
        id: datacard.id,
        stockCategoryId: 0,
        conditionId: datacard.conditionId ?? 0,
        remarks: datacard.remark ?? null,
        returnedDate: datacard.returnDate ? datacard.returnDate : today,
        assetStatusId: 0
      })),
      ...selectedsoftware.map(software => ({
        type: 3, // Accessory
        transactionId: software.softwareTransId,
        id: software.id,
        stockCategoryId: 0,
        conditionId: software.conditionId ?? 0,
        remarks: software.remark ?? null,
        returnedDate: software.returnDate ? software.returnDate : today,
        assetStatusId: 0
      }))
    ];
  }

  // #endregion


  onConditionChange(asset: any, conditionId: number) {
    if (Number(conditionId) === 4)
      asset.assetStatusId = 7
    else
      asset.assetStatusId = asset.originalStatusId
  }




  // #region Error Handling

  private handleError(message: string, error: any): void {
    console.error(`${message}:`, error);
    this.toastrService.error('An error occurred while processing your request.', 'Error');
  }


  public getUserDatacardEligibleForReturn(userId: number): void {
    this.transactionService.fetchUserDatacardEligibleForReturn(userId).subscribe({
      next: (response) => {
        if (response?.data) {
          this.datacardInventories = response.data.map((item: DatacardInventoryReturnView) => ({
            ...item,
            selected: false,
            remarks: '',
            stockCategoryId: 1,
            returnedDate: item.returnedDate ?? this.today,  // If returnedDate is null/undefined, set current date
          }));
          this.cdr.detectChanges();
        } else {
          console.warn(`No Datacard found for datacardId: ${userId}`);
        }
      },
      error: (err) => console.error('Error fetching Datacard:', err),
    });
  }

  public getUserSoftwareEligibleForReturn(userId: number): void {
    this.transactionService.fetchUserSoftwareEligibleForReturn(userId).subscribe({
      next: (response) => {
        if (response?.data) {
          this.softwareInventories = response.data.map((item: SoftwareLicenseReturnView) => ({
            ...item,
            selected: false,
            remarks: '',
            stockCategoryId: 1,
            returnedDate: item.returnedDate ?? this.today,  // If returnedDate is null/undefined, set current date
          }));
          this.cdr.detectChanges();
        } else {
          console.warn(`No Software found for SoftwareId: ${userId}`);
        }
      },
      error: (err) => console.error('Error fetching Datacard:', err),
    });
  }
  // #endregion
}
