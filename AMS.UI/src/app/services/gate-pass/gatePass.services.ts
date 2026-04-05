import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { FilterModel } from "ag-grid-community";
import { ApiResponse } from "src/app/models/api-response.model";
import { firstValueFrom, Observable } from 'rxjs';
import { GatePassHeadersRequestDto } from "src/app/models/dto/gate-pass/GatePassHeadersRequestDto";
import { IGatePassHeader } from "src/app/models/dto/gate-pass/IGatePassHeaders";
import { environment } from "src/environments/environment";
import { IGatePassInventoryDto } from "src/app/models/dto/gate-pass/gatePassInventoryDto";
import { GatePassListDto } from "src/app/models/dto/gate-pass/gate-pass.model";
import { FilterUtils } from "../utils/filter-utils";
import { ApproveGatePassRequest, ApproveGatePassResponse } from "src/app/models/dto/gate-pass/approve-gate-pass.modal";

const API_GatePass_URL = `${environment.apiBaseUrls.v1}GatePass`;

@Injectable({
  providedIn: 'root'
})

export class GatePassService {

  constructor(private http: HttpClient) {
  }

  // async createGatePass(newGatePass: GatePassHeadersRequestDto): Promise<ApiResponse<GatePassHeadersRequestDto>> {
  //     return await firstValueFrom(
  //         this.http.post<ApiResponse<GatePassHeadersRequestDto>>(`${API_GatePass_URL}/create-update`, newGatePass)
  //     );
  // }

  async createGatePass(request: IGatePassInventoryDto): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<any>>(`${API_GatePass_URL}/create-update`, request)
    );
  }


  getGatePassList(pageIndex: number,
    pageSize: number,
    sort: string,
    filter: FilterModel):Observable<any> {
    
        let params = new HttpParams()
          .set('PageIndex', pageIndex.toString())
          .set('PageSize', pageSize.toString())
          .set('Sort', sort || '');
        params = this.appendFilterParams(params, filter);
        //const url = `${API_INVENTORY_URL}/paginated?${this.buildFilterQuery(filter)}&PageIndex=${pageIndex}&PageSize=${pageSize}&Sort=${encodeURIComponent(sort || '')}`;
        const queryParams = FilterUtils.buildQueryParamsFromGrid2(sort, filter, true, pageIndex, pageSize);
        const url = `${API_GatePass_URL}/list-by-user-pagination?${queryParams}`;
    return this.http.get<ApiResponse<GatePassListDto[]>>(url, { observe: 'response' });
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



  async deleteGatePass(id: number): Promise<ApiResponse<GatePassHeadersRequestDto>> {
    return await firstValueFrom(
      this.http.delete<ApiResponse<GatePassHeadersRequestDto>>(`${API_GatePass_URL}/delete?id=` + id));
  }

async approveGatePassAsync(
  request: ApproveGatePassRequest
): Promise<string> {

  return await firstValueFrom(
    this.http.post(
      `${API_GatePass_URL}/approve`,
      request,
      { responseType: 'text' } // ⭐ backend plain text भेजता है
    )
  );
}

  


  fetchAssetApprovalList(filter: any): Observable<ApiResponse<any[]>> {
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
    return this.http.get<ApiResponse<any[]>>(
      `${API_GatePass_URL}/asset/list`,
      { params }
    );
  }


    fetchPaginatedGatePass(
        pageIndex: number,
        pageSize: number,
        sort: string,
        filter: FilterModel
    ): Observable<any> {
        const organizationNameFilter = encodeURIComponent(filter?.OrganizationName?.filter || '');
        const departmentNameFilter = encodeURIComponent(filter?.DepartmentName?.filter || '');
        const itHodNameFilter = encodeURIComponent(filter?.ITHodName?.filter || '');
        const adminNameFilter = encodeURIComponent(filter?.AdminName?.filter || '');
        const returnTypeFilter = encodeURIComponent(filter?.ReturnType?.filter || '');
        const transportationModeFilter = encodeURIComponent(filter?.TransportationMode?.filter || '');
        const materialBeingSentToFilter = encodeURIComponent(filter?.MaterialBeingSentTo?.filter || '');
        const personNameFilter = encodeURIComponent(filter?.PersonName?.filter || '');


        const sortParam = encodeURIComponent(sort || '');

        return this.http.get<ApiResponse<IGatePassHeader[]>>(
            API_GatePass_URL +
            `/paginated?OrganizationName=${organizationNameFilter}&DepartmentName=${departmentNameFilter}&ITHodName=${itHodNameFilter}&AdminName=${adminNameFilter}&ReturnType=${returnTypeFilter}&TransportationMode=${transportationModeFilter}&MaterialBeingSentTo=${materialBeingSentToFilter}&PersonName=${personNameFilter}&DepartmentName=${departmentNameFilter}&PageIndex=${pageIndex}&PageSize=${pageSize}&Sort=${sort}`,
            {
                observe: 'response', // ✅ Get full HTTP response (headers + body)
            }
        );
    }

    // async createGatePass(newGatePass: GatePassHeadersRequestDto): Promise<ApiResponse<GatePassHeadersRequestDto>> {
    //     return await firstValueFrom(
    //         this.http.post<ApiResponse<GatePassHeadersRequestDto>>(`${API_GatePass_URL}/create-update`, newGatePass)
    //     );
    // }

//     async deleteGatePass(id: number): Promise<ApiResponse<GatePassHeadersRequestDto>> {
//         return await firstValueFrom(
//             this.http.delete<ApiResponse<GatePassHeadersRequestDto>>(`${API_GatePass_URL}/delete?id=` + id));
// =======
    generatePoInfoPdf(data: string): Observable<Blob> {
      const gatepassNumber = encodeURIComponent(data);
      // GET request with responseType set to 'blob' to handle binary data
      return this.http.get(`${API_GatePass_URL}/pdf/${gatepassNumber}`, { responseType: 'blob' });
    }
}


