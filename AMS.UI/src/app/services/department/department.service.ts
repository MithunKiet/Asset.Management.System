import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { firstValueFrom, Observable } from "rxjs";
import { ApiResponse } from "src/app/models/api-response.model";
import { IDepartment } from "src/app/models/dto/department/department";
import { DepartmentRequestDto } from "src/app/models/dto/department/departmentRequestDto";
import { environment } from "src/environments/environment";
import { FilterModel } from 'ag-grid-community';


const API_Department_URL = `${environment.apiBaseUrls.v1}department`;


@Injectable({
  providedIn: 'root'
})
export class DepartmentService {

  constructor(private http: HttpClient) { }


  fetchDepartments(): Observable<ApiResponse<IDepartment[]>> {
    return this.http.get<ApiResponse<IDepartment[]>>(API_Department_URL + '/departments')
  }

  fetchDepartmentsByUserContext(): Observable<ApiResponse<IDepartment[]>> {
    return this.http.get<ApiResponse<IDepartment[]>>(API_Department_URL + `/by-user-context`);
  }

  fetchPaginatedDepartment(
    pageIndex: number,
    pageSize: number,
    sort: string,
    filter: FilterModel
  ): Observable<any> {
    const nameFilter = encodeURIComponent(filter?.name?.filter || '');
    const codeFilter = encodeURIComponent(filter?.code?.filter || '');
    const sortParam = encodeURIComponent(sort || '');

    return this.http.get<ApiResponse<IDepartment[]>>(
      API_Department_URL +
      `/paginated?Name=${nameFilter}&Code=${codeFilter}&PageIndex=${pageIndex}&PageSize=${pageSize}&Sort=${sort}`,
      {
        observe: 'response', // ✅ Get full HTTP response (headers + body)
      }
    );
  }

  async addDepartments(newState: DepartmentRequestDto): Promise<ApiResponse<DepartmentRequestDto>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<DepartmentRequestDto>>(`${API_Department_URL}/create-update`, newState)
    );
  }

  async updateStatus(id: number): Promise<ApiResponse<DepartmentRequestDto>> {
    return await firstValueFrom(
      this.http.patch<ApiResponse<DepartmentRequestDto>>(`${API_Department_URL}/update-status?id=` + id, {},));
  }

  async deleteDepartment(id: number): Promise<ApiResponse<DepartmentRequestDto>> {
    return await firstValueFrom(
      this.http.delete<ApiResponse<DepartmentRequestDto>>(`${API_Department_URL}/delete?id=` + id));
  }

  async import(): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.delete<any>(
        `${API_Department_URL}/import`
      )
    );
  }

  exportDepartmentsExcelFile(): Observable<Blob> {
    // GET request with responseType set to 'blob' to handle binary data
    return this.http.get(`${API_Department_URL}/excel-export`, { responseType: 'blob' });
  }

   fetchDepartmentsWithOrganizationMapping(): Observable<ApiResponse<any>> {
    return this.http.get<ApiResponse<any>>(API_Department_URL + '/organization-mapping')
  }
// ✅ Map (Create Mapping)
  mapDepartmentToOrganization(departmentId: number): Observable<ApiResponse<any>> {
    const payload: any = { departmentId };
    return this.http.post<ApiResponse<any>>(`${API_Department_URL}/map-to-organization`, payload);
  }

  // ✅ Unmap (Delete Mapping)
  unmapDepartmentFromOrganization(departmentId: number): Observable<ApiResponse<any>> {
    return this.http.delete<ApiResponse<any>>(`${API_Department_URL}/unmap-to-organization?departmentId=${departmentId}`);
  }

}


