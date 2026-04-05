import { ChangeDetectorRef, Component } from '@angular/core';
import { DomSanitizer } from '@angular/platform-browser';
import { ActivatedRoute } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { AccessoryInventoryDetailReturnView } from 'src/app/models/dto/asset-return/accessory-inventory-detail-return-view.dto';
import { AssetInventoryReturnView } from 'src/app/models/dto/asset-return/asset-anventory-return-view.dto';
import { DatacardInventoryReturnView } from 'src/app/models/dto/datacard/datacard-inventory-return-view.dto';
import { ConditionMaster } from 'src/app/models/dto/masterData/condition-master.dto';
import { StockCategory } from 'src/app/models/dto/masterData/stock-category.dto';
import { SoftwareInventories } from 'src/app/models/dto/softwareInventories/swInventories';
import { SearchUserDto } from 'src/app/models/dto/users/searchUserDto';
import { DataEncryptionService } from 'src/app/services/shared/data-encryption.service';
import { MasterDataService } from 'src/app/services/shared/master-data.service';
import { TransactionService } from 'src/app/services/transaction/transaction.service';
import { UsersService } from 'src/app/services/users/Users.service';

@Component({
  selector: 'app-asset-detail',
  templateUrl: './asset-detail.component.html',
  styleUrl: './asset-detail.component.scss'
})
export class AssetDetailComponent {
  emp_code: string = "";
  Id:number=0;
    assetInventories: AssetInventoryReturnView[] = [];
    datacardInventories: DatacardInventoryReturnView[] = [];
    softwareInventories: SoftwareInventories[] = [];
    accessoryInventories: AccessoryInventoryDetailReturnView[] = [];
      selectedUserObj: SearchUserDto = new SearchUserDto();
     today: string = new Date().toISOString().substring(0, 10);
      searchUserDto: SearchUserDto[] = [];
        stockCategories: StockCategory[] = [];
        conditions: ConditionMaster[] = [];
    constructor(
      private userService: UsersService,
      private sanitizer: DomSanitizer,
       private toastrService: ToastrService,
      private transactionService: TransactionService,
      private route: ActivatedRoute,
      private encryption: DataEncryptionService,
      private cdr: ChangeDetectorRef,private masterDataService: MasterDataService,
    ) {}

ngOnInit(): void {
  this.getConditions();
    this.handleQueryParams();
  }

   private handleQueryParams(): void {
    console.log("checking");
    this.route.queryParams.subscribe(params => {
      const encryptedParam = params['data'];

      if (!encryptedParam) return;

      const decryptedData = this.encryption.decryptData(encryptedParam);

      if (decryptedData === null) {
        this.toastrService.error('Data could not be tampered with', 'Validation Error');
        this.cdr.detectChanges();
        return;
      }

      
      this.Id = +decryptedData.split('#')[0];
      this.emp_code = decryptedData.split('#')[1];
    this.fetchUsersBySearch(this.emp_code);
      this.getUserAssetsEligibleForReturn(this.Id);
    this.getUserAccessoriesEligibleForReturn(this.Id);
    this.getUserDatacardEligibleForReturn(this.Id);
    this.getUserSoftwareAllocated(this.Id);

      // if (!isNaN(this.userAssetTransactionId) && this.serialNumber) {
      //   this.genrateAssetQRCodeBySerialNumber(this.serialNumber);
      //   this.getAssetAcknowledgeDetails(this.userAssetTransactionId, this.serialNumber);
      // }

      this.cdr.detectChanges();
      console.log('Decrypted Serial Number:', decryptedData);

    });
  }

    private fetchUsersBySearch(searchText: string): void {
      const searchString = searchText.toString(); 
    this.userService.getUserByExactMatch(searchString).subscribe({
      next: (response) => this.handleSearchResponse(response),
      error: (err) => this.handleError('Error fetching users', err),
    });
  }

   private handleSearchResponse(response: any): void {
    if (response.data?.length > 0) {
      this.selectedUserObj = response.data[0];
      console.log(this.selectedUserObj);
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
  public getUserAssetsEligibleForReturn(userId: number): void {
      this.transactionService.fetchUserAssetsEligibleForReturn(userId).subscribe({
        next: (response) => {
          if (response?.data) {
            this.assetInventories = response.data.map((item: AssetInventoryReturnView) => ({
              ...item,
              selected: false,
              stockCategoryId: 1,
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

     public getUserDatacardEligibleForReturn(userId: number): void {
      this.transactionService.fetchUserDatacardEligibleForReturn(userId).subscribe({
        next: (response) => {
          if (response?.data) {
            this.datacardInventories = response.data.map((item: DatacardInventoryReturnView) => ({
              ...item,
              selected: false,
              stockCategoryId: 1,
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


    public getUserSoftwareAllocated(userId: number): void {
      this.transactionService.fetchUserSoftwareAllocated(userId).subscribe({
        next: (response) => {
          if (response?.data) {
            console.log('license',response?.data);
            this.softwareInventories = response.data.map((item: SoftwareInventories) => ({
              ...item,
              selected: false,
              stockCategoryId: 1,
             // returnedDate: item.returnedDate ?? this.today,  // If returnedDate is null/undefined, set current date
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

      private handleError(message: string, error: any): void {
    console.error(`${message}:`, error);
    this.toastrService.error('An error occurred while processing your request.', 'Error');
  }
}
  