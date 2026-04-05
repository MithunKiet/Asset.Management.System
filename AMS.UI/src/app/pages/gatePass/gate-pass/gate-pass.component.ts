import { ChangeDetectorRef, Component, HostListener, OnInit, ViewChild } from '@angular/core';
import { ToastrService } from 'ngx-toastr';
import { ModalComponent, ModalConfig } from 'src/app/_metronic/partials';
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
  themeBalham,
} from 'ag-grid-community';
import { DatePipe } from '@angular/common';
import { debounceTime, distinctUntilChanged, filter, firstValueFrom, Subject, switchMap } from 'rxjs';
import Swal from 'sweetalert2';
import { ActionButtonsComponent } from 'src/app/_metronic/partials/agGrid/action-button/action-button.component';
import { GatePassService } from 'src/app/services/gate-pass/gatePass.services';
import { IGatePassHeader } from 'src/app/models/dto/gate-pass/IGatePassHeaders';
import { ColorUtility } from 'src/app/services/_utilities/color-utility';
import { InventoryService } from 'src/app/services/inventory/inventory.service';
import { DataEncryptionService } from 'src/app/services/shared/data-encryption.service';
import { MultipleActionButtonComponent } from 'src/app/_metronic/partials/agGrid/multiple-action-button/multiple-action-button.component';
import { IDepartment } from 'src/app/models/dto/department/department';
import { DepartmentService } from 'src/app/services/department/department.service';
import { IAsset } from 'src/app/models/dto/assets/asset';
import { AssetService } from 'src/app/services/assets/asset.service';
import { VendorService } from 'src/app/services/vendors/vendor.service';
import { VendorMasterReqDto } from 'src/app/models/dto/vendors/vendorMasterReqDto';
import { IGatePassInventoryDto } from 'src/app/models/dto/gate-pass/gatePassInventoryDto';
import { TypeaheadMatch } from 'ngx-bootstrap/typeahead/typeahead-match.class';
import { SearchUserDto } from 'src/app/models/dto/users/searchUserDto';
import { UsersService } from 'src/app/services/users/Users.service';
import { IBranch } from 'src/app/models/dto/branch/branch';
import { BranchService } from 'src/app/services/branches/branch.service';


// Register required AG Grid Modules
ModuleRegistry.registerModules([RowSelectionModule, AllCommunityModule]);


@Component({
  selector: 'app-gate-pass',
  //standalone: true,
  templateUrl: './gate-pass.component.html',
  styleUrl: './gate-pass.component.scss'
})
export class GatePassComponent {
  @ViewChild('modalCreateGatePass') private modalCreateGatePass?: ModalComponent;
  // @ViewChild('modalCreateGatePass') private modalCreateGatePass?: ModalComponent;
  selectedAsset: any = null;
  selectedUser: string = '';
  selectedUserObj: SearchUserDto = new SearchUserDto();
  gatePassInventoryDto: IGatePassInventoryDto = {
    id: 0,
    model: '',
    purchaseDate: null,
    vendorname: '',
    vendoraddress: '',
    through: '',
    purpose: '',
    fromlocationId:0,
    tolocationId:0,
    userId: 0,
    remark: '',
    pickupBy: '',
    pickupContactNo: 0,
    returnableDate: null,
    selectedAssets: []

  };
  public selectedDate: Date = new Date();
  selectedCount: number = 0;
  selectedItemsList: any[] = [];
  public isModalDismissed = true;
  vendors: VendorMasterReqDto[] = [];
   public branches: IBranch[];
  public theme = themeBalham;
  AssetList: any[] = [];
  departments: IDepartment[] = [];
  public assets: IAsset[];
  filteredAssetItems: any[] = [];
  searchUserDto: SearchUserDto[] = [];
  searchTerm$ = new Subject<string>();
  isReturnable: boolean = false;
  dateError: boolean = false;
  returnableDate: any;
  isAnyItemSelected = false;
  appliedFilterGatepassupdate: string = '';

  filters = {
    assetId: 10,
    departmentId: 14,
    gatepassupdate: 'NonCreated',
    searchTxt: ''
  };
  constructor(
    private tostr: ToastrService,
    private cdr: ChangeDetectorRef,
    private gatePassService: GatePassService,
    private assetService: AssetService,
    private departmentService: DepartmentService, private vendorService: VendorService,private branchService: BranchService
  ) { }

