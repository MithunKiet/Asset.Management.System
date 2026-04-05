import { ChangeDetectorRef, Component, ViewChild, OnInit } from '@angular/core';
import { ToastrService } from 'ngx-toastr';
import { ModalComponent, ModalConfig } from 'src/app/_metronic/partials';
import { Category } from 'src/app/models/dto/categories/category';
import { CategoryRequestDto } from 'src/app/models/dto/categories/categoryRequestDto';
import { CategoryService } from 'src/app/services/category/category.service';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-category',
  templateUrl: './category.component.html',
  styleUrl: './category.component.scss',
})
export class CategoryComponent {
  newCategory: CategoryRequestDto = new CategoryRequestDto();
  categories: Category[] = [];
  isDismmissed = true;
  constructor(
    private cdr: ChangeDetectorRef,
    private category: CategoryService,
    private toastr: ToastrService
  ) {}
  @ViewChild('modalCategory') private modalCategory: ModalComponent | undefined;
  @ViewChild('modalUpdateCategory') private modalUpdateCategory:
    | ModalComponent
    | undefined;

  // Modal Configurations
  categoryModalConfig: ModalConfig = {
    modalTitle: 'Create Category',
    dismissButtonLabel: 'Add Asset',
    closeButtonLabel: 'Cancel',
    size: 'lg',
    shouldDismiss: async () => {
      await this.addCategory();
      return this.isDismmissed;
    },
  };

  categoryUpdateModalConfig: ModalConfig = {
    modalTitle: 'Update Category',
    dismissButtonLabel: 'Update',
    closeButtonLabel: 'Cancel',
    size: 'lg',
    shouldDismiss: async () => {
      await this.addCategory();
      return this.isDismmissed;
    },
  };

  async ngOnInit(): Promise<void> {
    await this.loadCategories();
  }
async addCategory() {
    this.isDismmissed = false;
    if (!this.newCategory.code || this.newCategory.code.length < 2) {
      this.toastr.error('Category Code must be at least 2 characters long.', 'Validation Error');
      return;
    }
    if (!this.newCategory.name || this.newCategory.name.length < 2) {
      this.toastr.error('Region Name must be at least 2 characters long.', 'Validation Error');
      return;
    }
    const response = await this.category.addCategory(this.newCategory);
    this.isDismmissed = response.isSucceeded;
    if (response.isSucceeded) {
      this.toastr.success(response.message, 'Success!');
      await this.loadCategories();
      this.newCategory = new CategoryRequestDto();
    } else {
      this.toastr.error(response.message, 'Error!');
    }

  }
  async loadCategories(): Promise<void> {
    this.category.fatchCategories().subscribe({
      next: (response) => {
        this.categories = response.data;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching categories:', err);
      },
    });
  }

  async openCategoryModal() {
    this.newCategory = new CategoryRequestDto();
    if (this.modalCategory) {
      return await this.modalCategory.open();
    } else {
      console.error('ModalRegion is not available.');
    }
  }

  async openCategoryUpdateModal(newCategory: Category) {
    this.newCategory = newCategory;
    this.newCategory.depreciationRate = parseFloat(
      newCategory.depreciationRate.toFixed(2)
    );
    this.newCategory.lifespanInYears = parseFloat(
      newCategory.lifespanInYears.toFixed(1)
    );

    if (this.modalUpdateCategory) {
      return await this.modalUpdateCategory.open();
    } else {
      console.error('modalUpdateBranch is not available.');
    }
  }
  deleteCategory(id: number) {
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
        const res = await this.category.delete(id);
        if (res.isSucceeded) {
          this.toastr.success(res.message, 'Success!');
          this.loadCategories();
        } else {
          this.toastr.error(res.message, 'Error!');
        }
      }
    });
  }

  async changeCategoryStatus(id: number) {
    const res = await this.category.updateStatus(id);
    if (res.isSucceeded) {
      this.toastr.success(res.message, 'Success!');
    } else {
      this.toastr.error(res.message, 'Error!');
    }
  }
}
