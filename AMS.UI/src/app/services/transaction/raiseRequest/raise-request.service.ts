import { HttpClient, HttpResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { FilterModel } from 'ag-grid-community';
import { Observable, firstValueFrom } from 'rxjs';

import { ApiResponse } from 'src/app/models/api-response.model';
import { RaiesRequest } from 'src/app/models/dto/raiseRequest/raies-request.dto';
import { RaiesRequestHeader } from 'src/app/models/dto/raiseRequest/raies-request-header.dto';
import { RaiesRequestDetailView } from 'src/app/models/dto/raiseRequest/raies-request-detail-view.dto';
import { AssetAccessoriesRieseRequest } from 'src/app/models/dto/raiseRequest/asset-accessories-riese-request.dto';

import { environment } from 'src/environments/environment';
import { FilterUtils } from '../../utils/filter-utils';
import { RaiseRequestUpdate } from 'src/app/models/dto/raiseRequest/raies-request-update.dto';

const API_RAISE_REQUEST_URL = `${environment.apiBaseUrls.v1}raiserequest`;
const API_RAISE_REQUEST_URL_V2 = `${environment.apiBaseUrls.v2}raiserequest`;

@Injectable({
  providedIn: 'root'
})
export class RaiseRequestService {
  constructor(private http: HttpClient) { }

  //#region 🔹 Asset/Accessory for Raise Request

  fetchAssetAccessoriesForRaiseRequest(): Observable<ApiResponse<AssetAccessoriesRieseRequest[]>> {
    return this.http.get<ApiResponse<AssetAccessoriesRieseRequest[]>>(`${API_RAISE_REQUEST_URL}/asset-accessories`);
  }

  //#endregion

  //#region 🔹 Submit Raies Request

  async submitRaiesRequestAsync(raiesRequest: any): Promise<ApiResponse<any[]>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<any[]>>(`${API_RAISE_REQUEST_URL}/raies-request`, raiesRequest)
    );
  }



  async updateRaiseRequestByRoleAsync(request: RaiseRequestUpdate): Promise<ApiResponse<RaiseRequestUpdate>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<RaiseRequestUpdate>>(`${API_RAISE_REQUEST_URL}/update-by-role`, request)
    );
  }

  async updateRaiseRequestByRoleV2Async(request: any): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<any>>(`${API_RAISE_REQUEST_URL_V2}/update-by-role`, request)
    );
  }

  //#endregion

  //#region 🔹 Raies Request Details

  fetchRaiesRequestDetailsByHeaderId(
    raiesRequestHeaderId: number
  ): Observable<ApiResponse<RaiesRequestDetailView[]>> {
    return this.http.get<ApiResponse<RaiesRequestDetailView[]>>(
      `${API_RAISE_REQUEST_URL}/${raiesRequestHeaderId}/details`
    );
  }

  //#endregion

  //#region 🔹 Paginated Raies Request Headers

  fetchPaginatedRaiesRequest(
    pageIndex: number,
    pageSize: number,
    sort: string,
    filter: FilterModel
  ): Observable<any> {
    const queryString = FilterUtils.buildQueryParamsFromGrid(sort, filter, true, pageIndex, pageSize);
    const url = `${API_RAISE_REQUEST_URL}/paginated?${queryString}`;

    return this.http.get<ApiResponse<RaiesRequestHeader[]>>(url, {
      observe: 'response',
    });
  }

  //#endregion


  fetchPendingRaiseRequestsByRole(): Observable<ApiResponse<RaiesRequestHeader[]>> {
    return this.http.get<ApiResponse<RaiesRequestHeader[]>>(
      `${API_RAISE_REQUEST_URL}/raise-requests/pending/by-role`
    );
  }
  getRaiseRequestHeadersAsync(

    departmentId: number = 0,
    statusId: number = 0,
    searchText: string | '',
    fromDate?: string,
    toDate?: string
  ): Observable<ApiResponse<RaiesRequestHeader[]>> {
    let url = `${API_RAISE_REQUEST_URL}/raise-requests/by-role?departmentId=${departmentId}&statusId=${statusId}&searchText=${searchText}`;

    if (fromDate) {
      url += `&fromDate=${encodeURIComponent(fromDate)}`;
    }
    if (toDate) {
      url += `&toDate=${encodeURIComponent(toDate)}`;
    }

    return this.http.get<ApiResponse<RaiesRequestHeader[]>>(url);
  }



  //#region 🔹 Paginated Raies Request Headers

  fatchUserRaiseRequestHeadersPaged(
    pageIndex: number,
    pageSize: number,
    sort: string,
    filter: FilterModel
  ): Observable<any> {
    const queryString = FilterUtils.buildQueryParamsFromGrid(sort, filter, true, pageIndex, pageSize);
    const url = `${API_RAISE_REQUEST_URL}/user-raise-request-headers?${queryString}`;

    return this.http.get<ApiResponse<RaiesRequestHeader[]>>(url, {
      observe: 'response',
    });
  }

  //#endregion

  async deleteRaiesRequestAsync(id: number): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.delete<ApiResponse<any>>(`${API_RAISE_REQUEST_URL}/delete?id=` + id)
    )
  }
}