  //#region  Create Gate Pass

  async ngOnInit(): Promise<void> {
    await this.loadDepartment();
    this.getAssetsByUserContext();
    await this.getActiveVendors();
    this.getBranch();
    this.getEligibleAssets();
  }


  @HostListener('window:resize', ['$event'])


  public modalCreateGateModelPass: ModalConfig = {
    modalTitle: 'New Gate Pass',
    dismissButtonLabel: 'Add',
    closeButtonLabel: 'Cancel',
    size: 'xl',
    shouldDismiss: async () => {
      await this.addGatePass();
      return this.isModalDismissed;
    },
  };

  onThroughChange(val: string) {
    this.gatePassInventoryDto.through = val;
    console.log('Through changed:', val);
  }

    getBranch() {
    this.branches = []; // Clear existing models
    this.branchService.fetchActivateBranches().subscribe({
      next: (response) => {
        if (response?.data) {
          this.branches = response.data;
          this.cdr.detectChanges();
        } else {
          //console.warn("No models received for brand:", brandId, "asset:", assetId);
        }
      },
      error: (err) => console.error("Error fetching models:", err),
    });
  }



  async addGatePass() {

    console.log('data show', this.gatePassInventoryDto);
    this.isModalDismissed = false;
    // ✅ 2. Assets selection
    const selectedAssets =
      this.selectedItemsList.length > 0
        ? this.selectedItemsList
        : this.selectedAsset
          ? [this.selectedAsset]
          : [];

    if (selectedAssets.length === 0) {
      this.tostr.error("Please select at least one asset.");
      return false;
    }

    // ✅ 3. Required fields validation
    if (!this.gatePassInventoryDto.model) {
      this.tostr.error("Please select a model type.");
      return false;
    }

    if (!this.gatePassInventoryDto.vendorname || this.gatePassInventoryDto.vendorname === "") {
      this.tostr.error("Please select a company name.");
      return false;
    }

    if (!this.gatePassInventoryDto.vendoraddress || this.gatePassInventoryDto.vendoraddress === "") {
      this.tostr.error("Please select a company address.");
      return false;
    }

    if (!this.gatePassInventoryDto.through) {
      this.tostr.error("Please select through.");
      return false;
    }
    if (!this.gatePassInventoryDto.pickupBy) {
      this.tostr.error("Please enter Pickup Person Name.");
      return false;
    }

    if (this.gatePassInventoryDto.pickupContactNo.toString().length !== 10) {
      this.tostr.error('Pickup Contact number must be exactly 10 digits.', 'Validation Error');
      return false;
    }

    if (!this.gatePassInventoryDto.purpose) {
      this.tostr.error("Please select a purpose.");
      return false;
    }

    if (this.gatePassInventoryDto.model === 'Returnable') {

      if (!this.returnableDate) {
        this.tostr.error("Please select a return date.");
        return false;
      }

      const today = new Date();
      const returnDate = new Date(this.returnableDate);

      // return date must be greater than today
      if (returnDate <= today) {
        this.tostr.error("Return Date must be greater than today's date.");
        return false;
      }
    }
    // ==========================================
    // 🔵 4. FILL FINAL REQUEST DTO
    // ==========================================
    const request: IGatePassInventoryDto = {
      id: 0,
      model: this.gatePassInventoryDto.model,
      purchaseDate: this.selectedDate ?? null,
      vendorname: this.gatePassInventoryDto.vendorname,
      vendoraddress: this.gatePassInventoryDto.vendoraddress,
      through: this.gatePassInventoryDto.through,
      purpose: this.gatePassInventoryDto.purpose,
      fromlocationId: this.gatePassInventoryDto.fromlocationId,
      tolocationId: this.gatePassInventoryDto.tolocationId,

      // Employee
      userId: this.selectedUserObj.id,
      // employeeCode: this.selectedUserObj.employeeCode,
      // workdayId: this.selectedUserObj.workdayId,
      // employeeName: `${this.selectedUserObj.firstName} ${this.selectedUserObj.lastName}`,
      remark: this.gatePassInventoryDto.remark,
      pickupBy: this.gatePassInventoryDto.pickupBy,
      pickupContactNo: this.gatePassInventoryDto.pickupContactNo,
      returnableDate: this.returnableDate ?? null,


      // Selected Assets
      selectedAssets: selectedAssets.map(a => ({
        assetInventoryId: a.assetInventoryId ?? a.id ?? 0,
        adminAssetCode: a.sapCode,
        serialNumber: a.serialNumber,
        asset: a.asset,
        assetType: a.assetType,
        model: a.model,
        originalValue: a.originalValue
      }))
    };

    try {
      const response = await this.gatePassService.createGatePass(request);
      this.isModalDismissed = response.isSucceeded;
      if (response?.message) {
        this.tostr.success(response.message);
      } else {
        this.tostr.success("Gate Pass Created Successfully!");
      }

      this.modalCreateGatePass?.close();
      //this.resetForm();

      // ✅ Refresh asset list
      this.getEligibleAssets();
      this.selectedAsset = null;
      this.selectedItemsList = [];
      this.isAnyItemSelected = false;
      this.cdr.detectChanges();
      return true;
    }
    catch (error: any) {
      console.error("❌ Gate Pass Failed:", error);

      if (error?.error?.message) {
        this.tostr.error(error.error.message);
        return false;
      }
      else if (error?.message) {
        this.tostr.error(error.message);
        return false;
      }
      else {
        this.tostr.error("Something went wrong while creating Gate Pass.");
        return false;
      }
    }
  }



