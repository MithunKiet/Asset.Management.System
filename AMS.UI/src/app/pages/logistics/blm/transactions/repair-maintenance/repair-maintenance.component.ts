import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Modal } from 'bootstrap';
import { ToastrService } from 'ngx-toastr';
import { Category } from 'src/app/models/dto/categories/category';
import { AssetService } from 'src/app/services/assets/asset.service';
import { CategoryService } from 'src/app/services/category/category.service';
import { InventoryService } from 'src/app/services/inventory/inventory.service';
import { AssetRepairMaintenanceService } from 'src/app/services/logistics/asset-repair-maintenance.service';
import { MastersService } from 'src/app/services/masters/masters.service';

@Component({
  selector: 'app-repair-maintenance',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './repair-maintenance.component.html',
  styleUrl: './repair-maintenance.component.scss'
})
export class RepairMaintenanceComponent implements OnInit {
  //#region Properties
  problemsObj: any[] = [];
  existingAssets: any[] = [];
  categories: Category[] = [];
  csvIdentifiers: string = '';
  message?: string;
  requestDetails: any[] = [];
  categoryId: number = 0;
  //#endregion

  //#region Constructor
  constructor(
    private inventory: InventoryService,
    private categoryService: CategoryService,
    private repairMaintenanceService: AssetRepairMaintenanceService,
    private mastersService: MastersService,
    private toastr: ToastrService,
    private cdr: ChangeDetectorRef
  ) { }
  //#endregion

  //#region Lifecycle
  ngOnInit(): void {
    this.getProblems();
    this.loadCategories();
  }
  //#endregion

  //#region Private Methods
  private loadCategories(): void {
    this.categoryService.fatchCategories().subscribe({
      next: (response) => {
        this.categories = response.data ?? [];
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching categories:', err);
        this.toastr.error('Failed to load categories', 'Error!');
      },
    });
  }

  private getProblems(): void {
    this.mastersService.fetchProblems().subscribe({
      next: ({ data }) => {
        this.problemsObj = data || [];
        this.cdr.detectChanges();
      },
      error: (err) => console.error('Error fetching problems:', err)
    });
  }
  //#endregion

  //#region Public Methods
  async getDetails(identifiers: string[]): Promise<void> {
    this.requestDetails = [];
    try {
      const response = await this.inventory.fatchEligibleAssetsForRepair(identifiers);
      if (response.isSucceeded) {
        this.message = `Total assets found: ${response.data.length}`;
        this.requestDetails = response.data.map((item: any) => ({
          ...item,
          selected: false,
          problemId: 0,
          repairCost: 0,
          remarks: ''
        }));
        this.cdr.detectChanges();
        console.log('Request Details:', this.requestDetails);
      } else {
        this.toastr.error(response.message, 'Error!');
      }
    } catch (error) {
      console.error('Error fetching asset details:', error);
      this.toastr.error('Something went wrong while fetching details.', 'Error!');
    }
  }

  toggleAll(event: Event): void {
    const checked = (event.target as HTMLInputElement).checked;
    this.requestDetails.forEach(s => s.selected = checked);
  }

  onCategoryChange(event: Event): void {
    this.existingAssets = [];
    const selectElement = event.target as HTMLSelectElement;
    const selectedId = selectElement.value;
    const selectedText = selectElement.options[selectElement.selectedIndex].text;

    this.getDetails([selectedText]);

    console.log('Selected ID:', selectedId);
    console.log('Selected Text:', selectedText);
  }

  async submiteRepairMaintenance(): Promise<void> {
    const selectedItems = this.requestDetails.filter(item => item.selected);

    if (selectedItems.length === 0) {
      this.toastr.warning('Please select at least one asset to submit.', 'Warning');
      return;
    }

    const invalidItems = selectedItems.filter(item => !item.problemId || item.problemId === 0);
    if (invalidItems.length > 0) {
      this.toastr.warning('Please select a problem for all chosen assets before submitting.', 'Warning');
      return;
    }

    // Transform selectedItems to match backend DTO
    const payload = selectedItems.map((item: any) => ({
      id: 0, // new request so keep 0
      assetInventoryId: item.id, // map from your list's id
      problemId: item.problemId ?? 0,
      repairCost: item.repairCost ?? 0,
      remarks: item.remarks ?? ''
    }));

    try {
      const response = await this.repairMaintenanceService.submitRepairRequests(payload);
      const { isSucceeded, message, data } = response;
      this.existingAssets = data;

      console.log(response);

      if (isSucceeded) {
        this.toastr.success(message, 'Success');
        this.requestDetails = [];
        this.categoryId = 0;
        this.message='';
      } else {
        this.toastr.error(message ?? 'Submission failed.', 'Error');
      }

      this.cdr.detectChanges();
    } catch (error) {
      console.error('Error submitting repair maintenance:', error);
      this.toastr.error('Something went wrong while submitting request.', 'Error!');
    }
  }

  //open existing Request Pending Data

  openDetails(): void {
    const modalEl = document.getElementById('existingRequestPendingData');
    if (modalEl) {
      const modal = new Modal(modalEl, { backdrop: true });
      document.body.appendChild(modalEl); // ✅ ensure it's on top-level
      modal.show();
    }
  }
  //#endregion
}

