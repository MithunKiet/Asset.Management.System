import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { firstValueFrom, Observable } from 'rxjs';
import { ApiResponse } from 'src/app/models/api-response.model';
import { environment } from 'src/environments/environment';
const API_TRANSFER_URL = `${environment.apiBaseUrls.v1}logistics/assets/transfer`;

@Injectable({
  providedIn: 'root'
})
 
export class TransferService {
  constructor(private http: HttpClient) {}

  //#region 🔹 Execute & Approve Requests

  /** Submits one or multiple repair & maintenance requests. */
  async executeManageTransferRequest(
    requests: any[]
  ): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<any>>(`${API_TRANSFER_URL}`, requests)
    );
  }

  /** Approve selected transfer items. */
  async approveTransfersDetails(selectedIds: number[]): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<any>>(`${API_TRANSFER_URL}/approve`, selectedIds)
    );
  }

  //#endregion

  
  /** Approve selected transfer items. */
  async rejectTransfersDetails(selectedIds: number[]): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<any>>(`${API_TRANSFER_URL}/reject`, selectedIds)
    );
  }

  //#endregion
  
  /** Acceptance selected transfer items. */
  async acceptanceTransfersItems(selectedIds: number[]): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<any>>(`${API_TRANSFER_URL}/acceptance`, selectedIds)
    );
  }

  //#endregion

  //#region 🔹 Get Filtered / Approved Details

  /** Fetch filtered transfer details. */
  getFilteredDetails(filter: any): Observable<ApiResponse<any[]>> {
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
      `${API_TRANSFER_URL}/details`,
      { params }
    );
  }

  /** Fetch approved transfer details. */
  getApprovedTransferDetails(filter: any): Observable<ApiResponse<any[]>> {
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
      `${API_TRANSFER_URL}/approved`,
      { params }
    );
  }

  //#endregion

  
  /** Fetch approved transfer details. */
  getInTransitTransferDetails(filter: any): Observable<ApiResponse<any[]>> {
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
      `${API_TRANSFER_URL}/in-transit`,
      { params }
    );
  }

  //#endregion

  //#region 🔹 Export File

  /** Export filtered transfer details to Excel. */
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

    const url = `${API_TRANSFER_URL}/details/export`;
    return this.http.get(url, { params, responseType: 'blob' });
  }

  //#endregion

  //#region 🔹 File Upload & Dispatch Details

  /** Upload a file for transfer detail. */
  async uploadTransferAssetFile(
    file: File,
    transferDetailId: number
  ): Promise<ApiResponse<any[]>> {
    try {
      const formData = new FormData();
      formData.append('file', file);
      return await firstValueFrom(
        this.http.post<ApiResponse<any[]>>(
          `${API_TRANSFER_URL}/${transferDetailId}/upload-file`,
          formData
        )
      );
    } catch (error) {
      console.error('File upload failed:', error);
      throw new Error('Failed to upload inventory file. Please try again.');
    }
  }

  /** Update dispatch / LR / invoice details. */
  async updateDispatchDetails(payload: any): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<any>>(
        `${API_TRANSFER_URL}/update-Dispatch-Details`,
        payload
      )
    );
  }
  async bulkUpdateDispatchDetails(payload: any[]): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<any>>(
        `${API_TRANSFER_URL}/dispatch-details/bulk-update`,
        payload
      )
    );
  }

  //#endregion
}
