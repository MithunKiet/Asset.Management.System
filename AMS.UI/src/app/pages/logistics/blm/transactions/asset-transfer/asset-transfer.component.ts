import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Modal } from 'bootstrap';
import { ToastrService } from 'ngx-toastr';
import { IAsset } from 'src/app/models/dto/assets/asset';
import { Category } from 'src/app/models/dto/categories/category';
import { VendorMasterReqDto } from 'src/app/models/dto/vendors/vendorMasterReqDto';
import { JwtPayload } from 'src/app/models/jwt-payload.model';
import { AuthUtilityService } from 'src/app/services/_utilities/auth-utility.service';
import { AssetService } from 'src/app/services/assets/asset.service';
import { CategoryService } from 'src/app/services/category/category.service';
import { InventoryService } from 'src/app/services/inventory/inventory.service';
import { AssetRepairMaintenanceService } from 'src/app/services/logistics/asset-repair-maintenance.service';
import { TransferService } from 'src/app/services/logistics/transfer.service';
import { VendorService } from 'src/app/services/vendors/vendor.service';
import { WarehouseService } from 'src/app/services/warehouse/warehouse.service';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-asset-transfer',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './asset-transfer.component.html',
  styleUrl: './asset-transfer.component.scss'
})

export class AssetTransferComponent implements OnInit {
  // #region Properties
  categories: Category[] = [];
  assets: IAsset[] = [];
  categoryId: number = 0;
  csvIdentifiers: string = '';
  message?: string;
  requestDetails: any[] = [];
  warehouses: any[] = [];
  existingAssets: any[] = [];
  currentUserIdentity: JwtPayload | null = null;

  // #endregion

  // #region Constructor
  constructor(
    private inventory: InventoryService,
    private warehouseService: WarehouseService,
    private transferService: TransferService,
    private categoryService: CategoryService,
    private toastr: ToastrService,
    private authUtilityService: AuthUtilityService,
    private cdr: ChangeDetectorRef
  ) {
    this.currentUserIdentity = this.authUtilityService.getCurrentUserIdentity();
    console.log('Current User Identity:', this.currentUserIdentity);
  }
  // #endregion

  // #region Lifecycle Hooks
  ngOnInit(): void {
    this.loadCategories();
    this.getActiveWarehouses();
  }
  // #endregion

  // #region API Calls
  private loadCategories(): void {
    this.categoryService.fatchCategories().subscribe({
      next: (response) => (this.categories = response.data ?? []),
      error: (err) => {
        console.error('Error fetching categories:', err);
        this.toastr.error('Failed to load categories', 'Error!');
      },
    });
  }

  private getActiveWarehouses(): void {
    this.warehouses = [];
    this.warehouseService.fatchActiveWarehouses().subscribe({
      next: (response) => {
        console.log(response);
        this.warehouses = (response.data ?? [])
          .filter((w: any) => w.id !== Number(this.currentUserIdentity?.warehouseId));
        this.cdr.detectChanges();
      },
      error: (err) => console.error('Error fetching warehouses:', err),
    });
  }

  async getDetails(identifiers: string[]): Promise<void> {
    this.requestDetails = [];
    try {
      const response = await this.inventory.fatchEligibleAssetsForTransfer(identifiers);
      if (response.isSucceeded) {
        console.log(response)
        this.message = `Total assets found: ${response.data.length}`;
        this.requestDetails = response.data.map((item: any) => ({
          ...item,
          toWarehouseId: 0,
          selected: false,
          remarks: '',
        }));
        this.cdr.detectChanges();
      } else {
        this.toastr.error(response.message, 'Error!');
      }
    } catch (error) {
      console.error('Error fetching asset details:', error);
      this.toastr.error('Something went wrong while fetching details.', 'Error!');
    }
  }
  // #endregion

  // #region Event Handlers
  reset(): void {
    this.csvIdentifiers = '';
    this.message = '';
    this.requestDetails = [];
  }

  toggleAll(event: Event): void {
    const checked = (event.target as HTMLInputElement).checked;
    this.requestDetails.forEach((s) => (s.selected = checked));
  }

  onCategoryChange(event: Event): void {
    const selectElement = event.target as HTMLSelectElement;
    const selectedText = selectElement.options[selectElement.selectedIndex].text;
    this.getDetails([selectedText]);
  }

  async submiteTransferRequest(): Promise<void> {
    const selectedItems = this.requestDetails.filter((item) => item.selected);

    if (selectedItems.length === 0) {
      this.toastr.warning('Please select at least one asset to submit.', 'Warning');
      return;
    }
    const invalidItems = selectedItems.filter(item => !item.toWarehouseId || item.toWarehouseId === 0);
    if (invalidItems.length > 0) {
      this.toastr.warning('Please select a warehouse for all chosen assets before submitting.', 'Warning');
      return;
    }
    const payload = selectedItems.map((item: any) => ({
      id: 0,
      assetInventoryId: item.id,
      toWarehouseId: item.toWarehouseId ?? 0,
      remarks: item.remarks ?? '',
    }));
    const result = await Swal.fire({
      title: 'Are you sure?',
      text: 'Do you want Submit transfer request',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes',
      cancelButtonText: 'Cancel',
    });
    if (result.isConfirmed) {
      try {
        const response = await this.transferService.executeManageTransferRequest(payload);
        const { isSucceeded, message, data } = response;
        this.existingAssets = data;

        console.log(response);

        if (isSucceeded) {
          this.toastr.success(message, 'Success');
          this.requestDetails = [];
          this.categoryId = 0;
          this.message = '';
        } else {
          this.toastr.error(message ?? 'Submission failed.', 'Error');
        }

        console.log('Submitting Transfer Request:', payload);

        this.cdr.detectChanges();
      } catch (error) {
        console.error('Error submitting transfer request:', error);
        this.toastr.error('Something went wrong while submitting request.', 'Error!');
      }
    }
  }

  openDetails(): void {
    const modalEl = document.getElementById('existingRequestPendingData');
    if (modalEl) {
      const modal = new Modal(modalEl, { backdrop: true });
      document.body.appendChild(modalEl);
      modal.show();
    }
  }
  // #endregion
}
