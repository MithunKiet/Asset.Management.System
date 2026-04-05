import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { firstValueFrom, Observable } from 'rxjs';
import { ApiResponse } from 'src/app/models/api-response.model';
import { IAsset } from 'src/app/models/dto/assets/asset';
import { IAssetCategory } from 'src/app/models/dto/assets/assetCategory';
import { AssetInventoryView } from 'src/app/models/dto/assets/asset-inventory-view.dto';

import { AssetRequestDto } from 'src/app/models/dto/assets/assetRequestDto';
import { IAssetBrand } from 'src/app/models/dto/brands/IAssetBrand';
import { environment } from 'src/environments/environment';
import { AssetQrFilterData } from 'src/app/models/dto/assets/asset-qr-filter-data.dto';
import { FilterModel, FilterUtils } from '../utils/filter-utils';
const API_ASSET_REQUIREMENT_URL = `${environment.apiBaseUrls.v1}asset-procurement`;
@Injectable({
  providedIn: 'root',
})
export class AssetProcurementService {
  constructor(private http: HttpClient) { }

  saveAssetProcurement(payload: any) {
    return this.http.post<ApiResponse<any>>(
      `${API_ASSET_REQUIREMENT_URL}`,
      payload
    );
  }
  getById(id: number) {
    return this.http.get<ApiResponse<any>>(
      `${API_ASSET_REQUIREMENT_URL}/${id}`
    );
  }

  getAssetProcurements(
    pageIndex: number,
    pageSize: number,
    sort: string,
    filter: FilterModel
  ): Observable<any> {
    const queryParams = FilterUtils.buildQueryParamsFromGrid(sort, filter, true, pageIndex, pageSize);
    const url = `${API_ASSET_REQUIREMENT_URL}?${queryParams}`;
    return this.http.get<ApiResponse<any[]>>(url, { observe: 'response' });
  }
  exportRequestExcelFile(sort: string, filter: FilterModel): Observable<Blob> {
    const queryParams = FilterUtils.buildQueryParamsFromGrid(sort, filter, true, 0, 0);
    const url = `${API_ASSET_REQUIREMENT_URL}/excel-export?${queryParams}`;
    return this.http.get(url, { responseType: 'blob' });
  }

}
