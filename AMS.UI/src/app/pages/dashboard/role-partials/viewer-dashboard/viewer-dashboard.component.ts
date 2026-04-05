import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { NgxEchartsModule } from 'ngx-echarts';
import { ToastrService } from 'ngx-toastr';
import { SharedModule } from 'src/app/_metronic/shared/shared.module';
import { Accessory, Datacard, Laptop, Software } from 'src/app/models/dto/dashboard/user-dashboard';
import { RequestsSummaryCardComponent } from 'src/app/pages/partials/components/requests-summary-card/requests-summary-card.component';
import { DashboadService } from 'src/app/services/logistics/dashboad.service';

@Component({
  selector: 'app-viewer-dashboard',
  standalone: true,
  imports: [SharedModule, RequestsSummaryCardComponent, RouterModule, CommonModule, NgxEchartsModule, FormsModule],
  templateUrl: './viewer-dashboard.component.html',
  styleUrl: './viewer-dashboard.component.scss'
})
export class ViewerDashboardComponent {
  summaryCards: any[] = [];
  isDismmissed = true;
laptopList: Laptop[] = [];
accessoryList: Accessory[] = [];
datacardList: Datacard[] = [];
softwareList: Software[] = [];

  constructor(private cdr: ChangeDetectorRef, private toastr: ToastrService,
    private dashboardService: DashboadService,) { }

  async ngOnInit(): Promise<void> {
    await this.getdetail();
    this.cdr.detectChanges();

  }

async getdetail() {
  this.isDismmissed = false;

  this.dashboardService.getUserDashboardOverview().subscribe({
    next: (response) => {

      if (!response.isSucceeded) {
        this.toastr.error(response.message, 'Error!');
        return;
      }

      const d = response.data.summary;
      this.laptopList = response.data.laptops;
      this.accessoryList = response.data.accessories;
      this.datacardList = response.data.datacards;
      this.softwareList = response.data.softwares;

      this.summaryCards = [
        { title: 'Total Assets', value: d.totalAssets, color: '#007bff', textColor: '#fff' },
        { title: 'Total Accessories', value: d.totalAccessories, color: '#6f42c1', textColor: '#fff' },
        { title: 'Total Data Cards', value: d.totalDatacards, color: '#17a2b8', textColor: '#fff' },
        { title: 'Total Software', value: d.totalSoftware, color: '#28a745', textColor: '#fff' }
      ];

      this.cdr.detectChanges();
    },
    error: (err) => {
      console.error('Dashboard Error:', err);
      this.toastr.error('Something went wrong', 'Error!');
    }
  });
}




}
