import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { firstValueFrom, Observable } from "rxjs";
import { ApiResponse } from "src/app/models/api-response.model";
import { Division } from "src/app/models/dto/division/division";
import { DivisionRequestDto } from "src/app/models/dto/division/divisionRequestDto";
import { Environment } from "prismjs";
import { environment } from "src/environments/environment";

const API_Division_URL = `${environment.apiBaseUrls.v1}division`;


@Injectable({
  providedIn: 'root'
})
export class DivisionService {

  constructor(private http: HttpClient) {

  }

  fetchDivisions(): Observable<ApiResponse<Division[]>> {

    return this.http.get<ApiResponse<Division[]>>(API_Division_URL + '/divisions')
  }

  async addDivision(newState: DivisionRequestDto): Promise<ApiResponse<DivisionRequestDto>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<DivisionRequestDto>>(`${API_Division_URL}/create-update`, newState)
    );
  }

  async updateStatus(id: number): Promise<ApiResponse<DivisionRequestDto>> {
    return await firstValueFrom(
      this.http.patch<ApiResponse<DivisionRequestDto>>(`${API_Division_URL}/update-status?id=` + id, {},));
  }

  async deleteDivision(id: number): Promise<ApiResponse<DivisionRequestDto>> {
    return await firstValueFrom(
      this.http.delete<ApiResponse<DivisionRequestDto>>(`${API_Division_URL}/delete?id=` + id)
    )

  }

}


