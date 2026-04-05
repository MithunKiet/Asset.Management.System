import { Injectable } from '@angular/core';
import { environment } from 'src/environments/environment';

import { AuthService, UserType } from 'src/app/modules/auth';
import { firstValueFrom, Observable } from 'rxjs';
import { ApiResponse } from 'src/app/models/api-response.model';

import { RegionRequestDto } from 'src/app/models/dto/region/regionRequestDto';
import { Region } from 'src/app/models/dto/region/region';
import { HttpClient } from '@angular/common/http';
const API_REGION_URL = `${environment.apiBaseUrls.v1}region`;


@Injectable({
  providedIn: 'root'
})
export class RegionService {

  constructor(private http: HttpClient) {

  }

  getRegions(): Observable<ApiResponse<Region[]>> {
    return this.http.get<ApiResponse<Region[]>>(API_REGION_URL + '/regions');
  }

  getActivatedRegions(): Observable<ApiResponse<Region[]>> {
    return this.http.get<ApiResponse<Region[]>>(API_REGION_URL + '/activated-regions');
  }

  async addRegion(newRegion: RegionRequestDto): Promise<ApiResponse<RegionRequestDto>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<RegionRequestDto>>(`${API_REGION_URL}/create-update`, newRegion)
    );
  }

  async updateStatus(id: number): Promise<ApiResponse<RegionRequestDto>> {
    return await firstValueFrom(
      this.http.patch<ApiResponse<RegionRequestDto>>(`${API_REGION_URL}/update-status?id=` + id, {},));
  }

  async deleteRegion(id: number): Promise<ApiResponse<RegionRequestDto>> {
    return await firstValueFrom(
      this.http.delete<ApiResponse<RegionRequestDto>>(`${API_REGION_URL}/delete?id=` + id));
  }

}
