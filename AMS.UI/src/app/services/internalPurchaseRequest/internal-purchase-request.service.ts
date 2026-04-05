import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { firstValueFrom, Observable } from "rxjs";
import { ApiResponse } from "src/app/models/api-response.model";
import { environment } from "src/environments/environment";
import { FilterUtils } from "../utils/filter-utils";

const API_IPR_URL = `${environment.apiBaseUrls.v1}internalpurchaserequest`;

@Injectable({
    providedIn: 'root'
})

export class InternalPurchaseRequestService {

    constructor(private http: HttpClient) {
    }

    async createPurchaseRequest(request: any): Promise<ApiResponse<any>> {
        return await firstValueFrom(
            this.http.post<ApiResponse<any>>(`${API_IPR_URL}/create-update`, request)
        );
    }


    fetchPaginatedRequests(
        pageIndex: number,
        pageSize: number,
        sort: string,
        filter: any
    ): Observable<any> {
        const queryParams = FilterUtils.buildQueryParamsFromGrid2(sort, filter, true, pageIndex, pageSize);
        const url = `${API_IPR_URL}/paginated?${queryParams}`;
        return this.http.get<ApiResponse<any[]>>(url, { observe: 'response' });
    }


    async deletePurchaseRequest(id: number): Promise<ApiResponse<any>> {
        return await firstValueFrom(
            this.http.delete<ApiResponse<any>>(`${API_IPR_URL}/delete?id=${id}`)
        );
    }

    async approvePurchaseRequest(id: number): Promise<ApiResponse<any>> {
        return await firstValueFrom(
            this.http.post<ApiResponse<any>>(`${API_IPR_URL}/approve?id=${id}`, {})
        );
    }

    async rejectPurchaseRequest(id: number, remark: string): Promise<ApiResponse<any>> {
        return await firstValueFrom(
            this.http.post<ApiResponse<any>>(`${API_IPR_URL}/reject?id=${id}`, { remark })
        );
    }

    getApprovalConfig(): Observable<ApiResponse<any[]>> {
        return this.http.get<ApiResponse<any[]>>(`${API_IPR_URL}/approval-config`);
    }
}
