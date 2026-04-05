import { ChangeDetectorRef, Component } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-view-transaction',

  templateUrl: './view-transaction.component.html',
  styleUrl: './view-transaction.component.scss'
})
export class ViewTransactionComponent {
  assetProcessType: string = 'RepairMaintenance';
  constructor(private router: Router, private cdr: ChangeDetectorRef) {
  }

  selectAssetProcess(assetProcess: string) {
    const routeMap: Record<string, string> = {
      'Disposal': '/logistics/asset-disposal',
      'Amortization': '/logistics/asset-amortization'
    };
    this.assetProcessType = assetProcess;
    const route = routeMap[assetProcess];
    if (route) {
      this.router.navigate([route]);
    } else {
      console.warn(`No route found for asset process: ${assetProcess}`);
    }
  }
}
