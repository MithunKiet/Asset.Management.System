import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { firstValueFrom, Observable } from "rxjs";
import { ApiResponse } from "src/app/models/api-response.model";
import { environment } from "src/environments/environment";
import { IUsers } from 'src/app/models/dto/users/user';
import { UsersRequestDto } from "src/app/models/dto/users/userRequestDto";
import { BranchRequestDto } from "src/app/models/dto/branch/branchRequestDto";
import { RegionRequestDto } from "src/app/models/dto/region/regionRequestDto";
import { DepartmentRequestDto } from "src/app/models/dto/department/departmentRequestDto";
import { DesignationRequestDto } from "src/app/models/dto/designation/designationRequestDto";
import { Location } from "src/app/models/dto/location/location";
import { IAppUsers, ILicenseType } from "src/app/models/dto/users/appUsers";
import { Role } from "src/app/models/login-response.model";
import { FilterModel } from "ag-grid-community";
import { UserModel } from "src/app/modules/auth";
import { SearchUserDto } from "src/app/models/dto/users/searchUserDto";


const authUrlV1 = `${environment.apiBaseUrls.v1}auth`;
const API_USERS_URL = `${environment.apiBaseUrls.v1}user`;


@Injectable({
  providedIn: 'root'
})
export class UsersService {


  constructor(private http: HttpClient) {
  }

  fetchPaginatedUsers1(
    pageIndex: number,
    pageSize: number,
    sort: string,
    filter: FilterModel
  ): Observable<any> {
    const workdayFilter = encodeURIComponent(filter?.workdayId?.filter || '');
    const employeeFilter = encodeURIComponent(filter?.employeeCode?.filter || '');
    const departmentFilter = encodeURIComponent(filter?.departmentName?.filter || '');
    const personalEmailFilter = encodeURIComponent(filter?.personalEmail?.filter || '');
    const branchNameFilter = encodeURIComponent(filter?.branchName?.filter || '');
    const locationNameFilter = encodeURIComponent(filter?.locationName?.filter || '');
    const personalPhoneNumberFilter = encodeURIComponent(filter?.personalPhoneNumber?.filter || '');
    const genderFilter = encodeURIComponent(filter?.gender?.filter || '');
    const newExternalPositionFilter = encodeURIComponent(filter?.newExternalPosition?.filter || '');
    const designationNameFilter = encodeURIComponent(filter?.designationName?.filter || '');
    //  const reportingUserNameFilter = encodeURIComponent(filter?.reportingUserName?.filter || '');
    const FullNameFilter = encodeURIComponent(filter?.fullName?.filter || '');
    const userNameFilter = encodeURIComponent(filter?.userName?.filter || '');

    //const sortParam = encodeURIComponent(sort || '');

    return this.http.get<ApiResponse<IUsers[]>>(
      API_USERS_URL +
      `/paginated?WorkdayId=${workdayFilter}&EmployeeCode=${employeeFilter}&DepartmentName=${departmentFilter}&PersonalEmail=${personalEmailFilter}&BranchName=${branchNameFilter}&UserName=${userNameFilter}&LocationName=${locationNameFilter}&PersonalPhoneNumber=${personalPhoneNumberFilter}&Gender=${genderFilter}&NewExternalPosition=${newExternalPositionFilter}&DesignationName=${designationNameFilter}&FullName=${FullNameFilter}&PageIndex=${pageIndex}&PageSize=${pageSize}&Sort=${sort}`,
      {
        observe: 'response', // ✅ Get full HTTP response (headers + body)
      }
    );
  }



  //#region 🔹 Helper Methods

  private buildFilterQuery(filter: FilterModel): string {
    const keys = Object.keys(filter || {});
    return keys
      .map(key => `${key}=${encodeURIComponent(filter[key]?.filter?.trim() || '')}`)
      .join('&');
  }

