import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { firstValueFrom, Observable } from 'rxjs';
import { ApiResponse } from 'src/app/models/api-response.model';
import { environment } from 'src/environments/environment';
const API_REPAIRMAINTENANCE_URL = `${environment.apiBaseUrls.v1}logistics/assets/repair-maintenance`;
@Injectable({
  providedIn: 'root'
})
export class AssetRepairMaintenanceService {
  constructor(private http: HttpClient) { }

  /** 
   * Submits one or multiple repair & maintenance requests.
   * Uses POST to send the full payload to the backend.
   */
  async submitRepairRequests(requests: any[]): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<any>>(`${API_REPAIRMAINTENANCE_URL}`, requests)
    );
  }

  /**
   * Fetches repair & maintenance requests based on applied filters.
   * Dynamically builds HttpParams to include only valid values.
   */
  getRepairRequests(filter: any): Observable<ApiResponse<any[]>> {
    let params = new HttpParams();

    if (filter) {
      Object.entries(filter).forEach(([key, value]) => {
        if (value !== undefined && value !== null && value !== '') {
          const val =
            value instanceof Date
              ? value.toISOString()
              : typeof value === 'string'
                ? value.trim()
                : value.toString();
          params = params.set(key, val);
        }
      });
    }

    return this.http.get<ApiResponse<any[]>>(`${API_REPAIRMAINTENANCE_URL}`, {
      params,
    });
  }

/**
 * Fetches filtered repair maintenance items from the API.
 * Maps filter DTO fields to query params dynamically.
 */
getFilteredItems(filter: any): Observable<ApiResponse<any[]>> {
  let params = new HttpParams();

  if (filter) {
    Object.entries(filter).forEach(([key, value]) => {
      if (value !== undefined && value !== null && value !== '') {
        const val =
          value instanceof Date
            ? value.toISOString()
            : typeof value === 'string'
            ? value.trim()
            : value.toString();

        params = params.set(key, val);
      }
    });
  }

  return this.http.get<ApiResponse<any[]>>(
    `${API_REPAIRMAINTENANCE_URL}/items`,
    { params }
  );
}


  /**
   * Retrieves items for a given repair request by request number.
   */
  getByRequestNumberAsync(
    requestNumber: any
  ): Observable<ApiResponse<any[]>> {
    return this.http.get<ApiResponse<any[]>>(
      `${API_REPAIRMAINTENANCE_URL}/${requestNumber}/items`
    );
  }

  /**
   * Updates overall request status (e.g., Approved, Completed, Rejected).
   */
  async updateRequestStatusAsync(
    request: any
  ): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.patch<ApiResponse<any>>(
        `${API_REPAIRMAINTENANCE_URL}/status`,
        request
      )
    );
  }

  /**
   * Updates inspection date for a specific repair item.
   */
  async updateInspectionDate(
    request: any
  ): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.patch<ApiResponse<any>>(
        `${API_REPAIRMAINTENANCE_URL}/item/inspection-date`,
        request
      )
    );
  }

  /**
   * Marks an item as non-repairable after inspection.
   */
  async updateNonRepairable(
    request: any
  ): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.patch<ApiResponse<any>>(
        `${API_REPAIRMAINTENANCE_URL}/item/non-repairable`,
        request
      )
    );
  }


  exportExcelFile(filter: any): Observable<Blob> {
  let params = new HttpParams();
  if (filter) {
    Object.entries(filter).forEach(([key, value]) => {
      if (value !== undefined && value !== null && value !== '') {
        const val =
          value instanceof Date
            ? value.toISOString()
            : typeof value === 'string'
            ? value.trim()
            : value.toString();

        params = params.set(key, val);
      }
    });
  }

  const url = `${API_REPAIRMAINTENANCE_URL}/details/export`;
  return this.http.get(url, { params, responseType: 'blob' });
}



  // async submitRepairRequests(requests: any[]): Promise<ApiResponse<any>> {
  //   return await firstValueFrom(
  //     this.http.post<ApiResponse<any>>(`${API_REPAIRMAINTENANCE_URL}/requests`, requests)
  //   );
  // }



  // getRepairRequests(filter: any): Observable<ApiResponse<any[]>> {
  //   let params = new HttpParams();
  //   if (filter) {
  //     Object.entries(filter).forEach(([key, value]) => {
  //       if (value !== undefined && value !== null && value !== '') {
  //         if (value instanceof Date) {
  //           params = params.set(key, value.toISOString());
  //         } else if (typeof value === 'string') {
  //           params = params.set(key, value.trim());
  //         } else {
  //           params = params.set(key, value.toString());
  //         }
  //       }
  //     });
  //   }

  //   return this.http.get<ApiResponse<any[]>>(
  //     `${API_REPAIRMAINTENANCE_URL}/requests/filter`,
  //     { params }
  //   );
  // }


  // getByRequestNumberAsync(requestNumber: any): Observable<ApiResponse<any[]>> {
  //   return this.http.get<ApiResponse<any[]>>(`${API_REPAIRMAINTENANCE_URL}/requests/items/by-number?requestNumber=${requestNumber}`);
  // }


  // async updateRequestStatusAsync(request: any): Promise<ApiResponse<any>> {
  //   return await firstValueFrom(
  //     this.http.post<ApiResponse<any>>(`${API_REPAIRMAINTENANCE_URL}/requests/status`, request)
  //   );
  // }

  // async updateInspectionDate(request: any): Promise<ApiResponse<any>> {
  //   return await firstValueFrom(
  //     this.http.patch<ApiResponse<any>>(`${API_REPAIRMAINTENANCE_URL}/requests/inspection-date`, request)
  //   );
  // }

  // async updateNonRepairable(request: any): Promise<ApiResponse<any>> {
  //   return await firstValueFrom(
  //     this.http.patch<ApiResponse<any>>(`${API_REPAIRMAINTENANCE_URL}/requests/non-repairable`, request)
  //   );
  // }
}



