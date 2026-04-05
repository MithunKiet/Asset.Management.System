import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { firstValueFrom, Observable } from 'rxjs';
import { ApiResponse } from 'src/app/models/api-response.model';
import { ConditionMaster } from 'src/app/models/dto/masterData/condition-master.dto';
import { StatusMaster } from 'src/app/models/dto/masterData/status-master.dto';
import { UserGroupDto } from 'src/app/models/dto/users/usergroup';
import { environment } from 'src/environments/environment';
const API_MASTERS_URL = `${environment.apiBaseUrls.v1}masterdata`;

@Injectable({
  providedIn: 'root'
})
export class MastersService {

  constructor(private http: HttpClient) {
  }


  fatchCondition(): Observable<ApiResponse<ConditionMaster[]>> {
    return this.http.get<ApiResponse<ConditionMaster[]>>(API_MASTERS_URL + `/condition`)
  }

  fatchStatus(groupType: number): Observable<ApiResponse<StatusMaster[]>> {
    return this.http.get<ApiResponse<StatusMaster[]>>(API_MASTERS_URL + `/status/by-group/${groupType}`)
  }


  fatchAssetConfiguration(type: string): Observable<ApiResponse<any[]>> {
    return this.http.get<ApiResponse<any[]>>(API_MASTERS_URL + `/get-asset-hardware-specifications/${type}`)
  }



  fetchDecryptedValue(encryptedData: string): Observable<any> {
    const encoded = encodeURIComponent(encryptedData); // Must encode before sending
    return this.http.get<any>(`${API_MASTERS_URL}/decrypt/?encryptedData=${encoded}`);
  }
  fetchUserGroup(): Observable<ApiResponse<UserGroupDto[]>> {
    return this.http.get<ApiResponse<UserGroupDto[]>>(`${API_MASTERS_URL}/user-group`);
  }

  async createHardwareSpecification(hardwareSpecification: any): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<any>>(`${API_MASTERS_URL}/hardware-specifications`, hardwareSpecification)
    );
  }
  fetchProblems(): Observable<ApiResponse<any[]>> {
    return this.http.get<ApiResponse<any[]>>(`${API_MASTERS_URL}/problems`);
  }


  // 🔹 Create new problem
  async upsertProblem(model: any): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<any>>(`${API_MASTERS_URL}/problems`, model)
    );
  }

  // 🔹 Delete problem
  async deleteProblem(id: number): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.delete<ApiResponse<any>>(`${API_MASTERS_URL}/problems/${id}`)
    )
  }
  fetchSupplierType(): Observable<ApiResponse<any[]>> {
    return this.http.get<ApiResponse<any[]>>(`${API_MASTERS_URL}/supplier-type`);
  }

}
