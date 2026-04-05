import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { FilterModel, FilterUtils } from '../../utils/filter-utils';
import { environment } from 'src/environments/environment';
import { ApiResponse } from 'src/app/models/api-response.model';
const API_AMORTIZATION_URL = `${environment.apiBaseUrls.v1}logistics/reports`;

@Injectable({
  providedIn: 'root'
})
export class RepairMaintenanceReportService {

  constructor(private http: HttpClient) { }

  fetchPaginatedRepairMaintenance(
    pageIndex: number,
    pageSize: number,
    sort: string,
    filter: FilterModel
  ): Observable<any> {
    const queryParams = FilterUtils.buildQueryParamsFromGrid2(sort, filter, true, pageIndex, pageSize);
    const url = `${API_AMORTIZATION_URL}/repair-maintenance?${queryParams}`;
    return this.http.get<ApiResponse<any[]>>(url, { observe: 'response' });
  }

  exportRepairMaintenanceExcelFile(sort: string, filter: FilterModel): Observable<Blob> {
    const queryParams = FilterUtils.buildQueryParamsFromGrid2(sort, filter, true, 0, 0);
    const url = `${API_AMORTIZATION_URL}/repair-maintenance/excel-export?${queryParams}`;
    return this.http.get(url, { responseType: 'blob' });
  }
}
