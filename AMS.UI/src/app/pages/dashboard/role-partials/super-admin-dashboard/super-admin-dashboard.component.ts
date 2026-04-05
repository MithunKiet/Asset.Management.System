import { ChangeDetectorRef, Component, Input } from '@angular/core';
import { SharedModule } from "../../../../_metronic/shared/shared.module";
import { RequestsSummaryCardComponent } from "src/app/pages/partials/components/requests-summary-card/requests-summary-card.component";
import { RouterModule } from '@angular/router';
import { Modal } from 'bootstrap';
import { CommonModule } from '@angular/common';
import { NgxEchartsModule } from 'ngx-echarts';
import { Organization } from 'src/app/models/dto/organization/organization';
import { IDepartment } from 'src/app/models/dto/department/department';
import { ToastrService } from 'ngx-toastr';
import { OrganizationService } from 'src/app/services/organization/organization.service';
import { DepartmentService } from 'src/app/services/department/department.service';
import { AdmindashboardDto } from 'src/app/models/dto/dashboard/admin-dashboard';
import { FormsModule } from '@angular/forms';
import { DashboadService } from 'src/app/services/logistics/dashboad.service';
import { environment } from 'src/environments/environment';

@Component({
  selector: 'app-super-admin-dashboard',
  standalone: true,
  imports: [SharedModule, RequestsSummaryCardComponent, RouterModule, CommonModule, NgxEchartsModule, FormsModule],
  templateUrl: './super-admin-dashboard.component.html',
  styleUrl: './super-admin-dashboard.component.scss'
})
export class SuperAdminDashboardComponent {

  newadmindashboard: AdmindashboardDto = new AdmindashboardDto();
  organsations: Organization[] = [];
  departments: IDepartment[] = [];
  isDismmissed = true;
  summaryCards: any[] = [];
  lastMonthName: string = '';
  currentMonthName: string = '';
  // KPI + Chart Options
  chartKpiOption: any;
  chartBarOption: any;
  chartDoughnutOption: any;
  private readonly authLocalStorageToken: string =
    `${environment.appVersion}-${environment.USERDATA_KEY}`;

  constructor(private cdr: ChangeDetectorRef, private toastr: ToastrService, private organisationService: OrganizationService,
    private departmentService: DepartmentService, private dashboardService: DashboadService,) { this.initializeUserRole(); }


  async ngOnInit(): Promise<void> {
    await this.loadOrgansiation();
    this.setDynamicMonthNames();
    await this.loadDepartment();
    if (this.newadmindashboard.organsationId > 0 && this.newadmindashboard.departmentId > 0) {
      await this.submitDetail();
      this.cdr.detectChanges();
    }
  }

  private setDynamicMonthNames(): void {
    const today = new Date();
    const monthNames = [
      'January', 'February', 'March', 'April', 'May', 'June',
      'July', 'August', 'September', 'October', 'November', 'December'
    ];
    const currentMonth = today.getMonth();
    const lastMonth = (currentMonth - 1 + 12) % 12;
    this.currentMonthName = monthNames[currentMonth];
    this.lastMonthName = monthNames[lastMonth];
  }


  private initializeUserRole(): void {
    const storedAuth = localStorage.getItem(this.authLocalStorageToken);
    if (!storedAuth) {
      return;
    }

    try {
      const parsedAuth = JSON.parse(storedAuth);
      const decodedToken = this.decodeJwtToken(parsedAuth?.authToken);
      console.log('userdetail', decodedToken);
      this.newadmindashboard.organsationId = decodedToken?.organizationId ?? null;
      this.newadmindashboard.departmentId = decodedToken?.departmentId ?? null;

    } catch (error) {
      console.error('[ManageAssetsComponent] Failed to parse stored auth:', error);
    }
  }

  private decodeJwtToken(token: string): any | null {
    try {
      const payload = token.split('.')[1];
      const decodedPayload = atob(payload);
      return JSON.parse(decodedPayload);
    } catch (error) {
      console.error('[ManageAssetsComponent] Invalid JWT token format:', error);
      return null;
    }
  }

  // ===================== 🍩 KPI Doughnut Chart =====================
  async loadOrgansiation(): Promise<void> {
    this.organisationService.getOrganizations().subscribe({
      next: (response) => {
        this.organsations = response.data; // Assuming ApiResponse has a `data` field.
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching organizations:', err);
      }
    });
  }

