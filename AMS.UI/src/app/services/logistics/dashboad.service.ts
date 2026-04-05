import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { filter, firstValueFrom, Observable } from 'rxjs';
import { ApiResponse } from 'src/app/models/api-response.model';
import { AdmindashboardDto } from 'src/app/models/dto/dashboard/admin-dashboard';
import { AssetDashboardRequestDto } from 'src/app/models/dto/logistics/dashboard/asset-dashboard-request.dto';
import { UserDashboardSummary } from 'src/app/models/dto/dashboard/user-dashboard';
import { environment } from 'src/environments/environment';
import { FilterUtils } from '../utils/filter-utils';
const API_DASHBOAD_URL = `${environment.apiBaseUrls.v1}logistics/dashboard`;
const API_ADMIN_DASHBOAD_URL = `${environment.apiBaseUrls.v1}dashboard`;
const API_LOGISTICS_DASHBOAD_URL = `${environment.apiBaseUrls.v1}logistics/dashboard`;

@Injectable({
  providedIn: 'root'
})
export class DashboadService {

  constructor(private http: HttpClient) { }

  getDashboardOverview(): Observable<any> {
    return this.http.get(`${API_DASHBOAD_URL}`);
  }

  async admindashboard(newadmindashboard: AdmindashboardDto): Promise<ApiResponse<AdmindashboardDto[]>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<AdmindashboardDto[]>>(
        `${API_ADMIN_DASHBOAD_URL}/admin-dashboard-summary`,
        newadmindashboard
      )
    );

  }
  getDashboardSummary(): Observable<any> {
    return this.http.get(`${API_LOGISTICS_DASHBOAD_URL}/summary`);
  }

  getLogisticsDashboardSummary(filter: AssetDashboardRequestDto): Observable<any> {
    const queryString = FilterUtils.buildQueryString(filter);
    const url = `${API_LOGISTICS_DASHBOAD_URL}/summary?${queryString}`;
    return this.http.get(url);
  }

  getUserDashboardOverview(): Observable<ApiResponse<UserDashboardSummary>> {
    return this.http.get<ApiResponse<UserDashboardSummary>>(
      API_ADMIN_DASHBOAD_URL + `/user-dashboard-summary`
    );

  }
  getWarehousePendingRequests(filter: any): Observable<ApiResponse<any[]>> {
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
    return this.http.get<ApiResponse<any[]>>(`${API_LOGISTICS_DASHBOAD_URL}/pending-requests`, {
      params,
    });
  }



}




