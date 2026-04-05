import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { Modal } from 'bootstrap';
import { EChartsOption } from 'echarts';
import { NgxEchartsModule } from 'ngx-echarts';
import { ToastrService } from 'ngx-toastr';
import { DashboadService } from 'src/app/services/logistics/dashboad.service';
import { FormsModule } from '@angular/forms';
import { WarehouseService } from 'src/app/services/warehouse/warehouse.service';
import { AssetDashboardRequestDto } from 'src/app/models/dto/logistics/dashboard/asset-dashboard-request.dto';
import { AuthUtilityService } from 'src/app/services/_utilities/auth-utility.service';
import { JwtPayload } from 'src/app/models/jwt-payload.model';
import { MatFormFieldModule } from "@angular/material/form-field";
import { MatDatepickerModule } from "@angular/material/datepicker";
import { MatInputModule } from '@angular/material/input';
import { MatNativeDateModule } from '@angular/material/core';
import { Region } from 'src/app/models/dto/region/region';
import { RegionService } from 'src/app/services/regions/region.service';

@Component({
  selector: 'app-logistic-admin-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    RouterModule,
    NgxEchartsModule,
    MatFormFieldModule,
    MatInputModule,
    MatDatepickerModule,
    MatNativeDateModule
  ],
  templateUrl: './logistic-admin-dashboard.component.html',
  styleUrl: './logistic-admin-dashboard.component.scss'
})
export class LogisticAdminDashboardComponent implements OnInit {

  //#region === Properties ===

  currentUserIdentity: JwtPayload | null = null;

  selectedWarehouse: any;
  selectedRegion: any;
  warehouseList: any[] = [];

  dashboardData: any;
  chartRequestStatus: any;
  chartItemStatus: any;
  chartAssetSummary: any;

  logisticsDashboardMetrics: any;
  logisticsDashboardPendingRequests: any;
  chartTotalAssets: any;
  chartOwnershipAssets: any;
  chartWarehouseAssets: any;
  regions: Region[] = [];

  filter: AssetDashboardRequestDto = {
    departmentId: 0,
    warehouseId: 0
  };

  filters: any = {
    regionId: 0,
    warehouseId: 0,
    fromDate: null as Date | null,
    toDate: null as Date | null
  };

  //#endregion


  //#region === Constructor ===

  constructor(
    private authUtilityService: AuthUtilityService,
    private dashboadService: DashboadService,
    private toastr: ToastrService,
    private cdr: ChangeDetectorRef,
    private warehouseService: WarehouseService,
    private router: Router,
    private regionService: RegionService
  ) { }

  //#endregion


  //#region === Lifecycle Hook ===

  async ngOnInit(): Promise<void> {
    this.currentUserIdentity = this.authUtilityService.getCurrentUserIdentity();
    this.initializeFilters();
    this.loadRegions();
    await this.getActiveWarehouses();
    this.getDashboardSummary();
    this.getWarehousePendingRequests();
    if (this.currentUserIdentity?.role?.toLowerCase() === 'blm') {
      this.filter.warehouseId = Number(this.currentUserIdentity?.warehouseId ?? 0);
    }
    this.cdr.detectChanges();
  }

  //#endregion


  private initializeFilters(): void {
    const today = new Date();
    const lastMonth = new Date();

    lastMonth.setMonth(today.getMonth() - 1);
    this.filters.fromDate = lastMonth;
    this.filters.toDate = today;
  }


  //#region === Warehouse List ===

  private getActiveWarehouses(): Promise<void> {
    return new Promise((resolve, reject) => {
      this.warehouseService.fatchActiveWarehouses().subscribe({
        next: (response) => {

          const list = response?.data ?? [];
          this.warehouseList = list;

          if (this.currentUserIdentity?.role?.toLowerCase() === 'blm') {

            const userWhId = Number(this.currentUserIdentity?.warehouseId ?? 0);

            this.filter.warehouseId = userWhId;

            this.selectedWarehouse = this.warehouseList.find(
              (x: any) => x.id === userWhId
            );

            this.warehouseList = list.filter((x: any) => x.id === userWhId);
          }

          this.cdr.detectChanges();
          resolve();
        },
        error: (err) => reject(err)
      });
    });
  }


