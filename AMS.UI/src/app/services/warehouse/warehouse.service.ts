import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { firstValueFrom, Observable } from 'rxjs';
import { environment } from 'src/environments/environment';
import { FilterModel } from 'ag-grid-community';
import { ApiResponse } from 'src/app/models/api-response.model';
import { FilterUtils } from '../utils/filter-utils';
import { WarehousePayload } from 'src/app/models/dto/warehouse/warehouse-payload.dto';



const API_WAREHOUSE_URL = `${environment.apiBaseUrls.v1}WareHouse`;

@Injectable({
  providedIn: 'root'
})
export class WarehouseService {

  constructor(private http: HttpClient) { }


  async createOrUpdateWarehouse(warehouse: WarehousePayload): Promise<ApiResponse<WarehousePayload>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<WarehousePayload>>(`${API_WAREHOUSE_URL}`, warehouse)
    );
  }



  getWarehouseRecordsByPage(
    pageIndex: number,
    pageSize: number,
    sort: string,
    filter: FilterModel
  ): Observable<any> {
    const queryString = FilterUtils.buildQueryParamsFromGrid(sort, filter, true, pageIndex, pageSize);
    const url = `${API_WAREHOUSE_URL}/paginated?${queryString}`;
    return this.http.get<ApiResponse<any[]>>(url, { observe: 'response' });
  }



  async updateStatus(id: number): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.patch<ApiResponse<any>>(`${API_WAREHOUSE_URL}/update-status?id=` + id, {},));
  }
  async delete(id: number): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.delete<ApiResponse<any>>(`${API_WAREHOUSE_URL}/delete?id=` + id)
    )
  }


  fatchActiveWarehouses(): Observable<ApiResponse<any>> {
    return this.http.get<ApiResponse<any>>(API_WAREHOUSE_URL + `/active`);
  }

  fatchActiveWarehousesByRegion(regionId: number): Observable<ApiResponse<any>> {
    return this.http.get<ApiResponse<any>>(API_WAREHOUSE_URL + `/active/region/${regionId}`);
  }




  exportExcelFile(sort: string, filter: FilterModel): Observable<Blob> {
    const url = `${API_WAREHOUSE_URL}/excel-export?${this.buildFilterQuery(filter)}&Sort=${encodeURIComponent(sort || '')}`;
    return this.http.get(url, { responseType: 'blob' });
  }

  //#region 🔹 Helper Methods

  private buildFilterQuery(filter: FilterModel): string {
    const keys = Object.keys(filter || {});
    return keys
      .map(key => `${key}=${encodeURIComponent(filter[key]?.filter?.trim() || '')}`)
      .join('&');
  }

  //#endregion


  //#region 🔹 Warehouse Infrastructure

  async createOrUpdateWarehouseInfrastructure(warehouseInfrastructure: any): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<any>>(`${API_WAREHOUSE_URL}/warehouse-infrastructure`, warehouseInfrastructure)
    );
  }

  getWarehouseInfrastructureList(
    pageIndex: number,
    pageSize: number,
    sort: string,
    filter: FilterModel
  ): Observable<any> {
    const queryString = FilterUtils.buildQueryParamsFromGrid(sort, filter, true, pageIndex, pageSize);
    const url = `${API_WAREHOUSE_URL}/paginated-infrastructure?${queryString}`;
    return this.http.get<ApiResponse<any[]>>(url, { observe: 'response' });
  }



  exportWarehouseInfrastructureExcel(sort: string, filter: FilterModel): Observable<Blob> {
    const url = `${API_WAREHOUSE_URL}/warehouse/infrastructure/excel-export?${this.buildFilterQuery(filter)}&Sort=${encodeURIComponent(sort || '')}`;
    return this.http.get(url, { responseType: 'blob' });
  }
  //#endregion


}
