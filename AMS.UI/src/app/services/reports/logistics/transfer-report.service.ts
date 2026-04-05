import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';
import { FilterModel, FilterUtils } from '../../utils/filter-utils';
import { ApiResponse } from 'src/app/models/api-response.model';

const API_TRANSFER_URL = `${environment.apiBaseUrls.v1}logistics/reports`;

@Injectable({
  providedIn: 'root'
})
export class TransferReportService {

  constructor(private http: HttpClient) { }


  fetchPaginatedTransferReport(
    
    pageIndex: number,
    pageSize: number,
    sort: string,
    filter: FilterModel
  ): Observable<any> {
    
    const queryParams = FilterUtils.buildQueryParamsFromGrid2(sort, filter, true, pageIndex, pageSize);
    const url = `${API_TRANSFER_URL}/transfer-report?${queryParams}`;
    return this.http.get<ApiResponse<any[]>>(url, { observe: 'response' });
  }

  getTransferReportDetail(detailId: Number): Observable<ApiResponse<any[]>> {
      return this.http.get<ApiResponse<any[]>>(
        `${API_TRANSFER_URL}/details/${detailId}`
      );
    }

  exportTransferReportExcelFile(sort: string, filter: FilterModel): Observable<Blob> {
      const queryParams = FilterUtils.buildQueryParamsFromGrid2(sort, filter, true, 0, 0);
      const url = `${API_TRANSFER_URL}/transfer-report/excel-export?${queryParams}`;
      return this.http.get(url, { responseType: 'blob' });
    }
    
}
