import { ChangeDetectorRef, Component, ViewEncapsulation } from '@angular/core';

@Component({
  selector: 'app-request-details',
  templateUrl: './request-details.component.html',
  styleUrl: './request-details.component.scss',
  encapsulation: ViewEncapsulation.None
})
export class RequestDetailsComponent {
 assetProcessType: string = 'RepairMaintenance';
  constructor(private cdr: ChangeDetectorRef) {
  }

  selectAssetProcess(assetProcess: string) {
    this.assetProcessType = assetProcess;
    console.log("Selected Process:", assetProcess);
    this.cdr.detectChanges();
  }
}
