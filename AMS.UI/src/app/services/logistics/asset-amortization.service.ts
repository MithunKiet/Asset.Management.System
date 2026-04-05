import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { firstValueFrom, Observable } from 'rxjs';
import { ApiResponse } from 'src/app/models/api-response.model';
import { DisposalDetailsRequest } from 'src/app/models/dto/logistics/disposal/disposal-details-request';
import { environment } from 'src/environments/environment';
const API_AMORTIZATION_URL = `${environment.apiBaseUrls.v1}logistics/assets/amortization`;

@Injectable({
  providedIn: 'root'
})
export class AssetAmortizationService {

  constructor(private http: HttpClient) { }


  async executeManageAmortizationRequest(requests: any): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<any>>(`${API_AMORTIZATION_URL}`, requests)
    );
  }



  /** Fetch Amortization Details. */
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
      `${API_AMORTIZATION_URL}/details`,
      { params }
    );
  }

  /** Fetch Amortization Detail. */
  getAmortizationDetail(detailId: Number): Observable<ApiResponse<any[]>> {
   
    return this.http.get<ApiResponse<any[]>>(
      `${API_AMORTIZATION_URL}/details/${detailId}`
    );
  }

  /** Fetch filtered transfer details. */
  getAmortizedAndDirectPurchaseAssets(filter: any): Observable<ApiResponse<any[]>> {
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
      `${API_AMORTIZATION_URL}/assets/amortization-type`,
      { params }
    );
  }



  getAssetsWithUploadedQuotationsAsync(filter: any): Observable<ApiResponse<any[]>> {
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
      `${API_AMORTIZATION_URL}/assets/quotations/uploaded`,
      { params }
    );
  }



  fetchApprovedAmortizationDetails(filter: any): Observable<ApiResponse<any[]>> {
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
      `${API_AMORTIZATION_URL}/approved-details`,
      { params }
    );
  }


  /** Approve selected transfer items. */
  async approveAmortizationDetails(payload: any): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<any>>(`${API_AMORTIZATION_URL}/approve`, payload)
    );
  }

  //#endregion


  /** Approve selected transfer items. */
  async rejectAmortizationDetails(selectedIds: number[]): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<any>>(`${API_AMORTIZATION_URL}/reject`, selectedIds)
    );
  }

  //#endregion

  async uploadAmortizationDocument(files: FileList, amortizationDetailId: number): Promise<ApiResponse<any>> {
    const formData = new FormData();
    if (files && files.length > 0) {
      for (const file of files) {
        formData.append('Files', file);
      }
    }
    return await firstValueFrom(
      this.http.post<ApiResponse<any>>(
        `${API_AMORTIZATION_URL}/${amortizationDetailId}/upload-quotation`, formData
      )
    );
  }
  async deleteQuatationDocuments(detailId: number): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.delete<ApiResponse<any>>(`${API_AMORTIZATION_URL}/quatation-documents?detailId=${detailId}`));
  }

  async submitAmortizationPurchaseOrder(request: DisposalDetailsRequest): Promise<ApiResponse<any>> {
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
        `${API_AMORTIZATION_URL}/purchase-order/submit`, formData
      )
    );
  }



  async manageAssetAmortizationInstallment(requests: any): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<any>>(`${API_AMORTIZATION_URL}/installments`, requests)
    );
  }



}