  onWarehouseFilterChange(): void {
    this.selectedWarehouse = this.warehouseList.find(
      (x: any) => x.id === Number(this.filter.warehouseId)
    );

    this.getDashboardSummary();
  }


  getClassColor(cls: string) {
    return {
      'class-a': cls === 'A',
      'class-b': cls === 'B',
      'class-c': cls === 'C',
      'class-d': cls === 'D'
    };
  }

  //#endregion


  //#region === Dashboard Summary ===

  private getDashboardSummary(): void {
    this.dashboadService.getLogisticsDashboardSummary(this.filter).subscribe({
      next: (response) => {

        if (response?.isSucceeded) {

          this.logisticsDashboardMetrics = response.data;

          this.OwnershipAssetsChart();
          this.buildTotalAssetsChart();
          this.buildWarehouseChart();

          this.cdr.detectChanges();
        }
      },
      error: () => this.toastr.error('Error fetching request details')
    });
  }


  private getWarehousePendingRequests(): void {
    this.dashboadService.getWarehousePendingRequests(this.filters).subscribe({
      next: (response) => {

        if (response?.isSucceeded) {

          this.logisticsDashboardPendingRequests = response.data;
          this.prepareStatusCharts(this.logisticsDashboardPendingRequests);

          this.cdr.detectChanges();
        }
      },
      error: () => this.toastr.error('Error fetching request details')
    });
  }

  //#endregion


  applyFilters() {
    this.getWarehousePendingRequests();
  }


  //#region === Ownership Assets Chart ===

  private OwnershipAssetsChart(): void {

    const data = this.logisticsDashboardMetrics?.ownershipAssets.map((x: any) => ({
      name: x.ownershipCode,
      value: x.assetCount
    }));

    const totalAssets = data.reduce((sum: number, item: any) => sum + item.value, 0);

    this.chartOwnershipAssets = {
      tooltip: {
        trigger: 'item',
        formatter: '{b}: {c} ({d}%)'
      },
      legend: {
        show: false,
        bottom: 0,
        left: 'center'
      },
      series: [
        {
          name: 'Assets',
          type: 'pie',
          radius: ['45%', '70%'],
          label: {
            show: true,
            formatter: '{b}: {c}'
          },
          data
        }
      ],
      graphic: {
        type: 'text',
        left: 'center',
        top: 'center',
        style: {
          text: `Total Assets\n${totalAssets}`,
          textAlign: 'center',
          fontSize: 12,
          fontWeight: 'bold',
          cursor: 'pointer'
        }
      }
    };
  }

  //#endregion


  //#region === Total Assets Pie Chart ===

  private buildTotalAssetsChart(): void {

    const data = this.logisticsDashboardMetrics?.totalAssets.map((x: any) => ({
      name: x.asset,
      value: x.assetCount
    }));

    const totalAssets = data.reduce((sum: number, item: any) => sum + item.value, 0);

    this.chartTotalAssets = {
      tooltip: {
        trigger: 'item',
        formatter: '{b}: {c} ({d}%)'
      },
      legend: {
        show: false,
        bottom: 0,
        left: 'center'
      },
      series: [
        {
          name: 'Assets',
          type: 'pie',
          radius: ['45%', '70%'],
          label: {
            show: true,
            formatter: '{b}: {c}'
          },
          data
        }
      ],
      graphic: {
        type: 'text',
        left: 'center',
        top: 'center',
        style: {
          text: `Total Assets\n${totalAssets}`,
          textAlign: 'center',
          fontSize: 12,
          fontWeight: 'bold',
          cursor: 'pointer'
        },
        onclick: () => this.navigateToManageAsset()
      }
    };
  }

  //#endregion


