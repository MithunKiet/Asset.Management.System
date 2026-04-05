import { Injectable } from '@angular/core';
import { NgxSpinnerModule, NgxSpinnerService } from 'ngx-spinner';

@Injectable({
  providedIn: 'root'
})
export class BusyService {
  busyRequestCount = 0;
  constructor(private spinnerServices: NgxSpinnerService) { }

  busy() {
    this.busyRequestCount++;
    this.spinnerServices.show(undefined, {
      type: 'timer',
      bdColor :"rgba(157,157,157,0.75)",
      color: '#f01919',
      size: "default"
    })
  }

  idle() {
    this.busyRequestCount--;
    if (this.busyRequestCount <= 0) {
      this.busyRequestCount = 0;
      this.spinnerServices.hide();
    }
  }
}
