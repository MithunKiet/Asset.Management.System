import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { firstValueFrom, Observable } from 'rxjs';
import { ApiResponse } from 'src/app/models/api-response.model';
import { DisposalDetailsRequest } from 'src/app/models/dto/logistics/disposal/disposal-details-request';
import { DisposalRequest } from 'src/app/models/dto/logistics/disposal/disposal-request';
import { environment } from 'src/environments/environment';
const API_ASSET_DISPOSAL_BASE_URL = `${environment.apiBaseUrls.v1}logistics/assets/disposal`;

@Injectable({
  providedIn: 'root'
})
export class AssetDisposalService {

  constructor(private http: HttpClient) { }

  fetchDisposalApprovalList(filter: any): Observable<ApiResponse<any[]>> {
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
      `${API_ASSET_DISPOSAL_BASE_URL}/approval/list`,
      { params }
    );
  }

  fetchOASCodeApprovalList(filter: any): Observable<ApiResponse<any[]>> {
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
      `${API_ASSET_DISPOSAL_BASE_URL}/oascode/approval-list`,
      { params }
    );
  }


  fetchAssetsReadyForFinalDisposal(filter: any): Observable<ApiResponse<any[]>> {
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
      `${API_ASSET_DISPOSAL_BASE_URL}/final-disposal/list`,
      { params }
    );
  }

  async executeManageDisposalRequest(requests: any[]): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<any>>(`${API_ASSET_DISPOSAL_BASE_URL}`, requests)
    );
  }

  async submitDisposalRequest(request: DisposalDetailsRequest): Promise<ApiResponse<any>> {
    // Example metadata
    const formData = new FormData();
    if (request.files && request.files.length > 0) {
      for (const file of request.files) {
        formData.append('Files', file);
      }
    }
    formData.append('MetaDataRaw', JSON.stringify(request.metaData));
    return await firstValueFrom(
      this.http.post<ApiResponse<any>>(
        `${API_ASSET_DISPOSAL_BASE_URL}`, formData
      )
    );
  }

  async submitQuotationRequest(request: DisposalDetailsRequest): Promise<ApiResponse<any>> {
    // Example metadata
    const formData = new FormData();
    if (request.files && request.files.length > 0) {
      for (const file of request.files) {
        formData.append('Files', file);
      }
    }
    formData.append('MetaDataRaw', JSON.stringify(request.metaData));
    return await firstValueFrom(
      this.http.post<ApiResponse<any>>(
        `${API_ASSET_DISPOSAL_BASE_URL}/upload/quotation`, formData
      )
    );
  }

  getRequestDocuments(requestNumber: string): Observable<ApiResponse<any[]>> {
    return this.http.get<ApiResponse<any[]>>(
      `${API_ASSET_DISPOSAL_BASE_URL}/documents/by-request/${requestNumber}`
    );
  }

  getRequestQuotationDocuments(requestNumber: string): Observable<ApiResponse<any[]>> {
    return this.http.get<ApiResponse<any[]>>(
      `${API_ASSET_DISPOSAL_BASE_URL}/documents/quotation/${requestNumber}`
    );
  }

  async processDisposalRequest(payload: any): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<any>>(`${API_ASSET_DISPOSAL_BASE_URL}/approval`, payload)
    );
  }

  async updateOASCode(payload: any): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<any>>(`${API_ASSET_DISPOSAL_BASE_URL}/update-oascode`, payload)
    );
  }

  async proceedToDispose(request: DisposalDetailsRequest): Promise<ApiResponse<any>> {
    const formData = new FormData();
    if (request.files && request.files.length > 0) {
      for (const file of request.files) {
        formData.append('Files', file);
      }
    }
    formData.append('MetaDataRaw', JSON.stringify(request.metaData));
    return await firstValueFrom(
      this.http.post<ApiResponse<any>>(
        `${API_ASSET_DISPOSAL_BASE_URL}/final-disposal/proceed`, formData
      )
    );
  }

  fetchDisposalApprovalforUploadQuatation(filter: any): Observable<ApiResponse<any[]>> {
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
      `${API_ASSET_DISPOSAL_BASE_URL}/quotation-upload-list`,
      { params }
    );
  }

  async submitDisposal(request: DisposalRequest): Promise<ApiResponse<any>> {
    const metaData = [
      { id: 1, assetInventoryId: 12, isRepairMaintenance: false },
      { id: 2, assetInventoryId: 13, isRepairMaintenance: true }
    ];

    const formData = new FormData();
    formData.append('OASCode', request.oasCode);
    formData.append('OASFile', request.oasFile);
    formData.append('AcknowledgedFile', request.acknowledgedFile);

    // ✅ append as JSON string with correct key name
    formData.append('MetaDataRaw', JSON.stringify(metaData));
    for (const pair of formData.entries()) {
      console.log(pair[0], pair[1]);
    }
    // 🔹 Send POST request to your .NET API endpoint 
    return await firstValueFrom(
      this.http.post<ApiResponse<any>>(`${API_ASSET_DISPOSAL_BASE_URL}/submit`, formData)
    );
  }

  async uploadDisposalFiles(files: File[], disposalDetailId: number): Promise<ApiResponse<any>> {
    try {
      const formData = new FormData();
      files.forEach(file => formData.append('files', file));

      return await firstValueFrom(
        this.http.post<ApiResponse<any>>(
          `${API_ASSET_DISPOSAL_BASE_URL}/${disposalDetailId}/upload-file`,
          formData
        )
      );
    } catch (error) {
      console.error('File upload failed:', error);
      throw new Error('Failed to upload disposal files. Please try again.');
    }
  }
}
