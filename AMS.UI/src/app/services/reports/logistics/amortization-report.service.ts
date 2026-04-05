import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';
import { FilterModel, FilterUtils } from '../../utils/filter-utils';
import { ApiResponse } from 'src/app/models/api-response.model';

const API_AMORTIZATION_URL = `${environment.apiBaseUrls.v1}logistics/reports`;

@Injectable({
  providedIn: 'root'
})
export class AmortizationReportService {

  constructor(private http: HttpClient) { }

  fetchPaginatedAmortizationInventory(
    pageIndex: number,
    pageSize: number,
    sort: string,
    filter: FilterModel
  ): Observable<any> {
    const queryParams = FilterUtils.buildQueryParamsFromGrid(sort, filter, true, pageIndex, pageSize);
    const url = `${API_AMORTIZATION_URL}/amortization?${queryParams}`;
    return this.http.get<ApiResponse<any[]>>(url, { observe: 'response' });
  }

  exportAmortizationExcelFile(sort: string, filter: FilterModel): Observable<Blob> {
    const queryParams = FilterUtils.buildQueryParamsFromGrid(sort, filter, true, 0, 0);
    const url = `${API_AMORTIZATION_URL}/amortization/excel-export?${queryParams}`;
    return this.http.get(url, { responseType: 'blob' });
  }


}
