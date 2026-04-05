import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { RouterModule } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { DashboadService } from 'src/app/services/logistics/dashboad.service';
import { NgxEchartsModule } from 'ngx-echarts';
import { Modal } from 'bootstrap';
@Component({
  selector: 'app-blm-dashboard',
  standalone: true,
  imports: [CommonModule, RouterModule, NgxEchartsModule],
  templateUrl: './blm-dashboard.component.html',
  styleUrl: './blm-dashboard.component.scss'
})
export class BlmDashboardComponent implements OnInit {

  dashboardData: any;
  chartRequestStatus: any;
  chartItemStatus: any;
  chartAssetSummary: any;
  logisticsDashboardMetrics: any;
  chartTotalAssets: any;
  chartWarehouseAssets: any;

  constructor(
    private dashboadService: DashboadService,
    private toastr: ToastrService,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {
    //this.getDashboardOverview()
    this.getDashboardSummary()
  }





  getDashboardSummary(): void {
    this.dashboadService.getDashboardSummary().subscribe({
      next: (response) => {
        if (response?.isSucceeded) {
          this.logisticsDashboardMetrics = response.data;
          console.log(this.logisticsDashboardMetrics)
          this.buildTotalAssetsChart();
          this.buildWarehouseChart();
          this.cdr.detectChanges(); // 
        }
      },
      error: (err) => {
        console.error('Error fetching request details:', err);
        this.toastr.error('Error fetching request details');
      }
    });
  }
  buildTotalAssetsChart(): void {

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
        orient: 'horizontal',
        bottom: 0,
        left: 'center',
        textStyle: { fontSize: 11 }
      },

      series: [
        {
          name: 'Assets',
          type: 'pie',
          radius: ['45%', '70%'],
          label: {
            show: true,
            formatter: '{b}: {c}',
            fontSize: 12
          },
          labelLine: { show: true },
          data
        }
      ],

      // Colors (optional)
      color: [
        '#3b82f6', '#22c55e', '#ef4444', '#f59e0b', '#6366f1',
        '#14b8a6', '#d946ef', '#0ea5e9', '#84cc16', '#a855f7',
        '#dc2626', '#10b981', '#eab308', '#4b5563'
      ],

      // Total in center
      graphic: {
        type: 'text',
        left: 'center',
        top: 'center',
        style: {
          text: `Total Assets\n${totalAssets}`,
          textAlign: 'center',
          fill: '#333',
          fontSize: 16,
          fontWeight: 'bold'
        }
      }
    };
  }

  buildWarehouseChart(): void {

    const raw = this.logisticsDashboardMetrics?.warehouseAssets;

    const warehouses = [...new Set(raw.map((x: any) => x.warehouse || 'Unassigned'))];

    const assets = [...new Set(raw.map((x: any) => x.asset))];

    const series = assets.map(asset => ({
      name: asset,
      type: 'bar',
      stack: 'total',
      emphasis: { focus: 'series' },
      data: warehouses.map(wh => {
        const row = raw.find((x: any) => (x.warehouse || 'Unassigned') === wh && x.asset === asset);
        return row ? row.assetCount : 0;
      })
    }));

    this.chartWarehouseAssets = {
      tooltip: { trigger: 'axis' },
      legend: { top: 0, type: 'scroll' },
      grid: { left: 120, right: 160, bottom: 40, top: 40 },
      xAxis: { type: 'value' },
      yAxis: { type: 'category', data: warehouses },

      dataZoom: [
        {
          type: 'slider',       // Visible slider zoom
          yAxisIndex: 0,
          start: 0,             // Start position (visible %)
          end: 40               // End position (visible %) → 40% items shown at start
        },

        {
          type: 'inside',       // Mouse wheel zoom & pinch zoom
          yAxisIndex: 0
        }
      ],

      series
    };
  }







  getDashboardOverview(): void {
    this.dashboadService.getDashboardOverview().subscribe({
      next: (response) => {
        if (response?.isSucceeded) {
          this.dashboardData = response.data;
          console.log(this.dashboardData)
          this.buildRequestChart();
          this.buildItemChart();
          this.buildAssetChart();
          this.cdr.detectChanges(); // ✅ force re-render after async load

        }
      },
      error: (err) => {
        console.error('Error fetching request details:', err);
        this.toastr.error('Error fetching request details');
      }
    });
  }

  // ================================
  // 📊 1️⃣ Request Status Doughnut Chart
  // ================================

  buildRequestChart(): void {
    const data = this.dashboardData.requestStatus.map((x: any) => ({
      name: x.status,
      value: x.totalCount
    }));
    const totalRequests = data.reduce((sum: number, item: { value: number }) => sum + item.value, 0);
    this.chartRequestStatus = {

      tooltip: { trigger: 'item', formatter: '{b}: {c} ({d}%)' },
      legend: {
        orient: 'horizontal',
        bottom: 0,
        left: 'center',
        textStyle: { fontSize: 11 }
      },
      series: [
        {
          name: 'Request Status',
          type: 'pie',
          radius: ['45%', '70%'],
          label: { show: true, formatter: '{b}: {c}', fontSize: 12 },
          labelLine: { show: true },
          data
        }
      ],
      color: ['#22c55e', '#f59e0b'],
      // 🧭 Show total in center
      graphic: {
        type: 'text',
        left: 'center',
        top: 'center',
        style: {
          text: `Total Requests\n${totalRequests}`,
          textAlign: 'center',
          fill: '#333',
          fontSize: 16,
          fontWeight: 'bold',
        }
      }
    };
  }

  // ================================
  // 📊 2️⃣ Item Status Doughnut Chart
  // ================================
  buildItemChart(): void {
    const data = this.dashboardData.itemStatus.map((x: any) => ({
      name: x.status,
      value: x.totalCount
    }));
    const totalRequests = data.reduce((sum: number, item: { value: number }) => sum + item.value, 0);

    this.chartItemStatus = {

      tooltip: { trigger: 'item', formatter: '{b}: {c} ({d}%)' },
      legend: {
        orient: 'horizontal',
        bottom: 0,
        left: 'center',
        textStyle: { fontSize: 11 }
      },

      series: [
        {
          name: 'Item Status',
          type: 'pie',
          radius: ['45%', '70%'],
          label: { show: true, formatter: '{b}: {c}', fontSize: 12 },
          data
        }
      ],
      color: ['#4caf50', '#f44336', '#f59e0b'],
      // 🧭 Show total in center
      graphic: {
        type: 'text',
        left: 'center',
        top: 'center',
        style: {
          text: `Total Asset\n${totalRequests}`,
          textAlign: 'center',
          fill: '#333',
          fontSize: 16,
          fontWeight: 'bold',
        }
      }
    };
  }

  // ================================
  // 📊 3️⃣ Asset Summary Bar Chart
  // ================================
  buildAssetChart(): void {
    const grouped = this.groupBy(this.dashboardData.assetSummary || [], 'asset');
    const assets = Object.keys(grouped);
    const statuses = [...new Set((this.dashboardData.assetSummary || []).map((x: any) => x.status))];

    const series = statuses.map((status) => ({
      name: status,
      type: 'bar',
      stack: 'total',
      label: { show: true, position: 'inside', fontSize: 10 },
      data: assets.map((asset) => {
        const match = grouped[asset].find((x: any) => x.status === status);
        return match ? match.totalCount : 0;
      })
    }));

    this.chartAssetSummary = {
      //title: { text: '🏭 Asset vs. Status Summary', left: 'center', top: 10 },
      tooltip: { trigger: 'axis', axisPointer: { type: 'shadow' } },
      legend: {
        bottom: 25,        // ✅ lifted legend above zoom bar
        type: 'scroll',
        textStyle: { fontSize: 11 },
      },
      grid: { top: 70, bottom: 120, left: 70, right: 40 },
      xAxis: {
        type: 'category',
        data: assets,
        axisLabel: { interval: 0, rotate: 25, fontSize: 11 }
      },
      yAxis: { type: 'value', name: 'Total Count' },
      series,
      color: ['#22c55e', '#ef4444', '#f59e0b'],

      // 🧭 Enable Zooming
      dataZoom: [
        {
          type: 'slider',       // ✅ bottom scrollbar
          show: true,
          start: 0,
          end: 25,              // default visible % of data
          height: 20,
          bottom: 5,

        },
        {
          type: 'inside',       // ✅ zoom with mouse wheel or drag
          zoomOnMouseWheel: true,
          moveOnMouseMove: true,
          moveOnMouseWheel: true
        }
      ],

      animationDuration: 600,
    };
  }


  // Utility: group by key
  private groupBy(array: any[], key: string): Record<string, any[]> {
    return array.reduce((acc, obj) => {
      const k = obj[key];
      acc[k] = acc[k] || [];
      acc[k].push(obj);
      return acc;
    }, {});
  }
  expandedChartOption: any = {};

  expandChart(chartName: 'chartRequestStatus' | 'chartItemStatus' | 'chartAssetSummary' | 'chartTotalAssets' | 'chartWarehouseAssets', title: string): void {
    const chartMap: Record<string, any> = {
      chartRequestStatus: this.chartRequestStatus,
      chartItemStatus: this.chartItemStatus,
      chartAssetSummary: this.chartAssetSummary,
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







}
