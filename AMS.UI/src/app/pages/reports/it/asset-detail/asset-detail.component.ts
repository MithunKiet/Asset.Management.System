import { ChangeDetectorRef, Component, ElementRef, ViewChild } from '@angular/core';
import { Modal } from 'bootstrap';
import { ToastrService } from 'ngx-toastr';
import { IAsset } from 'src/app/models/dto/assets/asset';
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

@Component({
  selector: 'app-asset-detail',
  templateUrl: './asset-detail.component.html',
  styleUrl: './asset-detail.component.scss'
})
export class AssetDetailComponent {

   fromDate: Date = new Date();
  toDate: Date = new Date();
  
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
      empTypeId: 0   
    };
  
    // assetQrFilterData = new AssetQrFilterData();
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


    onFilter(): void {
    this.fetchAssetExcel();
  }

  fetchAssetExcel(): void {
    this.assetService.exportExcelFile(this.filters).subscribe({
      next: (data: Blob) => {
        const fileName = `AssetDetails_${new Date().getTime()}.xlsx`;
        const blobUrl = URL.createObjectURL(data);
        const link = document.createElement('a');
        link.href = blobUrl;
        link.download = fileName;
        link.click();
        URL.revokeObjectURL(blobUrl);
      },
      error: (error) => {
        console.error('Error downloading Excel file:', error);
      },
    });
  }

  // async fetchAssetDataForQRCode(): Promise<void> {
  //   const response = await this.assetService.fetchAssetDataForQRCode(this.filters);

  //   if (response.isSucceeded) {
  //     this.qrCodeData = response.data;
  //     console.log(this.qrCodeData)
  //   } else {
  //     this.qrCodeData = [];
  //     this.toastrService.error(response.message || 'No data found.', 'Error');
  //   }

  //   this.cdr.detectChanges();
  // }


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
          empTypeId: 0
        };
        this.cdr.detectChanges();
      }
    }
  

}
