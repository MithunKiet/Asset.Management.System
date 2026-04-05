import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiResponse } from 'src/app/models/api-response.model';
import { Ownership } from 'src/app/models/dto/ownership/ownership';
import { environment } from 'src/environments/environment';
const API_OWNERSHIP_URL = `${environment.apiBaseUrls.v1}ownership`;

@Injectable({
  providedIn: 'root'
})
export class OwnershipService {

  constructor(private http: HttpClient) { }
  fatchOwnerships(): Observable<ApiResponse<Ownership[]>> {
    return this.http.get<ApiResponse<Ownership[]>>(API_OWNERSHIP_URL + '/ownerships');
  }
}
