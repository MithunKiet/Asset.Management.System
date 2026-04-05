import { Component, Input, OnInit } from '@angular/core';
import { environment } from 'src/environments/environment';

@Component({
  selector: 'app-asset-verification',
  templateUrl: './asset-verification.component.html',
  styleUrl: './asset-verification.component.scss'
})
export class AssetVerificationComponent implements OnInit {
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
      this.currentUser = this.decodeJwtToken(parsedAuth?.authToken) ?? null;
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
  get roles(): string[] {
    const roles = this.currentUser?.roles ?? this.currentUser?.role ?? this.currentUser?.Role;

    if (!roles) return [];

    return Array.isArray(roles)
      ? roles.map((r: string) => `${r}`.toUpperCase())
      : [`${roles}`.toUpperCase()];
  }

  hasRole(...requiredRoles: string[]): boolean {
    const normalizedRequiredRoles = requiredRoles.map(r => r.toUpperCase());
    return this.roles.some(role => normalizedRequiredRoles.includes(role));
  }
}
