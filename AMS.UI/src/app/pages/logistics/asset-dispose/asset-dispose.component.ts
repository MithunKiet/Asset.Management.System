import { ChangeDetectorRef, Component, Input } from '@angular/core';
import { environment } from 'src/environments/environment';

@Component({
  selector: 'app-asset-dispose',
   
  templateUrl: './asset-dispose.component.html',
  styleUrl: './asset-dispose.component.scss'
})
export class AssetDisposeComponent {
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
       console.log(this.currentUser)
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
