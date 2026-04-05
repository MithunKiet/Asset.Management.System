import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, Input } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { WidgetsModule } from 'src/app/_metronic/partials';
import { SharedModule } from 'src/app/_metronic/shared/shared.module';
import { DashboardService } from 'src/app/services/dashboard/dashboard.service';

@Component({
  selector: 'app-asset-procurement-summary',
  standalone: true,
  imports: [SharedModule, WidgetsModule, CommonModule, RouterModule, FormsModule],
  templateUrl: './asset-procurement-summary.component.html',
  styleUrl: './asset-procurement-summary.component.scss'
})
export class AssetProcurementSummaryComponent {
  summaryList: any[] = [];
  @Input() title: string = 'Asset Procurement Summary';
  fromYear: number | null = null;
  toYear: number | null = null;

  yearList: number[] = [];
  //#region Constructor
  constructor(

    private dashboardService: DashboardService,
    private cdr: ChangeDetectorRef,
  ) { }
  async ngOnInit() {
    const currentYear = new Date().getFullYear();
    for (let y = currentYear; y >= currentYear - 10; y--) {
      this.yearList.push(y);
    }
    this.fromYear = currentYear;
    this.toYear = currentYear;
    await this.loadProcurementSummary();
  }
  async loadProcurementSummary(): Promise<void> {
    const request = {
      departmentId: 0,
      fromYear: this.fromYear,
      toYear: this.toYear
    };
    this.dashboardService.getAssetProcurementSummary(request).subscribe({
      next: (response) => {
        this.summaryList = response.data;
        this.cdr.detectChanges();
        console.log(this.summaryList);
      },
      error: (err) => {
        console.error('Error fetching organizations:', err);
      }
    });
  }
  isYearRangeInvalid(): boolean {
    if (this.fromYear && this.toYear) {
      return this.fromYear > this.toYear;
    }
    return false;
  }
}
