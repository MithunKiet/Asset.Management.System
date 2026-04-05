import { HttpClient, HttpParams } from '@angular/common/http';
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
const API_ASSET_URL = `${environment.apiBaseUrls.v1}asset`;
@Injectable({
  providedIn: 'root',
})
export class AssetService {
  constructor(private http: HttpClient) { }

  fatchAssets(): Observable<ApiResponse<IAsset[]>> {
    return this.http.get<ApiResponse<IAsset[]>>(API_ASSET_URL + '/assets');
  }

  fetchActiveAssets(): Observable<ApiResponse<IAsset[]>> {
    return this.http.get<ApiResponse<IAsset[]>>(API_ASSET_URL + '/active-assets');
  }

  fetchAssetById(id: number): Observable<ApiResponse<AssetInventoryView>> {
    return this.http.get<ApiResponse<AssetInventoryView>>(API_ASSET_URL + '/asset-by-id/' + id);
  }

  fetchAssetByEncryptedId(data: string): Observable<ApiResponse<AssetInventoryView>> {
    console.log(API_ASSET_URL + `/decrypt/${encodeURIComponent(data)}`)
    return this.http.get<ApiResponse<AssetInventoryView>>(API_ASSET_URL + `/decrypt?encryptedData=${encodeURIComponent(data)}`);
  }

  fetchAssetsByUserContext(): Observable<ApiResponse<IAsset[]>> {
    return this.http.get<ApiResponse<IAsset[]>>(
      API_ASSET_URL + '/by-user-context'
    );
  }

  fetchAsssetByBrands(assetId: number): Observable<ApiResponse<IAssetBrand[]>> {
    return this.http.get<ApiResponse<IAssetBrand[]>>(API_ASSET_URL + `/assets/by-brand?brandId=${assetId}`);
  }

  fatchDepartmentAssetCode(ownershipId:number,assetId: number): Observable<ApiResponse<string>> {
    return this.http.get<ApiResponse<string>>(API_ASSET_URL + `/${ownershipId}/${assetId}/department-asset-code`);
  }

    fatchSapCode(ownershipId:number,assetId: number): Observable<ApiResponse<string>> {
    return this.http.get<ApiResponse<string>>(API_ASSET_URL + `/${ownershipId}/${assetId}/sap-code`);
  }
 
  genrateAssetQRCodeBySerialNumber(serialNumber: string): Observable<Blob> {
    const url = `${API_ASSET_URL}/qr-code-by-serial-number/${serialNumber}`;
    return this.http.get(url, { responseType: 'blob' });
  }

  async fetchAssetDataForQRCode(filter: any): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<any>>(`${API_ASSET_URL}/qr-code-label-data`, filter)
    );
  }



  async addAsset(newAsset: AssetRequestDto): Promise<ApiResponse<AssetRequestDto>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<AssetRequestDto>>(`${API_ASSET_URL}/create-update`, newAsset)
    );
  }


  fetchAsssetCategory(): Observable<ApiResponse<IAssetCategory[]>> {
    return this.http.get<ApiResponse<IAssetCategory[]>>(API_ASSET_URL + `/categories`);
  }


  async updateStatus(id: number): Promise<ApiResponse<AssetRequestDto>> {
    return await firstValueFrom(
      this.http.patch<ApiResponse<AssetRequestDto>>(`${API_ASSET_URL}/update-status?id=` + id, {},));
  }

  async delete(id: number): Promise<ApiResponse<AssetRequestDto>> {
    return await firstValueFrom(
      this.http.delete<ApiResponse<AssetRequestDto>>(`${API_ASSET_URL}/delete?id=` + id));
  }

    exportExcelFile(filter: any): Observable<Blob> {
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
  
      const url = `${API_ASSET_URL}/export`;
      return this.http.get(url, { params, responseType: 'blob' });
    }
  

}
