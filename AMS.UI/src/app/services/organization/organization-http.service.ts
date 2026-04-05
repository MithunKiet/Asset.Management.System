import { Injectable } from '@angular/core';
import { environment } from 'src/environments/environment';
import { OrganizationDto } from 'src/app/models/dto/organization/organizationDto';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import axios, { AxiosInstance } from 'axios';
const API_AUTH_URL = `${environment.apiUrl}organization`;

@Injectable({
  providedIn: 'root'
})
export class OrganizationHttpService {

  constructor(private http: HttpClient) { }
  
  createOrganization(organization: OrganizationDto): Observable<OrganizationDto> {
    return this.http.post<OrganizationDto>(`${API_AUTH_URL}/create-update`, organization);
  }

}
