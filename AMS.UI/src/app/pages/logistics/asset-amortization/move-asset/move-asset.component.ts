import { ChangeDetectorRef, Component, Input, SimpleChanges } from '@angular/core';
import { ToastrService } from 'ngx-toastr';
import { ModalsModule } from 'src/app/_metronic/partials';
import { IAsset } from 'src/app/models/dto/assets/asset';
import { AssetInventoryReqDto } from 'src/app/models/dto/assets/assetInventoryReqDto';
import { IAssetBrand } from 'src/app/models/dto/brands/IAssetBrand';
import { IModel } from 'src/app/models/dto/model/model';
import { AssetService } from 'src/app/services/assets/asset.service';
import { BrandService } from 'src/app/services/brand/brand.service';
import { ModelService } from 'src/app/services/model/model.service';
import { AuthUtilityService } from 'src/app/services/_utilities/auth-utility.service';
import { SharedModule } from "src/app/_metronic/shared/shared.module";
import { CommonModule, DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatFormField } from "@angular/material/form-field";
import { MatDatepicker, MatDatepickerToggle } from "@angular/material/datepicker";
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatInputModule } from '@angular/material/input';
import { MatNativeDateModule } from '@angular/material/core';
import { NgbTooltipModule } from '@ng-bootstrap/ng-bootstrap';
import { JwtPayload } from 'src/app/models/jwt-payload.model';
import Swal from 'sweetalert2';
import { MoveToAssetInventoryDto } from 'src/app/models/dto/assets/move-to-asset-inventory.dto';
import { InventoryService } from 'src/app/services/inventory/inventory.service';


@Component({
  selector: 'app-move-asset',
  standalone: true,
  imports: [ModalsModule, SharedModule, CommonModule, FormsModule, MatFormField, MatDatepicker, MatDatepickerToggle, MatNativeDateModule, MatInputModule, MatDatepickerModule, NgbTooltipModule],

  templateUrl: './move-asset.component.html',
  styleUrl: './move-asset.component.scss'
})
export class MoveAssetComponent {
  @Input() selectedAsset: any;
  // ----------------------------
  // Required form data container
  // ----------------------------
  public assetInventoryFormData: MoveToAssetInventoryDto = new MoveToAssetInventoryDto();


  // ----------------------------
  // Required only for asset modal
  // ----------------------------
  public assets: IAsset[] = [];
  public brands: IAssetBrand[] = [];
  public models: IModel[] = [];
  isSerialDisabled = false;

  public selectedDate: Date = new Date();

  currentUserIdentity: JwtPayload | null = null;

  constructor(
    private assetService: AssetService,
    private brandService: BrandService,
    private modelService: ModelService,
    private authUtilityService: AuthUtilityService,
    private toastr: ToastrService,
    private cdr: ChangeDetectorRef,
    private datePipe: DatePipe,
    private inventory: InventoryService,
  ) { }

  // ----------------------------
  // Init
  // ----------------------------
  async ngOnInit(): Promise<void> {
    console.log(this.selectedAsset)
    this.currentUserIdentity = this.authUtilityService.getCurrentUserIdentity();
    this.getAssetsByUserContext();
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (this.selectedAsset) {
      const a = this.selectedAsset;
      console.log(a)
      this.assetInventoryFormData.detailId = a.id || 0;
      this.assetInventoryFormData.assetId = a.assetId || 0;
      this.assetInventoryFormData.brandId = a.brandId || 0;
      this.assetInventoryFormData.modelId = a.modelId || 0;
      this.assetInventoryFormData.serialNumber = a.serialNumber || '';
      this.assetInventoryFormData.quantity = a.quantity || 1;
      this.assetInventoryFormData.originalValue = a.originalValue || 0;
      this.assetInventoryFormData.warranty = a.warranty || 0;
      this.assetInventoryFormData.originalValue = a.amount || 0;
      // 2. Load Brands
      if (this.assetInventoryFormData.assetId > 0) {
        this.getBrandByAsset(this.assetInventoryFormData.assetId);
      }

    }
  }

  // ----------------------------
  // Fetch Assets
  // ----------------------------
  getAssetsByUserContext() {
    this.assets = [];
    this.assetService.fetchAssetsByUserContext().subscribe({
      next: (response) => {
        this.assets = response.data;
        this.cdr.detectChanges();
      },
      error: () => this.toastr.error("Unable to load assets")
    });
  }

