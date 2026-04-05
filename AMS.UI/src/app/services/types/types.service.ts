import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiResponse } from 'src/app/models/api-response.model';
import { Type } from 'src/app/models/dto/types/type';
import { environment } from 'src/environments/environment';

const API_TYPE_URL = `${environment.apiBaseUrls.v1}type`;

@Injectable({
  providedIn: 'root'
})
export class TypesService {

  constructor(private http: HttpClient) { }
  
  fatchTypes(): Observable<ApiResponse<Type[]>> {
    return this.http.get<ApiResponse<Type[]>>(API_TYPE_URL + '/types');
  }
}