  navigateToManageAsset() {
    this.router.navigate(['/assets/manageasset']);
  }


  //#region === Warehouse Chart ===
  private buildWarehouseChart(): void {


    const raw = this.logisticsDashboardMetrics?.warehouseAssets || [];

    // Warehouses
    const warehouses = [...new Set(
      raw.map((x: any) => x.warehouse || 'Unassigned')
    )];

    // 🔹 Asset-wise total (across all warehouses)
    const assetTotals = raw.reduce((acc: any, cur: any) => {
      acc[cur.asset] = (acc[cur.asset] || 0) + Number(cur.assetCount || 0);
      return acc;
    }, {});

    // 🔹 REMOVE ALL ZERO ASSETS
    const validAssets = Object.keys(assetTotals)
      .filter(asset => assetTotals[asset] > 0);

    // 🔹 Build series ONLY for non-zero assets
    const series = validAssets.map(asset => ({
      name: asset,
      type: 'bar',
      stack: 'total',
      emphasis: { focus: 'series' },
      data: warehouses.map(wh => {
        const row = raw.find((x: any) =>
          (x.warehouse || 'Unassigned') === wh && x.asset === asset
        );
        return row ? Number(row.assetCount || 0) : 0;
      })
    }));

    this.chartWarehouseAssets = {
      tooltip: {
        confine: true,
        trigger: 'axis',
        axisPointer: { type: 'shadow' },
        textStyle: { fontSize: 10 },

        formatter: (params: any[]) => {
          const nonZero = params.filter(p => Number(p.value) > 0);
          if (!nonZero.length) {
            return '';
          }
          let html = `<b>${nonZero[0].axisValue}</b><br/>`;

          nonZero.forEach(p => {
            html += `<div style="display:flex;justify-content:space-between;gap:10px;">
            <span>
            <span style="
              display:inline-block;
              width:8px;
              height:8px;
              background:${p.color};
              border-radius:50%;
              margin-right:6px;">
            </span>
            ${p.seriesName}
            </span>
            <b>${p.value}</b>
            </div>`;
          });
          return html;
        }
      }
      ,
      legend: {
        top: 0,
        left: 'center',   // ✅ CENTER
        type: 'scroll',
        textStyle: { fontSize: 10 }
      },
      grid: { left: 120, right: 160, bottom: 40, top: 40 },
      xAxis: { type: 'value', textStyle: { fontSize: 10 } },
      yAxis: { type: 'category', data: warehouses, textStyle: { fontSize: 10 } },
      dataZoom: [
        {
          type: 'slider', yAxisIndex: 0, start: 0,
          end: 50
        },
        {
          type: 'inside', yAxisIndex: 0, start: 0,
          end: 50
        }
      ],
      series
    };
  }

  // private buildWarehouseChart(): void {

  //   const raw = this.logisticsDashboardMetrics?.warehouseAssets;

  //   const warehouses = [...new Set(raw.map((x: any) => x.warehouse || 'Unassigned'))];
  //   const assets = [...new Set(raw.map((x: any) => x.asset))];

  //   const series = assets.map(asset => ({
  //     name: asset,
  //     type: 'bar',
  //     stack: 'total',
  //     emphasis: { focus: 'series' },
  //     data: warehouses.map(wh => {
  //       const row = raw.find((x: any) =>
  //         (x.warehouse || 'Unassigned') === wh && x.asset === asset
  //       );
  //       return row ? row.assetCount : 0;
  //     })
  //   }));

  //   this.chartWarehouseAssets = {
  //     tooltip: {
  //       trigger: 'axis',
  //       textStyle: { fontSize: 10 }
  //     },
  //     legend: {
  //       top: 0,
  //       type: 'scroll',
  //       textStyle: { fontSize: 10 }
  //     },
  //     grid: { left: 120, right: 160, bottom: 40, top: 40 },
  //     xAxis: { type: 'value', textStyle: { fontSize: 10 } },
  //     yAxis: { type: 'category', data: warehouses, textStyle: { fontSize: 10 } },
  //     dataZoom: [
  //       { type: 'slider', yAxisIndex: 0, start: 0, end: 100 },
  //       { type: 'inside', yAxisIndex: 0 }
  //     ],
  //     series
  //   };
  // }

