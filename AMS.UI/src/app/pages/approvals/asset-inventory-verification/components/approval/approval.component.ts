
import {  CommonModule } from '@angular/common';
import { environment } from 'src/environments/environment';
import { BlmApprovalComponent } from "./blm-approval/blm-approval.component";
import { AdminApprovalComponent } from "./admin-approval/admin-approval.component";
import { Component } from '@angular/core';
 

@Component({
  selector: 'app-approval',
  standalone: true,
  imports: [CommonModule, BlmApprovalComponent, AdminApprovalComponent],
  templateUrl: './approval.component.html',
  styleUrl: './approval.component.scss'
})
export class ApprovalComponent {
 role: string | null = null;
   private authLocalStorageToken = `${environment.appVersion}-${environment.USERDATA_KEY}`;
   ngOnInit(): void {
     const storedAuth = localStorage.getItem(this.authLocalStorageToken);
     if (!storedAuth) {
       return;
     }
     try {
       const parsedAuth = JSON.parse(storedAuth);
       const decodedToken = this.decodeJwtToken(parsedAuth.authToken);
       console.log(decodedToken)
       this.role = decodedToken?.role;
       console.log(this.role)
     } catch (error) {
       console.error('Error decoding auth token:', error);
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

