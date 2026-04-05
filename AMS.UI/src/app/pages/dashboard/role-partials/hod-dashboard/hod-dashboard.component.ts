import { ChangeDetectorRef, Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SharedModule } from '../../../../_metronic/shared/shared.module';
import { WidgetsModule } from '../../../../_metronic/partials/content/widgets/widgets.module';

import { AssetDashboard } from 'src/app/models/dto/dashboard/asset-dashboard.dto';
import { DashboardService } from 'src/app/services/dashboard/dashboard.service';
import { InventoryService } from 'src/app/services/inventory/inventory.service';
import { DataEncryptionService } from 'src/app/services/shared/data-encryption.service';
import { RaiseRequestService } from 'src/app/services/transaction/raiseRequest/raise-request.service';
import { RaiesRequestHeader } from 'src/app/models/dto/raiseRequest/raies-request-header.dto';
import { RouterModule } from '@angular/router';
import { RequestsSummaryCardComponent } from "src/app/pages/partials/components/requests-summary-card/requests-summary-card.component";
import { AssetProcurementSummaryComponent } from "../../asset-procurement-summary/asset-procurement-summary.component";
import { AssetProcurementSummaryYearlyComponent } from "../../asset-requirement-summary-yearly/asset-procurement-summary-yearly.component";

@Component({
  selector: 'app-hod-dashboard',
  standalone: true,
  imports: [SharedModule, WidgetsModule, CommonModule, RouterModule, RequestsSummaryCardComponent, AssetProcurementSummaryComponent],
  templateUrl: './hod-dashboard.component.html',
  styleUrl: './hod-dashboard.component.scss'
})
export class HodDashboardComponent {
  viewAllRequests() {
    throw new Error('Method not implemented.');
  }

  //#region Variables
  assetDashboard: AssetDashboard[];
  raiesRequestHeader: RaiesRequestHeader[] = [];
  assetPivotData: any[] = [];
  pivotYears: string[] = [];

  summaryYearlyList: any[] = [];

  //#endregion

  //#region Constructor
  constructor(
    private raiseRequestService: RaiseRequestService,

    private inventory: InventoryService,
    private dashboardService: DashboardService,
    private cdr: ChangeDetectorRef,
    private encryption: DataEncryptionService,
  ) { }
  //#endregion

  //#region Lifecycle
  async ngOnInit(): Promise<void> {
    // await this.hodAssetSummary();
    // await this.loadPivotData();
    await this.getAssetProcurementYearlySummary(2025);



    //await this.loadUserRaiseRequestHeaders();
  }
  //#endregion

  //#region Dashboard Summary
  async hodAssetSummary(): Promise<void> {
    this.dashboardService.hodAssetSummary().subscribe({
      next: (response) => {
        this.assetDashboard = response.data;
        this.cdr.detectChanges();
        console.log(this.assetDashboard);
      },
      error: (err) => {
        console.error('Error fetching organizations:', err);
      }
    });
  }


  async getAssetProcurementYearlySummary(year: number): Promise<void> {
    this.dashboardService.getAssetProcurementYearlySummary(year).subscribe({
      next: (response) => {
        this.summaryYearlyList = response.data;
        this.cdr.detectChanges();
        console.log(this.summaryYearlyList);
      },
      error: (err) => {
        console.error('Error fetching organizations:', err);
      }
    });
  }



  //#endregion

  //#region Pivot Data
  async loadPivotData(): Promise<void> {
    this.inventory.fatchAssetPurchaseSummary().subscribe({
      next: (res) => {
        this.assetPivotData = res.data || [];
        if (this.assetPivotData.length > 0) {
          this.pivotYears = Object.keys(this.assetPivotData[0]).filter(key => key !== 'Asset');
        }
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error loading pivot data:', err);
      }
    });
  }
  //#endregion

  //#region Navigation
  onAvailableClick(asset: AssetDashboard): void {
    const encryptedId = this.encryption.encryptData(asset.assetId);
    const url = `/assets/allocated-asstes?id=${encodeURIComponent(encryptedId)}&type=false`;
    window.open(url, '_blank');
  }

  onAllocatedClick(asset: AssetDashboard): void {
    const encryptedId = this.encryption.encryptData(asset.assetId);
    const url = `/assets/allocated-asstes?id=${encodeURIComponent(encryptedId)}&type=true`;
    window.open(url, '_blank');
  }
  //#endregion



  // async loadUserRaiseRequestHeaders(): Promise<void> {
  //   this.raiseRequestService.getRaiseRequestHeadersAsync(30).subscribe({
  //     next: (response) => {
  //       this.raiesRequestHeader = response.data;
  //       this.cdr.detectChanges();
  //       console.log(this.raiesRequestHeader);
  //     },
  //     error: (err) => {
  //       console.error('Error fetching organizations:', err);
  //     }
  //   });
  // }
  getStatusBadgeClass(status: string): string {
    switch (status?.toLowerCase()) {
      case 'approved': return 'success';
      case 'pending': return 'warning';
      case 'rejected': return 'danger';
      default: return 'secondary';
    }
  }
  statusBadge(status?: string): string {
    switch ((status || '').toLowerCase()) {
      case 'approved':
        return 'badge-success';
      case 'rejected':
        return 'badge-danger';
      case 'hold':
        return 'badge-warning';
      case 'completed':
        return 'badge-info';
      default:
        return 'badge-secondary';
    }
  }


  finalBadge(status?: string): string {
    return this.statusBadge(status);
  }

}
