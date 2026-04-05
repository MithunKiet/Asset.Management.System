import { Injectable } from '@angular/core';
import { BusyService } from '../services/busy.service';
import { HttpEvent, HttpHandler, HttpRequest } from '@angular/common/http';
import { delay, finalize, Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class LoadingInterceptor  {

  constructor(private busyService: BusyService) { }
 

  intercept(
    request: HttpRequest<unknown>,
    next: HttpHandler
  ): Observable<HttpEvent<unknown>> {
    // Check if the request has the 'X-Skip-Interceptor' header
    if (request.headers.has('X-Skip-Interceptor')) {
      const clonedRequest = request.clone({
        headers: request.headers.delete('X-Skip-Interceptor'), // Remove header before sending the request
      });
      return next.handle(clonedRequest);
    }

    // Show loading spinner for other requests
    this.busyService.busy();

    return next.handle(request).pipe(
      delay(500), // Simulate delay if needed
      finalize(() => {
        this.busyService.idle();
      })
    );
  }
  
}
