import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { firstValueFrom, Observable } from 'rxjs';
import { ApiResponse } from 'src/app/models/api-response.model';
import { State } from 'src/app/models/dto/states/state';
import { StateRequestDto } from 'src/app/models/dto/states/stateRequestDto';
import { environment } from 'src/environments/environment';

const API_STATE_URL = `${environment.apiBaseUrls.v1}state`;

@Injectable({
  providedIn: 'root'
})
export class StateService {

  constructor(private http: HttpClient) {

  }

  getStates(): Observable<ApiResponse<State[]>> {
    return this.http.get<ApiResponse<State[]>>(API_STATE_URL + '/states');
  }

  getActiveStates(): Observable<ApiResponse<State[]>> {
    return this.http.get<ApiResponse<State[]>>(API_STATE_URL + '/active-states');
  }

  async addState(newState: StateRequestDto): Promise<ApiResponse<StateRequestDto>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<StateRequestDto>>(`${API_STATE_URL}/create-update`, newState)
    );
  }

  async updateStatus(id: number): Promise<ApiResponse<StateRequestDto>> {
    return await firstValueFrom(
      this.http.patch<ApiResponse<StateRequestDto>>(`${API_STATE_URL}/update-status?id=` + id, {},));
  }

  async deleteState(id: number): Promise<ApiResponse<StateRequestDto>> {
    return await firstValueFrom(
      this.http.delete<ApiResponse<StateRequestDto>>(`${API_STATE_URL}/delete?id=` + id));
  }

}
