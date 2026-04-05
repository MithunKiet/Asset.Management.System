import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { FilterModel } from 'ag-grid-community';
import { firstValueFrom, Observable } from 'rxjs';
import { ApiResponse } from 'src/app/models/api-response.model';
import { AccessoryHeaderReq } from 'src/app/models/dto/accessories/accessoryHeaderReq';
import { AccessoryInventoryDetailExtendedView } from 'src/app/models/dto/accessories/inventories/accessory-inventory-detail-extended-view.dto';
import { AccessoryInventoryHeaderView } from 'src/app/models/dto/accessories/inventories/accessory-inventory-header-view.dto';
import { environment } from 'src/environments/environment';
import { FilterUtils } from '../utils/filter-utils';
const API_ACCESSORIES_URL = `${environment.apiBaseUrls.v1}accessories`;

@Injectable({
  providedIn: 'root'
})
export class AccessoryInventoryService {

  constructor(private http: HttpClient) { }

  // #region Fetch Methods

  fetchPaginatedAccesoryInventory(
    pageIndex: number,
    pageSize: number,
    sort: string,
    filter: FilterModel
  ): Observable<any> {
    const queryParams = FilterUtils.buildQueryParams(sort, filter, true, pageIndex, pageSize);
    const url = `${API_ACCESSORIES_URL}/inventory/paginated?${queryParams}`;
    return this.http.get<ApiResponse<AccessoryInventoryHeaderView[]>>(url, { observe: 'response' });
  }

  fetchPaginatedInventoryDetailExtendAsync(
    pageIndex: number,
    pageSize: number,
    sort: string,
    filter: FilterModel
  ): Observable<any> {
    const queryParams = FilterUtils.buildQueryParams(sort, filter, true, pageIndex, pageSize);
    const url = `${API_ACCESSORIES_URL}/inventory-detail-extend/paginated?${queryParams}`;
    return this.http.get<ApiResponse<AccessoryInventoryDetailExtendedView[]>>(url, { observe: 'response' });
  }

  fetchAccessoryInventoryAsync(inventoryId: number): Observable<ApiResponse<AccessoryHeaderReq>> {
    const url = `${API_ACCESSORIES_URL}/inventory/${inventoryId}`;
    return this.http.get<ApiResponse<AccessoryHeaderReq>>(url);
  }

  // #endregion

  // #region Create / Upload Methods

  async addAccessoryInventory(newAsinventory: AccessoryHeaderReq): Promise<ApiResponse<AccessoryHeaderReq>> {
    const url = `${API_ACCESSORIES_URL}/inventory`;
    return await firstValueFrom(
      this.http.post<ApiResponse<AccessoryHeaderReq>>(url, newAsinventory)
    );
  }

  async uploadAccessoryInventoryDocs(file: File, assetInventoryId: number): Promise<ApiResponse<string>> {
    try {
      const formData = new FormData();
      formData.append('file', file);

      const url = `${API_ACCESSORIES_URL}/inventory/${assetInventoryId}/upload-accessory-file`;
      return await firstValueFrom(
        this.http.post<ApiResponse<string>>(url, formData)
      );
    } catch (error) {
      console.error('File upload failed:', error);
      throw new Error('Failed to upload inventory file. Please try again.');
    }
  }

  // #endregion

  // #region Export Methods

  exportExcelFile(sort: string, filter: FilterModel): Observable<Blob> {
    const queryParams = FilterUtils.buildQueryParams(sort, filter);
    const url = `${API_ACCESSORIES_URL}/excel-export?${queryParams}`;
    return this.http.get(url, { responseType: 'blob' });
  }

  // #endregion

  async deleteAccessoryInventory(id: number): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.delete<ApiResponse<any>>(`${API_ACCESSORIES_URL}/delete?id=` + id)
    )
  }



  importAccessories(requestNumber: string): Observable<any> {
    const params = new HttpParams().set('requestNumber', requestNumber);
    return this.http.get(`${API_ACCESSORIES_URL}/import-accessories`, { params });
  }

  exportAllocationReport(): Observable<Blob> {
    const url = `${API_ACCESSORIES_URL}/department-wise-summary`;
    return this.http.get(url, { responseType: 'blob' });
  }

}


