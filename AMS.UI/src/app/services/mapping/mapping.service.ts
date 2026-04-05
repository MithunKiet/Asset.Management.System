import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { ApiResponse } from 'src/app/models/api-response.model';
import { AssetBrandRequestDto } from 'src/app/models/dto/brands/AssetBrandRequestDto';
import { environment } from 'src/environments/environment';
const API_MAPPING_URL = `${environment.apiBaseUrls.v1}mapping`;

@Injectable({
  providedIn: 'root',
})
export class MappingService {
  constructor(private http: HttpClient) { }

  async assetBrandMapping(
    assetBrand: AssetBrandRequestDto
  ): Promise<ApiResponse<AssetBrandRequestDto>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<AssetBrandRequestDto>>(
        `${API_MAPPING_URL}/asset-brand`,
        assetBrand
      )
    );
  }
}
