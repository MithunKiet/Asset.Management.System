import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { FilterModel } from 'ag-grid-community/dist/types/src/interfaces/iFilter';
import { firstValueFrom, Observable } from 'rxjs';
import { ApiResponse } from 'src/app/models/api-response.model';
import { FilterUtils } from 'src/app/services/utils/filter-utils';
import { environment } from 'src/environments/environment';


const ASSETINV_VERIFICATION_API_URL = `${environment.apiBaseUrls.v1}asset-inventory-verification`;

@Injectable({
  providedIn: 'root'
})
export class AssetInventoryVerificationService {

  constructor(private http: HttpClient) { }

  getAssetInventoryApprovalsPaginated(offset: number, limit: number, sort: string, filter: FilterModel): Observable<any> {
    const queryString = FilterUtils.buildQueryParamsFromGrid(sort, filter, true, offset, limit);
    const url = `${ASSETINV_VERIFICATION_API_URL}/approvals/paginated?${queryString}`;
    return this.http.get<ApiResponse<any[]>>(url, { observe: 'response' });
  }



  exportExcelFile(sort: string, filter: FilterModel): Observable<Blob> {
    const queryString = FilterUtils.buildQueryParamsFromGrid(sort, filter, true, 0, 0);
    const url = `${ASSETINV_VERIFICATION_API_URL}/approvals/export?${queryString}`;
    return this.http.get(url, { responseType: 'blob' });
  }

  async submitAssetInventoryApproval(referenceNumber: string): Promise<ApiResponse<any[]>> {
    const params = new HttpParams().set('referenceNumber', referenceNumber);
    return await firstValueFrom(this.http.post<ApiResponse<any[]>>(
      `${ASSETINV_VERIFICATION_API_URL}/approvals/submit`, {}, { params }
    )
    );
  }



  async uploadInventoryVerificationFile(file: File, yearMonth: string): Promise<ApiResponse<any[]>> {
    try {
      const formData = new FormData();
      formData.append('file', file);
      return await firstValueFrom(
        this.http.post<ApiResponse<any[]>>(
          `${ASSETINV_VERIFICATION_API_URL}/approvals/${yearMonth}/files`,
          formData
        )
      );
    } catch (error) {
      console.error('File upload failed:', error);
      throw new Error('Failed to upload inventory file. Please try again.');
    }
  }

  

async updateAssetInventoryApprovalStatus(request: any): Promise<ApiResponse<any[]>> {
  return await firstValueFrom(
    this.http.post<ApiResponse<any[]>>(
      `${ASSETINV_VERIFICATION_API_URL}/approvals/set-status`, request
    )
  );
}



  getInventoryVerificationSummaryPaginated (
    pageIndex: number,
    pageSize: number,
    sort: string,
    filter: FilterModel
  ): Observable<any> {
    const queryString = FilterUtils.buildQueryParamsFromGrid(sort, filter, true, pageIndex, pageSize);
    const url = `${ASSETINV_VERIFICATION_API_URL}/summary/paginated?${queryString}`;
    return this.http.get<ApiResponse<any[]>>(url, { observe: 'response' });
  }


 

}
