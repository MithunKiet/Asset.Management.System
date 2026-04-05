import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { ToastrService } from 'ngx-toastr';
import { InventoryService } from 'src/app/services/inventory/inventory.service';
import { AssetRepairMaintenanceService } from 'src/app/services/logistics/asset-repair-maintenance.service';
import { MastersService } from 'src/app/services/masters/masters.service';
import { MatInputModule } from '@angular/material/input';
import { MatNativeDateModule, MAT_DATE_LOCALE } from '@angular/material/core';
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import Swal from 'sweetalert2';
import { Modal } from 'bootstrap';
import { AssetDisposalService } from 'src/app/services/logistics/asset-disposal.service';
import { DisposalRequest } from 'src/app/models/dto/logistics/disposal/disposal-request';
@Component({
  selector: 'app-view-asset-disposal',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatInputModule,
    MatDatepickerModule,
    MatNativeDateModule,
    BsDatepickerModule],
  templateUrl: './view-asset-disposal.component.html',
  styleUrl: './view-asset-disposal.component.scss'
})
export class ViewAssetDisposalComponent {
  toggleAll(event: Event): void {
    const checked = (event.target as HTMLInputElement).checked;
    this.disposableAssetList.forEach(s => (s.selected = checked));
  }
  today: string = new Date().toISOString().split('T')[0];

  disposableAssetList: any[] = [];
  filteredDisposableAssetItems: any[] = [];
  selectedRows: any[];

  filters = {
    fromDate: null as Date | null,
    toDate: null as Date | null,
    status: 'Pending',
    searchTxt: ''
  };
  constructor(
    private disposalService: AssetDisposalService,
    private toastr: ToastrService,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {
    this.initializeFilters();
    this.getEligibleAssetsForDisposal();
  }
  applyFilters(): void {

  }
  applyFilteredItems(): void {
    this.getEligibleAssetsForDisposal();

  }
  getEligibleAssetsForDisposal(): void {
    this.filteredDisposableAssetItems = [];
    this.disposalService.fetchDisposalApprovalList(this.filters).subscribe({
      next: (response) => {
        this.disposableAssetList = response.data.map((item: any) => ({
          ...item,
          repairDate: item.repairDate
            ? new Date(item.repairDate).toISOString().split('T')[0]
            : null,
          inspectionDate: item.inspectionDate
            ? new Date(item.inspectionDate).toISOString().split('T')[0]
            : null,
          selected: false,
        }));
        console.log(this.disposableAssetList);
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching repair requests:', err);
        this.toastr.error('Failed to fetch repair requests');
      }
    });
  }


  private initializeFilters(): void {
    const today = new Date();
    const lastMonth = new Date();
    lastMonth.setMonth(today.getMonth() - 1);

    this.filters.fromDate = lastMonth;
    this.filters.toDate = today;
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

      this.initializeFilters();
      this.filters.searchTxt = '';
      this.filters.status = 'Pending';

      this.cdr.detectChanges();
    }
  }
  openDisposalModal(): void {
    this.selectedRows = this.disposableAssetList.filter(x => x.selected).map(x => ({
      id: x.id,
      assetInventoryId: x.assetInventoryId,
      isRepairMaintenance: true,
    }));

    if (this.selectedRows.length === 0) {
      this.toastr.warning("Please select at least one item to dispose!");
      return;
    }

    const modalEl = document.getElementById('requestAllItemsDetails');
    if (modalEl) {
      const modal = new Modal(modalEl, { backdrop: true });
      document.body.appendChild(modalEl);
      modal.show();
    }

  }
  //#region 🔹 Submit / Approve Transfers
  async submitted(): Promise<void> {

  }
  //#endregion
  //#region 🔹 Submit / Approve Transfers
  async rejected(): Promise<void> {

  }
  // 🔹 File Selection Handler
  onFileSelect(event: any, type: 'oas' | 'ack') {
    const file = event.target.files[0];
    if (type === 'oas') this.oasFile = file;
    if (type === 'ack') this.ackFile = file;
  }
  //#endregion
  oasCode = '';
  oasFile!: File;
  ackFile!: File;

  async submitAssetDisposal() {
    const payload: DisposalRequest = {
      metaData: this.selectedRows,             // e.g. [101, 102, 103]
      oasCode: this.oasCode,             // e.g. "HIL-H-2025-000123"
      oasFile: this.oasFile,             // file selected from input
      acknowledgedFile: this.ackFile     // file selected from input
    };
    const response = await this.disposalService.submitDisposal(payload);
    console.log(response)

  }

}
