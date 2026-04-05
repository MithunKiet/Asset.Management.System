import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { JwtPayload } from 'src/app/models/jwt-payload.model';
import { AuthUtilityService } from 'src/app/services/_utilities/auth-utility.service';

@Component({
  selector: 'app-asset-amortization',
  templateUrl: './asset-amortization.component.html',
  styleUrl: './asset-amortization.component.scss'
})
export class AssetAmortizationComponent implements OnInit {
  assetProcessType: string = 'RequestAmortization';
  currentUserIdentity: JwtPayload | null = null;


  constructor(private router: Router, private cdr: ChangeDetectorRef, private authUtilityService: AuthUtilityService,) {
    this.currentUserIdentity = this.authUtilityService.getCurrentUserIdentity();
    console.log('Current User Identity:', this.currentUserIdentity);
    if (this.currentUserIdentity?.role?.toLocaleLowerCase() == 'admin') {
      this.assetProcessType = 'ApprovalAmortization';
    }

  }
  ngOnInit(): void {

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
  goBack() {
    if (this.currentUserIdentity?.role?.toLocaleLowerCase() == 'admin') {
      this.router.navigate(['/logistics/view/transaction']);
    } else {
      this.router.navigate(['/logistics/transaction']);
    }
  }
}
