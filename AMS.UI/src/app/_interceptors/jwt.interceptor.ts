import { Injectable, Injector } from '@angular/core';
import {
  HttpRequest,
  HttpHandler,
  HttpEvent,
  HttpInterceptor
} from '@angular/common/http';
import { Observable } from 'rxjs';
import { AuthService } from '../modules/auth';
import { UserModel } from '../modules/auth';
import { take } from 'rxjs/operators';

@Injectable()
export class JwtInterceptor implements HttpInterceptor {
  constructor(private injector: Injector) {}
  private get authService(): AuthService {
    return this.injector.get(AuthService);
  }
  intercept(request: HttpRequest<unknown>, next: HttpHandler): Observable<HttpEvent<unknown>> {
    let currentUser: UserModel | undefined;
    this.authService.currentUser1$.pipe(take(1)).subscribe(user => {
      currentUser = user;
    });
  
    if (currentUser?.authToken) {
      request = request.clone({
        setHeaders: {
          Authorization: `Bearer ${this.authService.getToken() || ''}`
        }
      });
    }
  
    return next.handle(request);
  }
}
