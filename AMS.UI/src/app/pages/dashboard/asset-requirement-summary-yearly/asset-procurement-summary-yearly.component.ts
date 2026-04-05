import { Component, Input } from '@angular/core';
import { WidgetsModule } from 'src/app/_metronic/partials';
import { SharedModule } from 'src/app/_metronic/shared/shared.module';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-asset-procurement-summary-yearly',
  standalone: true,
  imports: [SharedModule, WidgetsModule, CommonModule, RouterModule],

  templateUrl: './asset-procurement-summary-yearly.component.html',
  styleUrl: './asset-procurement-summary-yearly.component.scss'
})
export class AssetProcurementSummaryYearlyComponent {
  @Input() summaryYearlyList: any[] = [];

  @Input() title: string = 'Asset Procurement Summary';
}
