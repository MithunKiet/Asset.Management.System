import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { firstValueFrom, Observable } from "rxjs";
import { ApiResponse } from "src/app/models/api-response.model";
import { Designation } from "src/app/models/dto/designation/designation";
import { DesignationRequestDto } from "src/app/models/dto/designation/designationRequestDto";
import { Environment } from "prismjs";
import { environment } from "src/environments/environment";
import { FilterModel } from 'ag-grid-community';
import { DesignationDepartmentRequestDto } from "src/app/models/dto/designation/designationDepartmentRequestDto";
import { DesignationDepartmentMapping } from "src/app/models/dto/designation/designationDepartmentMapping";


const API_DESIGNATION_URL = `${environment.apiBaseUrls.v1}designation`;


@Injectable({
  providedIn: 'root'
})
export class DesignationService {

  constructor(private http: HttpClient) {

  }

  fetchPaginatedDesignation(
    pageIndex: number,
    pageSize: number,
    sort: string,
    filter: FilterModel
  ): Observable<any> {
    const nameFilter = encodeURIComponent(filter?.name?.filter || '');
    const codeFilter = encodeURIComponent(filter?.code?.filter || '');
    const sortParam = encodeURIComponent(sort || '');

    return this.http.get<ApiResponse<Designation[]>>(
      API_DESIGNATION_URL +
      `/paginated?Name=${nameFilter}&Code=${codeFilter}&PageIndex=${pageIndex}&PageSize=${pageSize}&Sort=${sort}`,
      {
        observe: 'response', // ✅ Get full HTTP response (headers + body)
      }
    );
  }

  fetchDepartmentDesignationPaginated(
    pageIndex: number,
    pageSize: number,
    sort: string,
    filter: FilterModel
  ): Observable<any> {
    const nameFilter = encodeURIComponent(filter?.name?.filter || '');
    const codeFilter = encodeURIComponent(filter?.code?.filter || '');
    const sortParam = encodeURIComponent(sort || '');

    return this.http.get<ApiResponse<DesignationDepartmentMapping[]>>(
      API_DESIGNATION_URL +
      `/paginatedDesignationDepartment?Name=${nameFilter}&Code=${codeFilter}&PageIndex=${pageIndex}&PageSize=${pageSize}&Sort=${sort}`,
      {
        observe: 'response', // ✅ Get full HTTP response (headers + body)
      }
    );
  }

  fetchDesignations(): Observable<ApiResponse<Designation[]>> {
    return this.http.get<ApiResponse<Designation[]>>(API_DESIGNATION_URL + '/designations')
  }


  getMappedDesignationByDepartment(departmentId: number): Observable<ApiResponse<any[]>> {
    return this.http.get<ApiResponse<any[]>>(`${API_DESIGNATION_URL}/mapped-by-department/${departmentId}`);
  }

  async addDesignation(newState: DesignationRequestDto): Promise<ApiResponse<DesignationRequestDto>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<DesignationRequestDto>>(`${API_DESIGNATION_URL}/create-update`, newState)
    );
  }

  async updateStatus(id: number): Promise<ApiResponse<DesignationRequestDto>> {
    return await firstValueFrom(
      this.http.patch<ApiResponse<DesignationRequestDto>>(`${API_DESIGNATION_URL}/update-status?id=` + id, {},));
  }

  async deleteDesignation(id: number): Promise<ApiResponse<DesignationRequestDto>> {
    return await firstValueFrom(
      this.http.delete<ApiResponse<DesignationRequestDto>>(`${API_DESIGNATION_URL}/delete?id=` + id)
    )

  }

  exportDepartmentsExcelFile(): Observable<Blob> {
    // GET request with responseType set to 'blob' to handle binary data
    return this.http.get(`${API_DESIGNATION_URL}/excel-export`, { responseType: 'blob' });
  }

  async addDesignationDepartmentMapping(newdesignationDepartmentMapping: DesignationDepartmentRequestDto[]): Promise<ApiResponse<DesignationDepartmentRequestDto>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<DesignationDepartmentRequestDto>>(`${API_DESIGNATION_URL}/designation-department-mapping`, newdesignationDepartmentMapping)
    );
  }

  exportDesignationDepartmentMappingsExcelFile(): Observable<Blob> {
    // GET request with responseType set to 'blob' to handle binary data
    return this.http.get(`${API_DESIGNATION_URL}/excel-export-mapping`, { responseType: 'blob' });
  }

}


