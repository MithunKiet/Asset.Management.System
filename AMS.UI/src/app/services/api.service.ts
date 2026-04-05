import { Injectable } from '@angular/core';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root', // Ensures it's a singleton
})
export class ApiService {
  constructor() {}

  getApiAuthUrl(version: 'v1' | 'v2'): string {
    return `${environment.apiBaseUrls[version]}auth`;
  }
}