  //#endregion


  expandedChartOption: any = {};

  expandChart(chartName: 'chartOwnershipAssets' | 'chartTotalAssets' | 'chartWarehouseAssets', title: string): void {
    const chartMap: Record<string, any> = {
      chartOwnershipAssets: this.chartOwnershipAssets,
      chartTotalAssets: this.chartTotalAssets,
      chartWarehouseAssets: this.chartWarehouseAssets
    };

    this.expandedChartOption = chartMap[chartName];

    const titleElement = document.getElementById('chartExpandModalLabel');
    if (titleElement) titleElement.innerText = title;

    const modalElement = document.getElementById('chartExpandModal');
    if (modalElement instanceof HTMLElement) {
      const modal = new Modal(modalElement);
      modal.show();
    }
  }


  //#region === Regions ===

  async loadRegions(): Promise<void> {
    this.regionService.getActivatedRegions().subscribe({
      next: (response) => {

        const list = response?.data ?? [];
        this.regions = list;

        if (this.currentUserIdentity?.role?.toLowerCase() === 'blm') {

          const userWhId = Number(this.currentUserIdentity?.warehouseId ?? 0);

          this.filters.regionId = userWhId;

          this.selectedRegion = this.regions.find(
            (x: any) => x.id === userWhId
          );

          this.regions = list.filter((x: any) => x.id === userWhId);
        }

        this.cdr.detectChanges();
      },
      error: (err) => console.error('Error fetching organizations:', err)
    });
  }


  async onRegionChange(event: Event): Promise<void> {
    const selectedRegionId = Number((event.target as HTMLSelectElement).value);

    if (selectedRegionId === 0) {
      this.getActiveWarehouses();
      return;
    }

    this.getActiveWarehousesByRegion(selectedRegionId);
  }


  async getActiveWarehousesByRegion(regionId: number): Promise<void> {
    this.warehouseService.fatchActiveWarehousesByRegion(regionId).subscribe({
      next: (response) => {

        const list = response?.data ?? [];
        this.warehouseList = list;

        if (this.currentUserIdentity?.role?.toLowerCase() === 'blm') {

          const userWhId = Number(this.currentUserIdentity?.warehouseId ?? 0);

          this.filters.warehouseId = userWhId;

          this.selectedWarehouse = this.warehouseList.find(
            (x: any) => x.id === userWhId
          );

          this.warehouseList = list.filter((x: any) => x.id === userWhId);
        }

        this.cdr.detectChanges();
      },
      error: (err) => console.error('Error fetching organizations:', err)
    });
  }

  //#endregion


  pendingCountsChartOption: EChartsOption = {};


  preparePendingCountsChart(data: any): void {

    const repair = data.repairItems?.length ?? 0;
    const disposal = data.disposalItems?.length ?? 0;
    const transfer = data.transferItems?.length ?? 0;
    const amortization = data.amortizationItems?.length ?? 0;

    this.pendingCountsChartOption = {
      tooltip: {
        trigger: 'item',
        formatter: '{b} : {c} ({d}%)'
      },
      legend: {
        bottom: 0,
        orient: 'horizontal'
      },
      series: [
        {
          name: 'Pending Requests',
          type: 'pie',
          radius: ['45%', '70%'],
          avoidLabelOverlap: false,
          label: {
            show: true,
            formatter: '{b}: {c}'
          },
          labelLine: { show: true },
          data: [
            { value: repair, name: 'Repair' },
            { value: disposal, name: 'Disposal' },
            { value: transfer, name: 'Transfer' },
            { value: amortization, name: 'Amortization' }
          ],
          color: ['#1f77b4', '#ff7f0e', '#2ca02c', '#9467bd']
        }
      ]
    };
  }