  async loadDepartment(): Promise<void> {
    this.departmentService.fetchDepartments().subscribe({
      next: (response) => {
        this.departments = response.data; // Assuming ApiResponse has a `data` field.
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching department:', err);
      }
    });
  }


  expandedChartOption: any = {}; // ✅ Fixes TS2339

  expandChart(chartName: 'chartKpiOption' | 'chartDoughnutOption' | 'chartBarOption', title: string): void {
    const chartMap: Record<typeof chartName, any> = {
      chartKpiOption: this.chartKpiOption,
      chartDoughnutOption: this.chartDoughnutOption,
      chartBarOption: this.chartBarOption
    };

    this.expandedChartOption = chartMap[chartName];

    const titleElement = document.getElementById('chartExpandModalLabel');
    if (titleElement) titleElement.innerText = title;

    const modalElement = document.getElementById('chartExpandModal');
    if (modalElement instanceof HTMLElement) {
      modalElement.classList.add('fade');
      const modal = new Modal(modalElement);
      modal.show();

      // ✅ Wait for modal animation & repaint before rendering chart
      setTimeout(() => {
        window.dispatchEvent(new Event('resize')); // 🔄 forces echarts to recalc
      }, 400);
    }
  }

  async submitDetail() {
    this.isDismmissed = false;
    if (this.newadmindashboard.organsationId === 0) {
      this.toastr.error('Please select a valid organization.', 'Validation Error');
      return false;
    }
    if (this.newadmindashboard.departmentId === 0) {
      this.toastr.error('Please select a valid department.', 'Validation Error');
      return false;
    }
    const response = await this.dashboardService.admindashboard(this.newadmindashboard);
    this.isDismmissed = response.isSucceeded;
    if (response.isSucceeded) {
      const d = response.data[0];
      this.summaryCards = [
        { title: `Total Inventory`, value: d.totalStockAll, color: '#007bff', textColor: '#fff' },
        { title: `Total Accessories`, value: d.totalAccessoriesAll, color: '#6f42c1', textColor: '#fff' },
        { title: `Total Software`, value: d.totalSoftwareAll, color: '#28a745', textColor: '#fff' },
        // { title: 'Total Software', value: d.totalSoftware, color: '#f8f9fa', textColor: '#000' },
        { title: `In Use Software (${d.inUseSoftwareAll} count)`, value: d.inUseSoftware, color: '#17a2b8', textColor: '#fff' },
        { title: `Expiry Software (${d.expirSoftwareAll} count)`, value: d.expirSoftware, color: '#dc3545', textColor: '#fff' },
        { title: `Total User (${d.totalUserAll} count)`, value: d.totalUser, color: '#007bff', textColor: '#fff' },
        { title: `New Added Assets (${this.currentMonthName})`, value: d.currentMonthNewStock, color: '#f8f9fa', textColor: '#000' },
        { title: `Last Month Assets (${this.lastMonthName})`, value: d.lastMonthNewStock, color: '#ffc107', textColor: '#000' },


      ];
      this.setDoughnutFromAPI(d);
      this.cdr.detectChanges();
    } else {
      this.toastr.error(response.message, 'Error!');
    }
  }

  private setDoughnutFromAPI(d: any): void {

    this.chartDoughnutOption = {
      title: {
        text: 'Inventory Status',
        left: 'center',
        top: 10
      },
      tooltip: { trigger: 'item', formatter: '{b}: {c} ({d}%)' },
      legend: { orient: 'vertical', left: 'left', top: 'middle' },

      series: [
        {
          type: 'pie',
          radius: ['45%', '70%'],
          label: {
            show: true,
            position: 'outside',
            formatter: '{b}: {c} ({d}%)',
            fontSize: 12
          },
          labelLine: { show: true, length: 15, length2: 10 },

          data: [
            { name: 'New Stock', value: d.newStockChart },
            { name: 'In Use', value: d.inUseChart },                       
            { name: 'Disposed', value: d.disposeChart },
            { name: 'In Stock', value: d.inStockChart }, 
          ]
        }
      ],

      color: ['#28a745', '#17a2b8', '#dc3545','#ffc107']
    };
  }


}