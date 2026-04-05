import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { FilterModel } from 'ag-grid-community';
import { firstValueFrom, Observable } from 'rxjs';
import { ApiResponse } from 'src/app/models/api-response.model';
import { IModel } from 'src/app/models/dto/model/model';
import { environment } from 'src/environments/environment';
import { AssetService } from '../assets/asset.service';
import { BrandService } from '../brand/brand.service';
import { ModelRequestDto } from 'src/app/models/dto/model/modelRequestDto';


const API_MODEL_URL = `${environment.apiBaseUrls.v1}model`;

@Injectable({
  providedIn: 'root'
})
export class ModelService {

  constructor(private http: HttpClient) { }



  fetchPaginatedModels(
    pageIndex: number,
    pageSize: number,
    sort: string,
    filter: FilterModel
  ): Observable<any> {
    const modelFilter = encodeURIComponent(filter?.model?.filter || '');
    const assetFilter = encodeURIComponent(filter?.assetName?.filter || '');
    const brandFilter = encodeURIComponent(filter?.brandName?.filter || '');
    const sortParam = encodeURIComponent(sort || '');

    return this.http.get<ApiResponse<IModel[]>>(
      `${API_MODEL_URL}/paginated?Model=${modelFilter}&Asset=${assetFilter}&Brand=${brandFilter}&PageIndex=${pageIndex}&PageSize=${pageSize}&Sort=${sortParam}`,
      {
        observe: 'response', // ✅ Get full HTTP response (headers + body)
      }
    );


  }

  fetchModelsByBrandAndAsset(brandId: number, assetId: number): Observable<ApiResponse<IModel[]>> {
    return this.http.get<ApiResponse<IModel[]>>(API_MODEL_URL + `/brands/${brandId}/assets/${assetId}/models`);
  }

  fetchModelsByUserContext(): Observable<ApiResponse<IModel[]>> {
    return this.http.get<ApiResponse<IModel[]>>(API_MODEL_URL + `/by-user-context`);
  }


  async addModel(newModel: ModelRequestDto): Promise<ApiResponse<ModelRequestDto>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<ModelRequestDto>>(`${API_MODEL_URL}/create-update`, newModel)
    );
  }

  async saveAccessoryModelAsync(newModel: ModelRequestDto): Promise<ApiResponse<ModelRequestDto>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<ModelRequestDto>>(`${API_MODEL_URL}/accessory/create`, newModel)
    );
  }

  async updateStatus(id: number): Promise<ApiResponse<ModelRequestDto>> {
    return await firstValueFrom(
      this.http.patch<ApiResponse<ModelRequestDto>>(`${API_MODEL_URL}/update-status?id=` + id, {},));
  }

  async delete(id: number): Promise<ApiResponse<ModelRequestDto>> {
    return await firstValueFrom(
      this.http.delete<ApiResponse<ModelRequestDto>>(`${API_MODEL_URL}/delete?id=` + id)
    )
  }

  exportExcelFile(): Observable<Blob> {
    // GET request with responseType set to 'blob' to handle binary data
    return this.http.get(`${API_MODEL_URL}/excel-export`, { responseType: 'blob' });
  }


  fetchAccessoryModelsByBrand(brandId: number): Observable<ApiResponse<IModel[]>> {
    return this.http.get<ApiResponse<IModel[]>>(API_MODEL_URL + `/brands/${brandId}/accessory-models`);
  }


}
