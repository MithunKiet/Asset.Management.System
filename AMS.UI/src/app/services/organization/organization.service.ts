import { Injectable } from '@angular/core';
import { OrganizationHttpService } from './organization-http.service';
import { OrganizationDto } from 'src/app/models/dto/organization/organizationDto';
import { environment } from 'src/environments/environment';
import { AuthService, UserType } from 'src/app/modules/auth';
import { firstValueFrom, Observable } from 'rxjs';
import { ApiResponse } from 'src/app/models/api-response.model';
import { Organization } from 'src/app/models/dto/organization/organization';
import { HttpClient } from '@angular/common/http';
import { OrganizationDepartment } from 'src/app/models/dto/organization/OrganizationDepartment';

const API_ORG_URL = `${environment.apiBaseUrls.v1}organization`;

@Injectable({
  providedIn: 'root'
})
export class OrganizationService {
  token: string;
  isLoading: Observable<UserType>
   
  constructor(private http: HttpClient) {
    //this.token = this.authService.getToken() || '';
 
  }

  getOrganizations(): Observable<ApiResponse<Organization[]>> {
    return this.http.get<ApiResponse<Organization[]>>(API_ORG_URL + '/organizations');
  }

    
  async addOrganization(newOrganization: OrganizationDto): Promise<ApiResponse<OrganizationDto>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<OrganizationDto>>(`${API_ORG_URL}/create-update`, newOrganization)
    );
  }

  fatchDepartmentsByOrganization(organizationId: number): Observable<ApiResponse<OrganizationDepartment[]>> {
    return this.http.get<ApiResponse<OrganizationDepartment[]>>(`${API_ORG_URL}/${organizationId}/departments`);
  }

  async updateStatus(id: number): Promise<ApiResponse<OrganizationDto>> {
    return await firstValueFrom(
      this.http.patch<ApiResponse<OrganizationDto>>(`${API_ORG_URL}/update-status?id=`+ id,  {},));
  }
  
  async deleteOrganization(id: number): Promise<ApiResponse<OrganizationDto>> {
    return await firstValueFrom(
      this.http.delete<ApiResponse<OrganizationDto>>(`${API_ORG_URL}/delete?id=`+ id));
  }
 
}
