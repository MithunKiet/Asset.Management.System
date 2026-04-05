import { ChangeDetectorRef, Component, ViewChild } from '@angular/core';
import { ToastrService } from 'ngx-toastr';
import { ModalComponent, ModalConfig } from 'src/app/_metronic/partials';
import { IAsset } from 'src/app/models/dto/assets/asset';
import { AssetRequestDto } from 'src/app/models/dto/assets/assetRequestDto';
import { Category } from 'src/app/models/dto/categories/category';
import { MasterCategory } from 'src/app/models/dto/masterCategories/masterCategories';
import { Type } from 'src/app/models/dto/types/type';
import { AssetService } from 'src/app/services/assets/asset.service';
import { CategoryService } from 'src/app/services/category/category.service';
import { TypesService } from 'src/app/services/types/types.service';
import { MasterCategoryService } from 'src/app/services/masterCategory/masterCategory.service';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-asset',
  templateUrl: './asset.component.html',
  styleUrl: './asset.component.scss',
})
export class AssetComponent {
  newAsset: AssetRequestDto = new AssetRequestDto();
  types: Type[] = [];
  categories: Category[] = [];
  masterCategory: MasterCategory[] = [];
  assets: IAsset[] = [];
  isDismmissed = true;

  constructor(
    private cdr: ChangeDetectorRef,
    private typeService: TypesService,
    private category: CategoryService,
    private assetService: AssetService,
    private toastr: ToastrService,
    private masterCategoryService: MasterCategoryService
  ) { }
  @ViewChild('modalAsset') private modalAsset: ModalComponent | undefined;
  @ViewChild('modalUpdateAsset') private modalUpdateAsset:
    | ModalComponent
    | undefined;

  // Modal Configurations
  assetModalConfig: ModalConfig = {
    modalTitle: 'Create Asset',
    dismissButtonLabel: 'Add Asset',
    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      await this.addAsset();

      return this.isDismmissed;
    },
  };

  assetUpdateModalConfig: ModalConfig = {
    modalTitle: 'Update Asset',
    dismissButtonLabel: 'Update',
    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      await this.addAsset();
      return this.isDismmissed;
    },
  };

  async ngOnInit(): Promise<void> {
    await this.loadTypes();
    await this.loadCategories();
    await this.loadAssetsByUserContext();
    await this.loadMasterCategories();  // this code is for load the MasterCategories.
    this.cdr.detectChanges();
  }

  async openAssetModal() {
    this.newAsset = new AssetRequestDto();
    if (this.modalAsset) {
      return await this.modalAsset.open();
    } else {
      console.error('ModalRegion is not available.');
    }
  }

  async openAssetUpdateModal(newAsset: IAsset) {

    this.newAsset = newAsset;
    if (this.modalUpdateAsset) {
      return await this.modalUpdateAsset.open();
    } else {
      console.error('modalUpdateBranch is not available.');
    }
  }

  async addAsset() {
    this.isDismmissed = false;
    console.log(this.newAsset);
    if (this.newAsset.categoryId === 0) {
      this.toastr.error('Please select a valid category.', 'Validation Error');
      return false;
    }
    if (this.newAsset.typeId === 0) {
      this.toastr.error('Please select a valid type.', 'Validation Error');
      return false;
    }
    
    if (!this.newAsset.name.trim() || this.newAsset.name.trim().length < 2) {
      this.toastr.error(
        'Asset name must be at least 2 characters long.',
        'Validation Error'
      );
      return false;
    }
    if (this.newAsset.assetCategoryId === 0) {
      this.toastr.error('Please select an asset category.', 'Validation Error');
      return false;
    }
    const response = await this.assetService.addAsset(this.newAsset);
    this.isDismmissed = response.isSucceeded;
    await this.loadAssetsByUserContext();
    if (response.isSucceeded) {
      this.toastr.success(response.message, 'Success!');
      
      this.newAsset = new AssetRequestDto();
    } else {
      this.toastr.error(response.message, 'Error!');
    }
  }

  async changeAssetStatus(id: number) {
    const res = await this.assetService.updateStatus(id);
    if (res.isSucceeded) {
      this.toastr.success(res.message, 'Success!');
    } else {
      this.toastr.error(res.message, 'Error!');
    }
  }

  deleteAsset(id: number) {
    Swal.fire({
      title: 'Confirm Deletion',
      text: `This action will permanently delete the item. Are you sure you want to proceed?`,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes!',
      cancelButtonColor: '#d33',
      cancelButtonText: 'No, cancel!',
    }).then(async (result) => {
      if (result.isConfirmed) {
        const res = await this.assetService.delete(id);
        if (res.isSucceeded) {
          this.toastr.success(res.message, 'Success!');
          this.loadAssetsByUserContext();
        } else {
          this.toastr.error(res.message, 'Error!');
        }
      }
    });
  }

  async loadTypes(): Promise<void> {
    this.typeService.fatchTypes().subscribe({
      next: (response) => {
        this.types = response.data;
      },
      error: (err) => {
        console.error('Error fetching type:', err);
      },
    });
  }

  async loadCategories(): Promise<void> {
    this.category.fatchCategories().subscribe({
      next: (response) => {
        this.categories = response.data;
      },
      error: (err) => {
        console.error('Error fetching categories:', err);
      },
    });
  }

  async loadMasterCategories(): Promise<void> {

    this.masterCategoryService.fetchMasterCategorys().subscribe({
      next: (response) => {
        this.masterCategory = response.data;
      },
      error: (err) => {
        console.error('Error fetching mastercategories:', err);
      },
    });
  }

  async loadAssetsByUserContext(): Promise<void> {
    this.assetService.fetchAssetsByUserContext().subscribe({
      next: (response) => {
        this.assets = response.data;
        console.log(response);
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching categories:', err);
      },
    });
  }
}