  // ----------------------------
  // Fetch Brands by Asset
  // ----------------------------
  getBrandByAsset(assetId: number) {
    this.brands = [];
    this.brandService.fetchBrandsByAssset(assetId).subscribe({
      next: (response) => {
        this.brands = response?.data || [];
        this.cdr.detectChanges();
      },
      error: () => this.toastr.error("Unable to load brands")
    });
  }

  // ----------------------------
  // Fetch Models by Brand & Asset
  // ----------------------------
  getModelsByBrandAndAsset(brandId: number, assetId: number): void {
    if (brandId <= 0 || assetId <= 0) return;

    this.models = [];
    this.modelService.fetchModelsByBrandAndAsset(brandId, assetId).subscribe({
      next: (response) => {
        this.models = response?.data || [];
        this.cdr.detectChanges();
      },
      error: () => this.toastr.error("Unable to load models")
    });
  }

  // ----------------------------
  // Events
  // ----------------------------
  onAssetChange(event: Event): void {
    const selectedAssetId = Number((event.target as HTMLSelectElement).value);

    if (!selectedAssetId) return;

    this.assetInventoryFormData.assetId = selectedAssetId;
    this.assetInventoryFormData.brandId = 0;
    this.assetInventoryFormData.modelId = 0;
    this.models = [];
    this.getBrandByAsset(selectedAssetId);
  }

  onBrandChange(event: Event): void {
    const selectedBrandId = Number((event.target as HTMLSelectElement).value);

    this.assetInventoryFormData.brandId = selectedBrandId;
    this.assetInventoryFormData.modelId = 0;

    if (selectedBrandId > 0) {
      this.getModelsByBrandAndAsset(selectedBrandId, this.assetInventoryFormData.assetId);
    }
  }
  onQuantityChange() {
    if (this.assetInventoryFormData.quantity === 1) {
      // enable serial number
      this.assetInventoryFormData.serialNumber = this.assetInventoryFormData.serialNumber || '';
      this.isSerialDisabled = false;
    } else {
      // disable and clear
      this.assetInventoryFormData.serialNumber = '';
      this.isSerialDisabled = true;
    }
  }
  async transferToInventory() {


    this.assetInventoryFormData.purchaseDate = this.datePipe.transform(this.selectedDate, 'dd-MMM-yyyy') ?? '';


    if (!Number(this.assetInventoryFormData.assetId)) {
      this.toastr.error('Please select a valid Asset.', 'Validation Error');
      return false;
    }
    if (!Number(this.assetInventoryFormData.brandId)) {
      this.toastr.error('Please select a valid Brand.', 'Validation Error');
      return false;
    }
    if (!Number(this.assetInventoryFormData.modelId)) {
      this.toastr.error('Please select a valid Model.', 'Validation Error');
      return false;
    }

    if (!String(this.assetInventoryFormData.purchaseDate).trim()) {
      this.toastr.error('Please enter Purchase Date.', 'Validation Error');
      return false;
    }

    if (this.assetInventoryFormData.originalValue === null || this.assetInventoryFormData.originalValue === undefined || this.assetInventoryFormData.originalValue === 0) {
      this.toastr.error('Please enter Original Value.', 'Validation Error');
      return false;
    }

    if (!this.assetInventoryFormData.warranty) {
      this.toastr.error('Please enter Warranty.', 'Validation Error');
      return false;
    }


    this.normalizeAssetInventoryFields(this.assetInventoryFormData);

    const result = await Swal.fire({
      title: 'Are you sure?',
      text: 'Do you want to move Asset Inventory?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes',
      cancelButtonText: 'Cancel',
    });
    if (result.isConfirmed) {
      let payload = {
        detailId: this.assetInventoryFormData.detailId,
        assetId: this.assetInventoryFormData.assetId,
        brandId: this.assetInventoryFormData.brandId,
        modelId: this.assetInventoryFormData.modelId,
        serialNumber: this.assetInventoryFormData.serialNumber,
        quantity: this.assetInventoryFormData.quantity,
        originalValue: this.assetInventoryFormData.originalValue,
        warranty: this.assetInventoryFormData.warranty,
        PurchaseDate: this.assetInventoryFormData.purchaseDate,
      }
      const response = await this.inventory.amortizationmoveToAsset(payload);
      if (response.isSucceeded) {
        this.toastr.success(response.message, 'Success');
      } else {
        this.toastr.error(response.message, 'Error!');
      }
    }




  }

  private normalizeAssetInventoryFields(asset: MoveToAssetInventoryDto): void {

    asset.serialNumber = asset.serialNumber?.toUpperCase().trim() || '';

  }
}