  // resetForm(): void {
  //   // 🔹 Main DTO reset
  //   this.gatePassInventoryDto = {
  //     id: 0,
  //     model: '',
  //     purchaseDate: null,
  //     vendorname: '',
  //     vendoraddress: '',
  //     through: '',
  //     purpose: '',
  //     userId: 0,
  //     remark: '',
  //     pickupBy: '',
  //     pickupContactNo: 0,
  //     returnableDate: null,
  //     selectedAssets: []
  //   };

  //   // 🔹 Other form states
  //   this.selectedUser = '';
  //   this.selectedUserObj = new SearchUserDto();

  //  // this.selectedAsset = null;
  //   this.selectedItemsList = [];
  //   this.selectedCount = 0;

  //   this.returnableDate = null;
  //   this.isReturnable = false;
  //   this.dateError = false;

  //   this.isAnyItemSelected = false;

  //   // 🔹 Reset checkboxes in asset list
  //   if (this.AssetList && this.AssetList.length > 0) {
  //     this.AssetList.forEach(x => x.selected = false);
  //   }

  //   // 🔹 Reset date
  //   this.selectedDate = new Date();

  //   // 🔹 Trigger UI refresh
  //   this.cdr.detectChanges();
  // }


  get hideCheckbox() {
    return this.appliedFilterGatepassupdate === 'Created';
  }

  //#region  OpenUpdateGatePass
  public async handleOpenUpdateGatePassModal(): Promise<void> {
  }

  public async getActiveVendors(): Promise<void> {
    this.vendorService.fatchActiveVendors().subscribe({
      next: (response) => {
        if (response?.data) {
          this.vendors = response.data;
          this.cdr.detectChanges();
        }
      },
      error: (err) => console.error("Error fetching vendors:", err),
    });
  }

  toggleAll(event: Event): void {
    const checked = (event.target as HTMLInputElement).checked;
    this.AssetList.forEach(item => (item.selected = checked));
    this.updateSelectedAsset();
  }

  rowSelectionChanged() {
    this.updateSelectedAsset();
  }

  async getAssetsByUserContext() {
    this.assets = [];
    this.assetService.fetchAssetsByUserContext().subscribe({
      next: (response) => {
        this.assets = response.data;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching brands:', err);
      },
    });


  }

  onModelChange() {
    this.isReturnable = this.gatePassInventoryDto.model === 'Returnable';

    if (!this.isReturnable) {
      this.returnableDate = null; // Reset date
      this.dateError = false;
    }
  }

  validateReturnDate() {
    const today = new Date();
    const selected = new Date(this.selectedDate);

    if (selected <= today) {
      this.dateError = true;
    } else {
      this.dateError = false;
    }
  }




