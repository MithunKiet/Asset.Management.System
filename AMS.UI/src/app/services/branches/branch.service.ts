import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { firstValueFrom, Observable } from 'rxjs';
import { ApiResponse } from 'src/app/models/api-response.model';
import { IBranch } from 'src/app/models/dto/branch/branch';
import { BranchRequestDto } from 'src/app/models/dto/branch/branchRequestDto';
import { environment } from 'src/environments/environment';
const API_BRANCH_URL = `${environment.apiBaseUrls.v1}branches`;

@Injectable({
  providedIn: 'root'
})
export class BranchService {

  constructor(private http: HttpClient) {

  }

  fetchBranches(): Observable<ApiResponse<IBranch[]>> {
    return this.http.get<ApiResponse<IBranch[]>>(API_BRANCH_URL);
  }


  fetchActivateBranches(): Observable<ApiResponse<IBranch[]>> {
    return this.http.get<ApiResponse<IBranch[]>>(API_BRANCH_URL + '/active-branches');
  }

  getLocationsForBranch(branchId: number): Observable<ApiResponse<any[]>> {
      return this.http.get<ApiResponse<any[]>>(`${API_BRANCH_URL}/${branchId}/locations`);
    }

  async addBranch(newState: BranchRequestDto): Promise<ApiResponse<BranchRequestDto>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<BranchRequestDto>>(`${API_BRANCH_URL}/create-update`, newState)
    );
  }

  async updateStatus(id: number): Promise<ApiResponse<BranchRequestDto>> {
    return await firstValueFrom(
      this.http.patch<ApiResponse<BranchRequestDto>>(`${API_BRANCH_URL}/update-status?id=` + id, {},));
  }

  async deleteBranch(id: number): Promise<ApiResponse<BranchRequestDto>> {
    return await firstValueFrom(
      this.http.delete<ApiResponse<BranchRequestDto>>(`${API_BRANCH_URL}/delete?id=` + id));
  }
}