  //#endregion
  fetchPaginatedUsers(
    pageIndex: number,
    pageSize: number,
    sort: string,
    filter: FilterModel
  ): Observable<any> {

    let params = new HttpParams()
      .set('PageIndex', pageIndex.toString())
      .set('PageSize', pageSize.toString())
      .set('Sort', sort || '');
    params = this.appendFilterParams(params, filter);
    const url = `${API_USERS_URL}/paginated?${this.buildFilterQuery(filter)}&PageIndex=${pageIndex}&PageSize=${pageSize}&Sort=${encodeURIComponent(sort || '')}`;
    console.log('Fetching paginated inventories with URL:', url);
    return this.http.get<ApiResponse<any[]>>(url, { observe: 'response' });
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
  fatchUsersBySearch(searchText: string) {
    const headers = new HttpHeaders().set('X-Skip-Interceptor', 'true'); // Custom header
    return this.http.get<{ data: SearchUserDto[] }>(
      `${API_USERS_URL}/search?query=${searchText}`,
      { headers }
    );
  }

  getUserByExactMatch(searchText: string) {
    const headers = new HttpHeaders().set('X-Skip-Interceptor', 'true'); // Custom header
    return this.http.get<{ data: SearchUserDto[] }>(
      `${API_USERS_URL}/users/match?query=${searchText}`,
      { headers }
    );
  }

  fatchActiveUsersBySearch(searchText: string) {
    const headers = new HttpHeaders().set('X-Skip-Interceptor', 'true'); // Custom header
    return this.http.get<{ data: SearchUserDto[] }>(
      `${API_USERS_URL}/active/search?query=${searchText}`,
      { headers }
    );
  }


  async createUsers(newUser: UsersRequestDto): Promise<ApiResponse<UsersRequestDto>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<UsersRequestDto>>(`${API_USERS_URL}/create-user`, newUser)
    );
  }

  fetchBranchesByLocation(locationId: number): Observable<ApiResponse<BranchRequestDto[]>> {
    return this.http.get<ApiResponse<BranchRequestDto[]>>(`${API_USERS_URL}/branch-by-locationId?locationId=${locationId}`);
  }

  fetchLocationsByBranch(branchId: number): Observable<ApiResponse<Location[]>> {
    return this.http.get<ApiResponse<Location[]>>(`${API_USERS_URL}/location-by-branchId?branchId=${branchId}`);
  }

  fetchRegionsByBranch(branchId: number): Observable<ApiResponse<RegionRequestDto[]>> {
    return this.http.get<ApiResponse<RegionRequestDto[]>>(`${API_USERS_URL}/region-by-branchId?branchId=${branchId}`);
  }

  fetchDepartments(): Observable<ApiResponse<DepartmentRequestDto[]>> {
    return this.http.get<ApiResponse<DepartmentRequestDto[]>>(`${API_USERS_URL}/get-department`);
  }

  fetchDesignationByDepartment(departmentId: number): Observable<ApiResponse<DesignationRequestDto[]>> {
    return this.http.get<ApiResponse<DesignationRequestDto[]>>(`${API_USERS_URL}/designation-by-departmentId?departmentId=${departmentId}`);
  }

  fetchRoles(): Observable<ApiResponse<Role[]>> {
    return this.http.get<ApiResponse<Role[]>>(`${API_USERS_URL}/get-user-roles`);
  }

  fetchReportingTo(departmentId: number): Observable<ApiResponse<IAppUsers[]>> {
    return this.http.get<ApiResponse<IAppUsers[]>>(`${API_USERS_URL}/get-reporting-to?departmentId=${departmentId}`);
  }

  fetchPreviouslyHeldBy(): Observable<ApiResponse<IAppUsers[]>> {
    return this.http.get<ApiResponse<IAppUsers[]>>(`${API_USERS_URL}/get-previously-held-by`);
  }

  fetchLicenseType(): Observable<ApiResponse<ILicenseType[]>> {
    return this.http.get<ApiResponse<ILicenseType[]>>(`${API_USERS_URL}/Grouplicense-type`);
  }

  fetchOffRoleEmployeeCode(): Observable<ApiResponse<number>> {
    return this.http.get<ApiResponse<number>>(`${API_USERS_URL}/get-employee-code`);
  }

  async deleteUser(id: number): Promise<ApiResponse<UsersRequestDto>> {
    return await firstValueFrom(
      this.http.delete<ApiResponse<UsersRequestDto>>(`${API_USERS_URL}/delete?id=` + id));
  }

  // Export Excell File Service 

  exportExcelFile(sort: string, filter: FilterModel): Observable<Blob> {
    const workdayId = encodeURIComponent(filter?.workdayId?.filter?.trim() || '');
    const employeeCode = encodeURIComponent(filter?.employeeCode?.filter?.trim() || '');
    const firstName = encodeURIComponent(filter?.firstName?.filter?.trim() || '');
    const sortParam = encodeURIComponent(sort?.trim() || '');

    const url = `${API_USERS_URL}/excel-export?WorkdayId=${workdayId}` +
      `&EmployeeCode=${employeeCode}` +
      `&FirstName=${firstName}` +
      `&Sort=${sortParam}`;

    return this.http.get(url, {
      responseType: 'blob',
    });
  }

  async updateStatus(id: number): Promise<ApiResponse<UsersRequestDto>> {
    return await firstValueFrom(
      this.http.patch<ApiResponse<UsersRequestDto>>(`${API_USERS_URL}/update-status?id=` + id, {},));
  }

  async fetchCurrentUser(): Promise<ApiResponse<UserModel>> {
    return await firstValueFrom(
      this.http.get<ApiResponse<UserModel>>(`${authUrlV1}/me`));
  }

  exportUserTemplate(): Observable<Blob> {
    return this.http.get(`${API_USERS_URL}/export-user-template`, { responseType: 'blob' });
  }

  async validateUserFile(file: File): Promise<ApiResponse<any>> {

    try {
      const formData = new FormData();
      formData.append('file', file);

      return await firstValueFrom(
        this.http.post<ApiResponse<any>>(`${API_USERS_URL}/validate-user-data`, formData)
      );
    } catch (error) {
      console.error('File upload failed:', error);
      throw new Error('Failed to upload user file. Please try again.');
    }
  }

  triggerUserDataImport(requestNumber: string, updateSapAdminCode: boolean): Observable<ApiResponse<any>> {
    const encodedRequestNumber = encodeURIComponent(requestNumber);
    const encodedUpdateFlag = encodeURIComponent(String(updateSapAdminCode));
    const url = `${API_USERS_URL}/import-user-data?requestNumber=${encodedRequestNumber}&updateSapAdminCode=${encodedUpdateFlag}`;
    return this.http.get<ApiResponse<any>>(url);
  }
  getDepartmentList(id: number) {
    return this.http.get<any[]>(`${API_USERS_URL}/department-list?Id=${id}`);
  }
  saveSelectedDepartments(payload: { userId: number; departmentIds: number[] }): Observable<any> {
    return this.http.post<any>(`${API_USERS_URL}/map-departments`, payload);
  }

  getSBUDepartmentMappings(userId: number) {
    return this.http.get<any[]>(`${API_USERS_URL}/${userId}/sbu-department-mappings`);
  }

  getBCMBranchMappings(userId: number) {
    return this.http.get<any[]>(`${API_USERS_URL}/${userId}/bm-branch-mappings`);
  }

  getBCMLocationMappings(userId: number) {
    return this.http.get<any[]>(`${API_USERS_URL}/${userId}/bcm-location-mappings`);
  }

  saveSBUMappings(payload: { userId: number; departmentIds: number[] }): Observable<any> {
    return this.http.post<any>(`${API_USERS_URL}/map-sbu-departments`, payload);
  }

  saveBMBranchMappings(payload: { userId: number; branchIds: number[] }): Observable<any> {
    return this.http.post<any>(`${API_USERS_URL}/map-bm-branches`, payload);
  }

  saveBCMLocationMappings(payload: { userId: number; locationIds: number[] }): Observable<any> {
    return this.http.post<any>(`${API_USERS_URL}/map-bcm-locations`, payload);
  }
}
