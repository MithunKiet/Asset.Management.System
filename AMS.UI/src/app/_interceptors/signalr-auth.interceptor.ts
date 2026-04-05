import { Injectable } from '@angular/core';
import { HttpRequest, HttpHandler, HttpEvent, HttpInterceptor } from '@angular/common/http';
import { Observable } from 'rxjs';
import { UserTrackingService } from '../services/signalR/user-tracking.service';
import { environment } from 'src/environments/environment';
import { AuthModel } from '../modules/auth/models/auth.model';

@Injectable()
export class SignalRAutoConnectInterceptor implements HttpInterceptor {
    private authLocalStorageToken = `${environment.appVersion}-${environment.USERDATA_KEY}`;

    private connected = false;

    constructor(private userTrackingService: UserTrackingService) { }

    // intercept(req: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {

    //     if (!this.connected) {
    //         const token = this.getToken();
    //         if (token) {
    //             this.userTrackingService.startConnection(token);
    //             this.connected = true;
    //         }
    //     }

    //     return next.handle(req);
    // }

    intercept(req: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {

        const token = this.getToken();
        if (token) {
            this.userTrackingService.startConnection(token);
        }

        return next.handle(req);
    }

    // //#region 🔹 Token & Claims
    public getToken(): string | null {
        const auth = this.getAuthFromLocalStorage();
        return auth?.authToken || null;
    }

    private getAuthFromLocalStorage(): AuthModel | undefined {
        try {
            const lsValue = localStorage.getItem(this.authLocalStorageToken);
            return lsValue ? (JSON.parse(lsValue) as AuthModel) : undefined;
        } catch (error) {
            console.error(error);
            return undefined;
        }
    }
}