  updateSelectedAsset() {
    const selectedItems = this.AssetList.filter(i => i.selected);

    this.isAnyItemSelected = selectedItems.length > 0;

    if (selectedItems.length === 1) {
      this.selectedAsset = selectedItems[0];
      this.selectedItemsList = [];
    }
    else if (selectedItems.length > 1) {
      this.selectedAsset = null;
      this.selectedItemsList = selectedItems;
    }
    else {
      this.selectedAsset = null;
      this.selectedItemsList = [];
    }

    this.cdr.detectChanges();
  }

  onSelect(event: TypeaheadMatch): void {
    this.selectedUser = event.item.userName;
    this.selectedUserObj = event.item;
    this.gatePassInventoryDto.userId = event.item.id;
    console.log('Selected User:', event.item);
  }

  //#endregion

  applyFilteredItems(): void {
    this.appliedFilterGatepassupdate = this.filters.gatepassupdate;
    this.getEligibleAssets();

  }
  async loadDepartment(): Promise<void> {
    this.departmentService.fetchDepartments().subscribe({
      next: (response) => {
        this.departments = response.data; // Assuming ApiResponse has a `data` field.
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching department:', err);
      }
    });
  }

  enforceMaxLength(event: any) {
    const value = event.target.value;
    if (value.length > 10) {
      event.target.value = value.slice(0, 10);
      this.gatePassInventoryDto.pickupContactNo = parseInt(value.slice(0, 10), 10);
    }
  }

  getEligibleAssets(): void {
    this.filteredAssetItems = [];
    this.gatePassService.fetchAssetApprovalList(this.filters).subscribe({
      next: (response) => {
        this.AssetList = response.data.map((item: any) => ({
          ...item,
          repairDate: item.repairDate
            ? new Date(item.repairDate).toISOString().split('T')[0]
            : null,
          inspectionDate: item.inspectionDate
            ? new Date(item.inspectionDate).toISOString().split('T')[0]
            : null,
          selected: false,
        }));
        console.log(this.AssetList);
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching repair requests:', err);
        this.tostr.error('Failed to fetch repair requests');
      }
    });
  }

  async reset(): Promise<void> {
    const result = await Swal.fire({
      title: 'Confirm Reset',
      text: 'Do you want to reset all filters?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes',
      cancelButtonText: 'No'
    });

    if (result.isConfirmed) {
      this.filters.searchTxt = '';
      this.filters.assetId = 10;
      this.filters.departmentId = 14;
      this.filters.gatepassupdate = 'NonCreated';

      this.cdr.detectChanges();
    }
  }

  getStatusClass(status: string) {
    switch ((status || '').toLowerCase()) {
      case 'new stock':
        return 'badge-new';
      case 'working':
        return 'badge-working';
      case 'faulty':
        return 'badge-faulty';
      case 'scrap':
        return 'badge-scrap';
      default:
        return 'badge-default';
    }
  }

  getConditionClass(condition: string) {
    switch ((condition || '').toLowerCase()) {
      case 'working':
        return 'badge-working';
      case 'repair':
        return 'badge-repair';
      case 'faulty':
        return 'badge-faulty';
      default:
        return 'badge-default';
    }
  }

  async CreateGatePass() {

    if (this.modalCreateGatePass) {
      this.gatePassInventoryDto = {
        id: 0,
        model: '',
        purchaseDate: null,
        vendorname: '',
        vendoraddress: '',
        through: '',
        purpose: '',
        fromlocationId:0,
        tolocationId:0,
        userId: 0,
        remark: '',
        pickupBy: '',
        pickupContactNo: 0,
        returnableDate: null,
        selectedAssets: []
      };

      this.selectedUser = '';
      this.selectedUserObj = new SearchUserDto();
      this.returnableDate = null;
      this.isReturnable = false;

      this.cdr.detectChanges();
      // this.resetForm();
      // this.modalCreateGatePass.modalConfig.modalTitle = 'Gate Pass';
      // this.modalCreateGatePass.modalConfig.dismissButtonLabel = 'Add';
      await this.modalCreateGatePass.open();
      //this.cdr.detectChanges();

    } else {
      console.error('Create Asset modal is not available.');
    }
  }
}
