import { ChangeDetectorRef, Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { ToastrService } from 'ngx-toastr';

import { IAsset } from 'src/app/models/dto/assets/asset';
import { AssetQrFilterData } from 'src/app/models/dto/assets/asset-qr-filter-data.dto';
import { IAssetCategory } from 'src/app/models/dto/assets/assetCategory';
import { IBranch } from 'src/app/models/dto/branch/branch';
import { Brand } from 'src/app/models/dto/brands/brand';
import { IAssetBrand } from 'src/app/models/dto/brands/IAssetBrand';
import { IDepartment } from 'src/app/models/dto/department/department';
import { IModel } from 'src/app/models/dto/model/model';
import { Location } from 'src/app/models/dto/location/location';

import { AssetService } from 'src/app/services/assets/asset.service';
import { BranchService } from 'src/app/services/branches/branch.service';
import { BrandService } from 'src/app/services/brand/brand.service';
import { DepartmentService } from 'src/app/services/department/department.service';
import { LocationService } from 'src/app/services/locations/location.service';
import { ModelService } from 'src/app/services/model/model.service';


import Swal from 'sweetalert2';
import { Modal } from 'bootstrap';

@Component({
  selector: 'app-asset-qr-code',
  templateUrl: './asset-qr-code.component.html',
  styleUrls: ['./asset-qr-code.component.scss']
})
export class AssetQrCodeComponent implements OnInit {

  //#region 🔹 Properties

  fromDate: Date = new Date();
  toDate: Date = new Date();

  images: string[] = [
    './assets/media/printer/1.png',
    './assets/media/printer/2.png',
    './assets/media/printer/3.png',
    './assets/media/printer/4.png',
    './assets/media/printer/5.png'
  ];

  filters = {
    branchId: 0,
    locationId: 0,
    assetId: 0,
    brandId: 0,
    modelId: 0,
    departmentId: 0,
    adminAssetCode: '',
    serialNumber: '',
    dateFrom: null as Date | null,
    dateTo: null as Date | null,
    assignedAssetsOnly: true   
  };

  assetQrFilterData = new AssetQrFilterData();
  qrCodeData: any[] = [];

  assets: IAsset[] = [];
  brands: IAssetBrand[] = [];
  branches: IBranch[] = [];
  departments: IDepartment[] = [];
  models: IModel[] = [];
  assetCategory: IAssetCategory[] = [];
  activeBrands: Brand[] = [];
  locations: Location[] = [];

  selectedIndex = 0;

  @ViewChild('imageModal') imageModal!: ElementRef;
  private bsModal!: Modal;

  //#endregion

  //#region 🔹 Constructor

  constructor(
    private cdr: ChangeDetectorRef,
    private assetService: AssetService,
    private locationService: LocationService,
    private brandService: BrandService,
    private modelService: ModelService,
    private branchService: BranchService,
    private departmentService: DepartmentService,
    private toastrService: ToastrService
  ) { }

  //#endregion

  //#region 🔹 Lifecycle

  ngOnInit(): void {
    this.loadInitialData();
  }

  //#endregion

  //#region 🔹 Initialization

  private loadInitialData(): void {
    //this.fetchAssetDataForQRCode();
    this.getBranches();
    this.getLocations();
    this.getAssets();
    this.getBrands();
    this.getModels();
    this.getDepartments();
  }

  //#endregion

  //#region 🔹 Data Fetching

  async fetchAssetDataForQRCode(): Promise<void> {
    const response = await this.assetService.fetchAssetDataForQRCode(this.filters);

    if (response.isSucceeded) {
      this.qrCodeData = response.data;
      console.log(this.qrCodeData)
    } else {
      this.qrCodeData = [];
      this.toastrService.error(response.message || 'No data found.', 'Error');
    }

    this.cdr.detectChanges();
  }

  private getBranches(): void {
    this.branchService.fetchActivateBranches().subscribe({
      next: ({ data }) => {
        this.branches = data || [];
        this.cdr.detectChanges();
      },
      error: (err) => console.error('Error fetching branches:', err)
    });
  }

  private getLocations(): void {
    this.locationService.fetchActiveLocations().subscribe({
      next: ({ data }) => {
        this.locations = data || [];
        this.cdr.detectChanges();
      },
      error: (err) => console.error('Error fetching locations:', err)
    });
  }

  private getAssets(): void {
    this.assetService.fetchAssetsByUserContext().subscribe({
      next: ({ data }) => {
        this.assets = data || [];
        this.cdr.detectChanges();
      },
      error: (err) => console.error('Error fetching assets:', err)
    });
  }

  private getBrands(): void {
    this.brandService.fetchActiveBrands().subscribe({
      next: ({ data }) => {
        this.activeBrands = data || [];
        this.cdr.detectChanges();
      },
      error: (err) => console.error('Error fetching brands:', err)
    });
  }

  private getModels(): void {
    this.modelService.fetchModelsByUserContext().subscribe({
      next: ({ data }) => {
        this.models = data || [];
        this.cdr.detectChanges();
      },
      error: (err) => console.error('Error fetching models:', err)
    });
  }

  private getDepartments(): void {
    this.departmentService.fetchDepartmentsByUserContext().subscribe({
      next: ({ data }) => {
        this.departments = data || [];
        this.cdr.detectChanges();
      },
      error: (err) => console.error('Error fetching departments:', err)
    });
  }

  //#endregion

  //#region 🔹 UI Actions

  onFilter(): void {
    this.fetchAssetDataForQRCode();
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
      this.filters = {
        branchId: 0,
        locationId: 0,
        assetId: 0,
        brandId: 0,
        modelId: 0,
        departmentId: 0,
        adminAssetCode: '',
        serialNumber: '',
        dateFrom: null,
        dateTo: null,
        assignedAssetsOnly: true
      };
      this.cdr.detectChanges();
    }
  }

  printOnlySection(): void {
    window.print();
  }

  //#endregion

  //#region 🔹 Modal Image Viewer

  openModal(index: number = 0): void {
    this.selectedIndex = index;

    if (this.imageModal) {
      this.bsModal = new Modal(this.imageModal.nativeElement, { keyboard: true });
      this.bsModal.show();
    }
  }

  prevImage(): void {
    if (this.selectedIndex > 0) {
      this.selectedIndex--;
    }
  }

  nextImage(): void {
    if (this.selectedIndex < this.images.length - 1) {
      this.selectedIndex++;
    }
  }

  //#endregion
}
