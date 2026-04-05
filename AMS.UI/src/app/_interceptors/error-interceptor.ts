import {
  HttpEvent,
  HttpHandler,
  HttpInterceptor,
  HttpRequest,
} from '@angular/common/http';
import { Injectable, Injector } from '@angular/core';
import { Router, NavigationExtras } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { catchError, Observable, throwError } from 'rxjs';
import { AuthService } from '../modules/auth';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root',
})
export class ErrorInterceptor implements HttpInterceptor {
  private authLocalStorageToken = `${environment.appVersion}-${environment.USERDATA_KEY}`;

  constructor(
    private router: Router,
    private toastr: ToastrService,
    private injector: Injector
  ) { }

  private get authService(): AuthService {
    return this.injector.get(AuthService);
  }

  intercept(
    request: HttpRequest<unknown>,
    next: HttpHandler
  ): Observable<HttpEvent<unknown>> {
    return next.handle(request).pipe(
      catchError((res) => {
        if (res) {
          switch (res.status) {
            case 400: // Unauthorized
              if (res.error?.errors) {
                const validationMessages = this.flattenValidationErrors(res.error.errors);
                this.toastr.error(validationMessages, 'Validation Error');
              } else {
                this.toastr.error(res.error?.title || 'Bad Request', 'Error 400');
              }
              break;
            case 401: // Unauthorized
              this.handleUnauthorizedError();
              break;
            case 404: // Not Found
              this.handleNotFoundError();
              break;
            case 500: // Server Error
              {
                let errorMessage = 'Internal server error. Please try again later.';

                if (res?.error) {
                  // 🔴 FIRST PRIORITY
                  if (res.error.Message) {
                    errorMessage = res.error.Message;
                  }
                  // fallback order
                  else if (res.error.ErrorMessage) {
                    errorMessage = res.error.ErrorMessage;
                  }
                  else if (res.error.message) {
                    errorMessage = res.error.message;
                  }
                  else if (typeof res.error === 'string') {
                    errorMessage = res.error;
                  }
                }

                this.toastr.error(errorMessage, 'Error');
                break;
              }
            default:
              //this.handleDefaultError();
              this.toastr.error(res.statusText, 'Error');
              //console.error('Unhandled error:', res);
              break;
          }
        }
        return throwError(() => res);
      })
    );
  }

  private handleUnauthorizedError(): void {
    const hadActiveSession = !!localStorage.getItem(this.authLocalStorageToken);

    // Clear session data
    localStorage.removeItem(this.authLocalStorageToken);
    localStorage.removeItem('user');
    this.authService.resetCurrentUser();

    if (hadActiveSession) {
      // Session expired — redirect to login
      this.authService.logout();
      this.toastr.error('Please log in to continue.', 'Unauthorized');
    }
    // If user had no session, they were on a public route — do NOT redirect
  }

  private handleNotFoundError(): void {
    this.router.navigateByUrl('/not-found');
    console.warn('404 - Not Found');
  }

  private handleServerError(errorDetails: any): void {
    const navigationExtras: NavigationExtras = {
      state: { error: errorDetails },
    };
    this.router.navigateByUrl('/server-error', navigationExtras);
    console.error('500 - Server Error:', errorDetails);
  }

  private handleDefaultError(): void {
    this.toastr.error('Something unexpected went wrong.', 'Error');
  }
  private flattenValidationErrors(errors: any): string {
    return Object.entries(errors)
      .map(([field, messages]) => {
        if (Array.isArray(messages)) {
          return `${field}: ${messages.join(', ')}`;
        }
        return `${field}: ${messages}`;
      })
      .join(' | ');
  }

}
