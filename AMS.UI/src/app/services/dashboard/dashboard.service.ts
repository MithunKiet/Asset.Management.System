import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiResponse } from 'src/app/models/api-response.model';
import { AssetDashboard } from 'src/app/models/dto/dashboard/asset-dashboard.dto';
import { environment } from 'src/environments/environment';
const API_DASHBOARD_URL = `${environment.apiBaseUrls.v1}dashboard`;

@Injectable({
  providedIn: 'root'
})
export class DashboardService {
  constructor(private http: HttpClient) {
  }

  getAssetProcurementYearlySummary(financialYear: number): Observable<ApiResponse<any[]>> {
    return this.http.get<ApiResponse<any[]>>(`${API_DASHBOARD_URL}/department/asset-procurement/summary/${financialYear}`)
  }

  getAssetProcurementSummary(request: any): Observable<ApiResponse<any[]>> {
    return this.http.post<ApiResponse<any[]>>(
      `${API_DASHBOARD_URL}/department/asset-procurement/summary`,
      request
    );
  }


  hodAssetSummary(): Observable<ApiResponse<AssetDashboard[]>> {
    return this.http.get<ApiResponse<AssetDashboard[]>>(API_DASHBOARD_URL + '/hod-asset')
  }

}
