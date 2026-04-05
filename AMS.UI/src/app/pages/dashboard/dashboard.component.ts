import { Component, Input, OnInit } from '@angular/core';
import { AuthService } from 'src/app/modules/auth/services/auth.service';
import { environment } from 'src/environments/environment';


@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss']  // ✅ Fixed `styleUrl` to `styleUrls`
})
export class DashboardComponent implements OnInit {
  @Input() currentUser: any;
  private authLocalStorageToken = `${environment.appVersion}-${environment.USERDATA_KEY}`;
  ngOnInit(): void {
    this.initializeUser();
  }
  private initializeUser(): void {
    const storedAuth = localStorage.getItem(this.authLocalStorageToken);
    if (!storedAuth) {
      return;
    }
    try {
      const parsedAuth = JSON.parse(storedAuth);
      const decodedToken = this.decodeJwtToken(parsedAuth?.authToken);
      this.currentUser = decodedToken ?? null;
      console.log('tetstfdff',this.currentUser)
    } catch (error) {
      console.error(error);
    }
  }


  private decodeJwtToken(token: string): any {
    try {
      const payload = token.split('.')[1];
      const decodedPayload = atob(payload);
      return JSON.parse(decodedPayload);
    } catch (err) {
      console.error('Invalid JWT token format:', err);
      return null;
    }
  }



}
