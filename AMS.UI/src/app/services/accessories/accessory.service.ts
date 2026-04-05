import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { FilterModel } from 'ag-grid-community';
import { firstValueFrom, Observable } from 'rxjs';
import { ApiResponse } from 'src/app/models/api-response.model';
import { AccessoryRequestDto } from 'src/app/models/dto/accessories/accessoryRequestDto';
import { AccessoryView } from 'src/app/models/dto/accessories/accessoryView';
import { AvailableAccessories } from 'src/app/models/dto/accessories/available-accessories.dto';
import { environment } from 'src/environments/environment';
const API_ACCESSORIES_URL = `${environment.apiBaseUrls.v1}accessories`;

@Injectable({
  providedIn: 'root'
})
export class AccessoryService {

  constructor(private http: HttpClient) { }

  async createAccessoryAsync(accessoryDto: AccessoryRequestDto): Promise<ApiResponse<AccessoryRequestDto>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<AccessoryRequestDto>>(`${API_ACCESSORIES_URL}/create`, accessoryDto)
    );
  }

  async updateAccessoryRequestableStatus(id: number): Promise<ApiResponse<any>> {
  return await firstValueFrom(
    this.http.get<ApiResponse<any>>(
      `${API_ACCESSORIES_URL}/update-requestable-status?id=${id}`
    )
  );
}
  

  fetchPaginatedAccesories(
    pageIndex: number,
    pageSize: number,
    sort: string,
    filter: FilterModel
  ): Observable<any> {
    const name = encodeURIComponent(filter?.name?.filter?.trim() || '');
    const code = encodeURIComponent(filter?.code?.filter?.trim() || '');

    // Fix: Handle boolean conversion properly
    const isActiveFilter = filter?.isActive?.filter !== undefined
      ? encodeURIComponent(String(filter.isActive.filter))
      : 'true';

    // Fix: Ensure `createdDate` is converted properly to `YYYY-MM-DD`
    const createdDateFilter = filter?.createdDate?.filter instanceof Date
      ? encodeURIComponent(filter.createdDate.filter.toISOString().split('T')[0])
      : encodeURIComponent(filter?.createdDate?.filter?.trim() || '');

    const sortParam = encodeURIComponent(sort?.trim() || '');

    // Construct the URL safely
    const url = `${API_ACCESSORIES_URL}/paginated` +
      `?name=${name}` +
      `&code=${code}` +
      `&IsActive=${isActiveFilter}` +
      `&CreatedDate=${createdDateFilter}` +
      `&PageIndex=${pageIndex}` +
      `&PageSize=${pageSize}` +
      `&Sort=${sortParam}`;

    return this.http.get<ApiResponse<AccessoryView[]>>(url, {
      observe: 'response',
    });
  }


  fetchActiveAccessories(): Observable<ApiResponse<AccessoryView[]>> {
    return this.http.get<ApiResponse<AccessoryView[]>>(API_ACCESSORIES_URL + '/active-accessories');
  }

  fetchAvailableAccessories(): Observable<ApiResponse<AvailableAccessories[]>> {
    return this.http.get<ApiResponse<AvailableAccessories[]>>(API_ACCESSORIES_URL + '/available-for-allocation');
  }

  fetchAvailableStock(): Observable<ApiResponse<any[]>> {
    return this.http.get<ApiResponse<any[]>>(
      API_ACCESSORIES_URL + '/available-stock'
    );
  }

  fetchRequestableAccessories(): Observable<ApiResponse<any[]>> {
    return this.http.get<ApiResponse<any[]>>(
      API_ACCESSORIES_URL + '/requestable'
    );
  }

  exportAccessoriesTemplate(): Observable<Blob> {
    return this.http.get(`${API_ACCESSORIES_URL}/export-accessories-inventory-template`, { responseType: 'blob' });
  }

  async validateAndDumpAssetInventoryFile(file: File): Promise<ApiResponse<any>> {
    return this.uploadFileWithEndpoint(file, 'validate-and-dump-accessory-inventory');
  }

  private async uploadFileWithEndpoint(file: File, endpoint: string): Promise<ApiResponse<any>> {
    try {
      const formData = new FormData();
      formData.append('file', file);
      return await firstValueFrom(
        this.http.post<ApiResponse<any>>(`${API_ACCESSORIES_URL}/${endpoint}`, formData)
      );
    } catch (error) {
      console.error('File upload failed:', error);
      throw new Error('Failed to upload inventory file. Please try again.');
    }
  }

}
