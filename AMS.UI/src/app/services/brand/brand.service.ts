import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { firstValueFrom, Observable } from 'rxjs';
import { ApiResponse } from 'src/app/models/api-response.model';
import { Brand } from 'src/app/models/dto/brands/brand';
import { BrandRequestDto } from 'src/app/models/dto/brands/brandRequestDto';
import { environment } from 'src/environments/environment';

import { FilterModel } from 'ag-grid-community';
import { IAssetBrand } from 'src/app/models/dto/brands/IAssetBrand';

const API_BRAND_URL = `${environment.apiBaseUrls.v1}brand`;

@Injectable({
  providedIn: 'root',
})
export class BrandService {
  constructor(private http: HttpClient) {}

  fetchBrands(): Observable<ApiResponse<Brand[]>> {
    return this.http.get<ApiResponse<Brand[]>>(API_BRAND_URL + '/brands');
  }
  fetchActiveBrands(): Observable<ApiResponse<Brand[]>> {
    return this.http.get<ApiResponse<Brand[]>>(API_BRAND_URL + '/active-brands');
  }

  fetchBrandsByAssset(assetId:number): Observable<ApiResponse<IAssetBrand[]>> {
    return this.http.get<ApiResponse<IAssetBrand[]>>(API_BRAND_URL + `/brands/by-asset?assetId=${assetId}`);
  }

  fetchPaginatedBrands(
    pageIndex: number,
    pageSize: number,
    sort: string,
    filter: FilterModel
  ): Observable<any> {
    const nameFilter = encodeURIComponent(filter?.name?.filter || '');
    const codeFilter = encodeURIComponent(filter?.code?.filter || '');
    const sortParam = encodeURIComponent(sort || '');
    return this.http.get<ApiResponse<Brand[]>>(
      API_BRAND_URL +
        `/paginated?Name=${nameFilter}&Code=${codeFilter}&PageIndex=${pageIndex}&PageSize=${pageSize}&Sort=${sort}`,
      {
        observe: 'response', // ✅ Get full HTTP response (headers + body)
      }
    );
  }

  async addBrands(
    newBrand: BrandRequestDto
  ): Promise<ApiResponse<BrandRequestDto>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<BrandRequestDto>>(
        `${API_BRAND_URL}/create-update`,
        newBrand
      )
    );
  }

  async updateStatus(id: number): Promise<ApiResponse<BrandRequestDto>> {
    return await firstValueFrom(
      this.http.patch<ApiResponse<BrandRequestDto>>(
        `${API_BRAND_URL}/update-status?id=` + id,
        {}
      )
    );
  }

  async delete(id: number): Promise<ApiResponse<BrandRequestDto>> {
    return await firstValueFrom(
      this.http.delete<ApiResponse<BrandRequestDto>>(
        `${API_BRAND_URL}/delete?id=` + id
      )
    );
  }

  async import(): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.delete<any>(
        `${API_BRAND_URL}/import`
      )
    );
  }
  exportBrandsExcelFile(): Observable<Blob> {
    // GET request with responseType set to 'blob' to handle binary data
    return this.http.get(`${API_BRAND_URL}/excel-export`, { responseType: 'blob' });
  }
}
