import { ChangeDetectorRef, Component, ViewEncapsulation } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-transactions',
  templateUrl: './transactions.component.html',
  styleUrl: './transactions.component.scss',
  encapsulation: ViewEncapsulation.None
})
export class TransactionsComponent {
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
