import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { FilterModel } from 'ag-grid-community';
import { firstValueFrom, Observable } from 'rxjs';
import { ApiResponse } from 'src/app/models/api-response.model';
import { VendorMasterReqDto } from 'src/app/models/dto/vendors/vendorMasterReqDto';
import { environment } from 'src/environments/environment';
import { FilterUtils } from '../utils/filter-utils';
const API_VENDORS_URL = `${environment.apiBaseUrls.v1}vendors`;

@Injectable({
  providedIn: 'root'
})
export class VendorService {

  constructor(private http: HttpClient) { }

  async createVendor(newVendor: VendorMasterReqDto): Promise<ApiResponse<VendorMasterReqDto>> {

    return await firstValueFrom(
      this.http.post<ApiResponse<VendorMasterReqDto>>(`${API_VENDORS_URL}/create`, newVendor)
    );
  }

  fatchActiveVendors(): Observable<ApiResponse<VendorMasterReqDto[]>> {
    return this.http.get<ApiResponse<VendorMasterReqDto[]>>(`${API_VENDORS_URL}/active-Vendors`);
  }

  async updateStatus(id: number): Promise<ApiResponse<VendorMasterReqDto>> {
    return await firstValueFrom(
      this.http.patch<ApiResponse<VendorMasterReqDto>>(`${API_VENDORS_URL}/update-status?id=` + id, {},));
  }
  async delete(id: number): Promise<ApiResponse<VendorMasterReqDto>> {
    return await firstValueFrom(
      this.http.delete<ApiResponse<VendorMasterReqDto>>(`${API_VENDORS_URL}/delete?id=` + id)
    )
  }




  fetchPaginatedVendors(
    pageIndex: number,
    pageSize: number,
    sort: string,
    filter: FilterModel
  ): Observable<any> {

    const queryParams = FilterUtils.buildQueryParamsFromGrid2(sort, filter, true, pageIndex, pageSize);
    const url = `${API_VENDORS_URL}/paginated?${queryParams}`;
    return this.http.get<ApiResponse<VendorMasterReqDto[]>>(url, { observe: 'response' });
  }



  // fetchPaginatedVendors(
  //   pageIndex: number,
  //   pageSize: number,
  //   sort: string,
  //   filter: FilterModel
  // ): Observable<any> {
  //   const nameFilter = encodeURIComponent(filter?.name?.filter?.trim() || '');
  //   const codeFilter = encodeURIComponent(filter?.code?.filter?.trim() || '');
  //   const sapCodeFilter = encodeURIComponent(filter?.sapCode?.filter?.trim() || '');
  //   const stateNameFilter = encodeURIComponent(filter?.stateName?.filter?.trim() || '');
  //   const addressFilter = encodeURIComponent(filter?.address?.filter?.trim() || '');
  //   const panFilter = encodeURIComponent(filter?.pan?.filter?.trim() || '');
  //   const gstNumberFilter = encodeURIComponent(filter?.gstNumber?.filter?.trim() || '');
  //   const contactPersonFilter = encodeURIComponent(filter?.contactPerson?.filter?.trim() || '');
  //   const contactNumberFilter = encodeURIComponent(filter?.contactNumber?.filter?.trim() || '');

  //   const sortParam = encodeURIComponent(sort?.trim() || '');

  //   const url = `${API_VENDORS_URL}/paginated?` +
  //     `Name=${nameFilter}&` +
  //     `Code=${codeFilter}&` +
  //     `SAPCode=${sapCodeFilter}&` +
  //     `StateName=${stateNameFilter}&` +
  //     `Address=${addressFilter}&` +
  //     `PAN=${panFilter}&` +
  //     `GSTNumber=${gstNumberFilter}&` +
  //     `ContactPerson=${contactPersonFilter}&` +
  //     `ContactNumber=${contactNumberFilter}&` +
  //     `PageIndex=${pageIndex}&` +
  //     `PageSize=${pageSize}&` +
  //     `Sort=${sortParam}`;

  //   return this.http.get<ApiResponse<VendorMasterReqDto[]>>(url, {
  //     observe: 'response',
  //   });
  // }

  async uploadVendorIdFile(file: File, vendorId: number): Promise<ApiResponse<VendorMasterReqDto>> {
    try {
      const formData = new FormData();
      formData.append('file', file);
      return await firstValueFrom(
        this.http.post<ApiResponse<VendorMasterReqDto>>(`${API_VENDORS_URL}/${vendorId}/upload-file`, formData)
      );
    } catch (error) {
      console.error('File upload failed:', error);
      throw new Error('Failed to upload vendor file. Please try again.');
    }
  }





  exportExcelFile(sort: string, filter: FilterModel): Observable<Blob> {
    const nameFilter = encodeURIComponent(filter?.name?.filter?.trim() || '');
    const codeFilter = encodeURIComponent(filter?.code?.filter?.trim() || '');
    const sapCodeFilter = encodeURIComponent(filter?.sapCode?.filter?.trim() || '');
    const stateNameFilter = encodeURIComponent(filter?.stateName?.filter?.trim() || '');
    const addressFilter = encodeURIComponent(filter?.address?.filter?.trim() || '');
    const panFilter = encodeURIComponent(filter?.pan?.filter?.trim() || '');
    const gstNumberFilter = encodeURIComponent(filter?.gstNumber?.filter?.trim() || '');
    const contactPersonFilter = encodeURIComponent(filter?.contactPerson?.filter?.trim() || '');
    const contactNumberFilter = encodeURIComponent(filter?.contactNumber?.filter?.trim() || '');

    const sortParam = encodeURIComponent(sort?.trim() || '');

    const url = `${API_VENDORS_URL}/excel-export?` +
      `Name=${nameFilter}&` +
      `Code=${codeFilter}&` +
      `SAPCode=${sapCodeFilter}&` +
      `StateName=${stateNameFilter}&` +
      `Address=${addressFilter}&` +
      `PAN=${panFilter}&` +
      `GSTNumber=${gstNumberFilter}&` +
      `ContactPerson=${contactPersonFilter}&` +
      `ContactNumber=${contactNumberFilter}&` +
      `Sort=${sortParam}`;

    return this.http.get(url, {
      responseType: 'blob',
    });
  }
}
