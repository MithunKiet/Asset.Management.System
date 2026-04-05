import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { firstValueFrom, Observable } from "rxjs";
import { ApiResponse } from "src/app/models/api-response.model";
import { environment } from "src/environments/environment";
import { Location } from "src/app/models/dto/location/location";
import { LocationRequestDto } from "src/app/models/dto/location/locationRequestDto";
import { FilterModel } from 'ag-grid-community';
import { LocationBranchRequestDto } from "src/app/models/dto/location/locationBranchRequestDto";
import { IBranchLocationDto } from "src/app/models/dto/branch/branchLocationDto";
import { LocationCreateDto } from "src/app/models/dto/location/locationCreateDto";



const API_LOCATION_URL = `${environment.apiBaseUrls.v1}location`;
const API_BRANCH_URL = `${environment.apiBaseUrls.v1}branches`;

@Injectable({
  providedIn: 'root'
})

export class LocationService {

  constructor(private http: HttpClient) { }

  fetchLocations(): Observable<ApiResponse<Location[]>> {

    return this.http.get<ApiResponse<Location[]>>(API_LOCATION_URL + '/locations')
  }
  
  fetchActiveLocations(): Observable<ApiResponse<Location[]>> {

    return this.http.get<ApiResponse<Location[]>>(API_LOCATION_URL + '/active-locations')
  }

  fetchLocationsForLogistics(): Observable<ApiResponse<Location[]>> {
    return this.http.get<ApiResponse<Location[]>>(API_LOCATION_URL + '/for-logistics')
  }


  fetchPaginatedLocation(
    pageIndex: number,
    pageSize: number,
    sort: string,
    filter: FilterModel
  ): Observable<any> {
    const nameFilter = encodeURIComponent(filter?.name?.filter || '');
    const codeFilter = encodeURIComponent(filter?.code?.filter || '');
    const sortParam = encodeURIComponent(sort || '');

    return this.http.get<ApiResponse<Location[]>>(
      API_LOCATION_URL +
      `/paginated?Name=${nameFilter}&Code=${codeFilter}&PageIndex=${pageIndex}&PageSize=${pageSize}&Sort=${sort}`,
      {
        observe: 'response', // ✅ Get full HTTP response (headers + body)
      }
    );
  }

  fetchLocationByBranch(branchId: number): Observable<ApiResponse<IBranchLocationDto[]>> {
    return this.http.get<ApiResponse<IBranchLocationDto[]>>(API_LOCATION_URL + `/by-branch?branchId=${branchId}`);
  }


  async addLocation(newState: LocationRequestDto): Promise<ApiResponse<LocationRequestDto>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<LocationRequestDto>>(`${API_LOCATION_URL}/create-update`, newState)
    );
  }

  async updateStatus(id: number): Promise<ApiResponse<LocationRequestDto>> {

    return await firstValueFrom(
      this.http.patch<ApiResponse<LocationRequestDto>>(`${API_LOCATION_URL}/update-status?id=` + id, {},));

  }

  async deleteLocation(id: number): Promise<ApiResponse<LocationRequestDto>> {
    return await firstValueFrom(
      this.http.delete<ApiResponse<LocationRequestDto>>(`${API_LOCATION_URL}/delete?id=` + id)
    )
  }

  async import(): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.delete<any>(
        `${API_LOCATION_URL}/import`
      )
    );
  }

  exportLocationssExcelFile(): Observable<Blob> {
    // GET request with responseType set to 'blob' to handle binary data
    return this.http.get(`${API_LOCATION_URL}/excel-export`, { responseType: 'blob' });
  }

  async addLocationBranchMapping(newlocationBranchMapping: LocationBranchRequestDto): Promise<ApiResponse<LocationBranchRequestDto>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<LocationBranchRequestDto>>(`${API_LOCATION_URL}/location-branch-mapping`, newlocationBranchMapping)
    );
  }


  async branchLocationMapping(locationBranchMapping: LocationCreateDto): Promise<ApiResponse<LocationRequestDto>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<LocationRequestDto>>(`${API_LOCATION_URL}/branch-mapping`, locationBranchMapping)
    );
  }



  async addBranchLocationMapping(newdesignationDepartmentMapping: LocationBranchRequestDto[]): Promise<ApiResponse<LocationBranchRequestDto>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<LocationBranchRequestDto>>(`${API_BRANCH_URL}/branch-location-mapping`, newdesignationDepartmentMapping)
    );
  }
}