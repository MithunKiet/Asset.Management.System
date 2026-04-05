import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { FilterModel } from 'ag-grid-community';
import { firstValueFrom, Observable } from 'rxjs';
import { ApiResponse } from 'src/app/models/api-response.model';
import { AssetInventoryReqDto } from 'src/app/models/dto/assets/assetInventoryReqDto';
import { environment } from 'src/environments/environment';
import { FilterUtils } from '../utils/filter-utils';
import { AssetConfigurationRequest } from 'src/app/models/dto/assets/asset-configuration-request.dto';
import { MoveToAssetInventoryDto } from 'src/app/models/dto/assets/move-to-asset-inventory.dto';



const API_INVENTORY_URL = `${environment.apiBaseUrls.v1}assets/inventory`;

@Injectable({
  providedIn: 'root'
})
export class InventoryService {
  constructor(private http: HttpClient) { }

  //#region 🔹 Inventory CRUD Operations

  async addAssetInventory(inventory: AssetInventoryReqDto): Promise<ApiResponse<AssetInventoryReqDto>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<AssetInventoryReqDto>>(`${API_INVENTORY_URL}/create-update`, inventory)
    );
  }

  async deleteInventory(id: number): Promise<ApiResponse<AssetInventoryReqDto>> {
    return await firstValueFrom(
      this.http.delete<ApiResponse<AssetInventoryReqDto>>(`${API_INVENTORY_URL}/delete?id=${id}`)
    );
  }

  async validateAssetSerialNumber(serialNumber: string): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.get<ApiResponse<any>>(`${API_INVENTORY_URL}/validate-asset-serial-number/${serialNumber}`)
    );
  }

 
  async getAssetConfiguration(serialNumber: string): Promise<ApiResponse<any>> {
  return await firstValueFrom(
    this.http.get<ApiResponse<any>>(
      `${API_INVENTORY_URL}/asset-configuration/${serialNumber}`
    )
  );
}

  //#endregion

  //#region 🔹 File Upload & Validation

  async uploadInventoryOASFile(file: File, assetInventoryId: number): Promise<ApiResponse<AssetInventoryReqDto[]>> {
    try {
      const formData = new FormData();
      formData.append('file', file);
      return await firstValueFrom(
        this.http.post<ApiResponse<AssetInventoryReqDto[]>>(
          `${API_INVENTORY_URL}/${assetInventoryId}/upload-oas-file`,
          formData
        )
      );
    } catch (error) {
      console.error('File upload failed:', error);
      throw new Error('Failed to upload inventory file. Please try again.');
    }
  }

  async validateAndDumpAssetInventoryFile(file: File): Promise<ApiResponse<any>> {
    return this.uploadFileWithEndpoint(file, 'validate-and-dump-asset-inventory');
  }

  async validateAndDumpAssetConfigurationFile(file: File): Promise<ApiResponse<any>> {
    return this.uploadFileWithEndpoint(file, 'validate-and-dump-asset-configuration');
  }

  private async uploadFileWithEndpoint(file: File, endpoint: string): Promise<ApiResponse<any>> {
    try {
      const formData = new FormData();
      formData.append('file', file);
      return await firstValueFrom(
        this.http.post<ApiResponse<any>>(`${API_INVENTORY_URL}/${endpoint}`, formData)
      );
    } catch (error) {
      console.error('File upload failed:', error);
      throw new Error('Failed to upload inventory file. Please try again.');
    }
  }

  //#endregion

  //#region 🔹 Pagination & Data Fetching

  fetchPaginatedInventories(
    pageIndex: number,
    pageSize: number,
    sort: string,
    filter: FilterModel
  ): Observable<any> {

    const queryParams = FilterUtils.buildQueryParamsFromGrid2(sort, filter, true, pageIndex, pageSize);
    const url = `${API_INVENTORY_URL}/paginated?${queryParams}`;
    return this.http.get<ApiResponse<AssetInventoryReqDto[]>>(url, { observe: 'response' });
  }

  fetchPaginatedAllocatedAsset(
    assetId: number,
    isAssigned: boolean,
    pageIndex: number,
    pageSize: number,
    sort: string,
    filter: FilterModel
  ): Observable<any> {
    const queryString = FilterUtils.buildQueryParamsFromGrid(sort, filter, true, pageIndex, pageSize);
    const url = `${API_INVENTORY_URL}/paginated/allocated/${assetId}/${isAssigned}?${queryString}`;
    return this.http.get<ApiResponse<AssetInventoryReqDto[]>>(url, { observe: 'response' });
  }

  fetchPaginatedAssetConfigurations(
    pageIndex: number,
    pageSize: number,
    sort: string,
    filter: FilterModel
  ): Observable<any> {

    const url = `${API_INVENTORY_URL}/asset-configuration/paginated?${this.buildFilterQuery(filter)}&PageIndex=${pageIndex}&PageSize=${pageSize}&Sort=${encodeURIComponent(sort || '')}`;
    return this.http.get<ApiResponse<AssetInventoryReqDto[]>>(url, { observe: 'response' });
  }

  fatchAssetPurchaseSummary(): Observable<ApiResponse<any[]>> {
    return this.http.get<ApiResponse<any[]>>(`${API_INVENTORY_URL}/assets/purchase-summary`);
  }

  //#endregion

  //#region 🔹 Export & Import

  exportAssetInventoryTemplate(): Observable<Blob> {
    return this.http.get(`${API_INVENTORY_URL}/export-asset-inventory-template`, { responseType: 'blob' });
  }

  exportAssetConfigurationTemplates(): Observable<Blob> {
    return this.http.get(`${API_INVENTORY_URL}/export-asset-configuration-template`, { responseType: 'blob' });
  }

  exportExcelFile(sort: string, filter: FilterModel): Observable<Blob> {
    const url = `${API_INVENTORY_URL}/excel-export?${this.buildFilterQuery(filter)}&Sort=${encodeURIComponent(sort || '')}`;
    return this.http.get(url, { responseType: 'blob' });
  }

  triggerInventoryImport(requestNumber: string, updateSapAdminCode: boolean): Observable<ApiResponse<any>> {
    const url = `${API_INVENTORY_URL}/import-asset-inventory?requestNumber=${encodeURIComponent(requestNumber)}&updateSapAdminCode=${encodeURIComponent(String(updateSapAdminCode))}`;
    return this.http.get<ApiResponse<any>>(url);
  }

  triggerAssetConfigurationImport(requestNumber: string): Observable<ApiResponse<any>> {
    const url = `${API_INVENTORY_URL}/import-asset-configuration?requestNumber=${encodeURIComponent(requestNumber)}`;
    return this.http.get<ApiResponse<any>>(url);
  }

  //#endregion



  //#region 🔹 Amortization move To Asset
  async amortizationmoveToAsset(inventory: any): Promise<ApiResponse<AssetInventoryReqDto>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<AssetInventoryReqDto>>(`${API_INVENTORY_URL}/move-to-inventory`, inventory)
    );
  }
  //#endregion



  //#region 🔹 Helper Methods

  private buildFilterQuery(filter: FilterModel): string {
    const keys = Object.keys(filter || {});
    return keys
      .map(key => `${key}=${encodeURIComponent(filter[key]?.filter?.trim() || '')}`)
      .join('&');
  }

  //#endregion

  async createUpdateAssetConfiguration(configuration: AssetConfigurationRequest): Promise<ApiResponse<AssetConfigurationRequest>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<AssetConfigurationRequest>>(`${API_INVENTORY_URL}/asset-configuration/create-update`, configuration)
    );
  }


  private appendFilterParams(params: HttpParams, filter: FilterModel): HttpParams {
    if (!filter) return params;
    Object.keys(filter).forEach((key) => {
      const value = (filter as any)[key];
      if (value !== null && value !== undefined && value !== '') {
        params = params.set(key, value);
      }
    });
    return params;
  }


  async fatchEligibleAssetsForRepair(identifiers: string[]): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<any>>(`${API_INVENTORY_URL}/get-eligible-assets-for-repair`, identifiers)
    );
  }
  async fatchEligibleAssetsForTransfer(identifiers: string[]): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<any>>(`${API_INVENTORY_URL}/get-eligible-assets-for-transfer`, identifiers)
    );
  }

  async fatchEligibleAssetsFordisposal(identifiers: string[]): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<any>>(`${API_INVENTORY_URL}/get-eligible-assets-for-disposal`, identifiers)
    );
  }

}