  repairStatusChart!: EChartsOption;
  disposalStatusChart!: EChartsOption;
  transferStatusChart!: EChartsOption;
  amortizationStatusChart!: EChartsOption;


  prepareStatusCharts(data: any): void {
    this.repairStatusChart =
      this.buildDynamicStatusChart(data.repairItems, 'Repair Status');

    this.disposalStatusChart =
      this.buildDynamicStatusChart(data.disposalItems, 'Disposal Status');

    this.transferStatusChart =
      this.buildDynamicStatusChart(data.transferItems, 'Transfer Status');

    this.amortizationStatusChart =
      this.buildDynamicStatusChart(data.amortizationItems, 'Purchase');
  }


  // buildDynamicStatusChart(items: any[], title: string): EChartsOption {

  //   let data: any[] = [];

  //   if (title === 'Purchase') {

  //     const purchaseTypes = [...new Set(items.map(i => i.purchaseType))];

  //     data = purchaseTypes.map(pt => ({
  //       name: pt ?? 'Unknown',
  //       value: items.filter(i => i.purchaseType === pt).length
  //     }));

  //   } else {

  //     const statuses = [...new Set(items.map(i => i.status))];

  //     data = statuses.map(s => ({
  //       name: s ?? 'Unknown',
  //       value: items.filter(i => i.status === s).length
  //     }));
  //   }

  //   return {
  //     title: {
  //       text: title,
  //       left: 'center',
  //       textStyle: { fontSize: 12 }
  //     },
  //     tooltip: { trigger: 'item' },
  //     legend: { bottom: 0, type: 'scroll' },
  //     series: [
  //       {
  //         name: title,
  //         type: 'pie',
  //         radius: ['40%', '65%'],
  //         label: {
  //           show: true,
  //           formatter: '{b}: {c}'
  //         },
  //         data,
  //         color: [
  //           '#1abc9c', '#3498db', '#9b59b6', '#f1c40f',
  //           '#e67e22', '#e74c3c', '#2ecc71', '#16a085'
  //         ]
  //       }
  //     ]
  //   };
  // }

  buildDynamicStatusChart(items: any[], title: string): EChartsOption {

    type PurchaseType = 'Direct Purchase' | 'Amortized';

    const COLORS = {
      purchaseType: {
        'Direct Purchase': '#3498db',
        'Amortized': '#e67e22'
      },
      status: {
        'Pending': '#f1c40f',
        'Approved': '#2ecc71',
        'Rejected': '#e74c3c',
        'In-Transit': '#3498db',
        'Completed': '#1abc9c',
        'Cancelled': '#9b59b6',
        'Disposal': '#e67e22'
      },
      default: '#7f8c8d'
    } as const;

    let data: any[] = [];

    // PURCHASE CHART
    if (title === 'Purchase') {

      const types = [...new Set(items.map(i => i.purchaseType))];

      data = types.map(t => {
        const pt = t as PurchaseType; // ✔ type assertion
        return {
          name: t ?? 'Unknown',
          value: items.filter(i => i.purchaseType === t).length,
          itemStyle: {
            color: COLORS.purchaseType[pt] ?? COLORS.default
          }
        };
      });
    }

    // STATUS CHART
    else {

      const statuses = [...new Set(items.map(i => i.status))];

      data = statuses.map(s => ({
        name: s ?? 'Unknown',
        value: items.filter(i => i.status === s).length,
        itemStyle: {
          color: COLORS.status[s as keyof typeof COLORS.status]
            ?? COLORS.default
        }
      }));
    }

    return {
      title: {
        text: title,
        left: 'center',
        textStyle: { fontSize: 12 }
      },
      tooltip: { trigger: 'item' },
      legend: { bottom: 0, type: 'scroll' },
      series: [
        {
          name: title,
          type: 'pie',
          radius: ['40%', '65%'],
          data
        }
      ]
    };
  }



}
