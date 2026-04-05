import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiResponse } from 'src/app/models/api-response.model';
import { AppRole } from 'src/app/models/dto/roles/roles';
import { environment } from 'src/environments/environment';
const API_ROLE_URL = `${environment.apiBaseUrls.v1}roles`;

@Injectable({
  providedIn: 'root'
})
export class RolesService {

  constructor(private http: HttpClient) { }

  fatchAllRole(): Observable<ApiResponse<AppRole[]>> {
    return this.http.get<ApiResponse<AppRole[]>>(API_ROLE_URL);
  }

}
