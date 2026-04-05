import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { firstValueFrom, Observable } from 'rxjs';
import { ApiResponse } from 'src/app/models/api-response.model';
import { AccessoryAllocationRequest } from 'src/app/models/dto/accessories/accessory-allocation-request.dto';
import { AssetAcknowledgement } from 'src/app/models/dto/allocation/asset-acknowledgement.dto';
import { AssetAllocationRequestDto } from 'src/app/models/dto/allocation/asset-allocation-request.dto';
import { DatacardAllocationRequestDto } from 'src/app/models/dto/allocation/datacard-allocation-request.dto';
import { AccessoryInventoryDetailReturnView } from 'src/app/models/dto/asset-return/accessory-inventory-detail-return-view.dto';
import { AssetInventoryReturnView } from 'src/app/models/dto/asset-return/asset-anventory-return-view.dto';
import { AssetAcknowledgmentStatusRequest } from 'src/app/models/dto/assets/asset-acknowledgment-status-request.dto';
import { DatacardInventoryReturnView } from 'src/app/models/dto/datacard/datacard-inventory-return-view.dto';
import { SoftwareLicenseReturnView } from 'src/app/models/dto/licenseAllocation/license-allocation-return-view.dto';
import { ReturnRequest } from 'src/app/models/dto/return/return-request.dto';
import { SoftwareInventories } from 'src/app/models/dto/softwareInventories/swInventories';
import { TranferRequest } from 'src/app/models/dto/tranfer/tranfer-request.dto';
import { UserAssetTransactionHistory } from 'src/app/models/dto/transaction/user-asset-transaction-history.dto';
import { environment } from 'src/environments/environment';
import { FilterModel, FilterUtils } from '../utils/filter-utils';

const API_TRANSACTION_URL = `${environment.apiBaseUrls.v1}transaction`;

@Injectable({
  providedIn: 'root'
})
export class TransactionService {

  constructor(private http: HttpClient) { }

  async userAssetAllocation(request: AssetAllocationRequestDto): Promise<ApiResponse<AssetAllocationRequestDto>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<AssetAllocationRequestDto>>(`${API_TRANSACTION_URL}/user-allocation`, request)
    );
  }

  async userAccessoryAllocation(request: any): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<any>>(`${API_TRANSACTION_URL}/user-accessory-allocation`, request)
    );
  }

  fetchAssetAcknowledgeDetails(userAssetTransactionId: number, serialNumber: string): Observable<ApiResponse<any>> {
    return this.http.get<ApiResponse<any>>(`${API_TRANSACTION_URL}/asset-acknowledge-details/${userAssetTransactionId}/${serialNumber}`)
  }

  GetAccessoryAllocationDetails(requestId: string): Observable<ApiResponse<any>> {
    return this.http.get<ApiResponse<any>>(`${API_TRANSACTION_URL}/accessory-allocation/${requestId}`)
  }

  async submitAcknowledgmentStatus(request: AssetAcknowledgmentStatusRequest): Promise<ApiResponse<AssetAcknowledgmentStatusRequest>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<AssetAcknowledgmentStatusRequest>>(`${API_TRANSACTION_URL}/asset-acknowledgment-submit-status`, request)
    );
  }

  async submitAcknowledgmentStatusBulk(request: AssetAcknowledgmentStatusRequest[]): Promise<ApiResponse<AssetAcknowledgmentStatusRequest>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<AssetAcknowledgmentStatusRequest>>(
        `${API_TRANSACTION_URL}/asset-acknowledgment-submit-status/bulk`,
        request
      )
    );
  }


  fetchUserAssetsEligibleForReturn(userId: number): Observable<ApiResponse<AssetInventoryReturnView[]>> {
    return this.http.get<ApiResponse<AssetInventoryReturnView[]>>(`${API_TRANSACTION_URL}/users/${userId}/assets/return-eligible`)
  }

  fetchUserAssetsEligibleForLicense(userId: number): Observable<ApiResponse<AssetInventoryReturnView[]>> {
    return this.http.get<ApiResponse<AssetInventoryReturnView[]>>(`${API_TRANSACTION_URL}/users/${userId}/assets/license-eligible`)
  }

  fetchUserAccessoriesEligibleForReturn(userId: number): Observable<ApiResponse<AccessoryInventoryDetailReturnView[]>> {
    return this.http.get<ApiResponse<AccessoryInventoryDetailReturnView[]>>(`${API_TRANSACTION_URL}/users/${userId}/accessories/return-eligible`)
  }

  fetchUserDatacardEligibleForReturn(userId: number): Observable<ApiResponse<DatacardInventoryReturnView[]>> {
    return this.http.get<ApiResponse<DatacardInventoryReturnView[]>>(`${API_TRANSACTION_URL}/users/${userId}/datacard/return-eligible`)
  }



  fetchUserSoftwareEligibleForReturn(userId: number): Observable<ApiResponse<SoftwareLicenseReturnView[]>> {
    return this.http.get<ApiResponse<SoftwareLicenseReturnView[]>>(`${API_TRANSACTION_URL}/users/${userId}/software/return-eligible`)
  }

  fetchUserSoftwareAllocated(userId: number): Observable<ApiResponse<SoftwareInventories[]>> {
    return this.http.get<ApiResponse<SoftwareInventories[]>>(`${API_TRANSACTION_URL}/users/${userId}/software/software-allocate`)
  }



  async returnUserItems(payload: ReturnRequest): Promise<ApiResponse<ReturnRequest>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<ReturnRequest>>(`${API_TRANSACTION_URL}/return-user-items`, payload)
    );
  }

  async assetAccessoryTransferAsync(payload: TranferRequest): Promise<ApiResponse<TranferRequest>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<TranferRequest>>(`${API_TRANSACTION_URL}/asset-accessories/transfer`, payload)
    );
  }

  fatchHistoryAssetTransaction(inventoryId: number): Observable<ApiResponse<UserAssetTransactionHistory[]>> {
    return this.http.get<ApiResponse<UserAssetTransactionHistory[]>>(`${API_TRANSACTION_URL}/${inventoryId}/history`)
  }


  fatchHistoryAssetTransaction1(inventoryId: number): Observable<ApiResponse<UserAssetTransactionHistory[]>> {
    return this.http.get<ApiResponse<UserAssetTransactionHistory[]>>(`${API_TRANSACTION_URL}/${inventoryId}/history`)
  }

  async userDatacardAllocation(request: DatacardAllocationRequestDto): Promise<ApiResponse<DatacardAllocationRequestDto>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<DatacardAllocationRequestDto>>(`${API_TRANSACTION_URL}/user-datacard-allocation`, request)
    );
  }


  fetchApproverRole(): Observable<string> {
    return this.http.get<string>(
      `${API_TRANSACTION_URL}/assets/approver-role`,
      { responseType: 'text' as 'json' }
    );
  }
  fetchPOAcknowledgeDetails(purchaseOrderNumber: string): Observable<ApiResponse<any>> {
    return this.http.get<ApiResponse<any>>(
      `${API_TRANSACTION_URL}/po-acknowledge-details/${encodeURIComponent(purchaseOrderNumber)}`
    );
  }

  getAcknowledgedAssets(
    departmentId: number = 0,
    statusId: number = 0,
    searchText: string | '',
    fromDate?: string,
    toDate?: string
  ): Observable<ApiResponse<any[]>> {
    let url = `${API_TRANSACTION_URL}/acknowledged-assets?departmentId=${departmentId}&statusId=${statusId}&searchText=${searchText}`;

    if (fromDate) {
      url += `&fromDate=${encodeURIComponent(fromDate)}`;
    }
    if (toDate) {
      url += `&toDate=${encodeURIComponent(toDate)}`;
    }

    return this.http.get<ApiResponse<any[]>>(url);
  }



  getPagedAccessoryTransactions(
    pageIndex: number,
    pageSize: number,
    sort: string,
    filter: FilterModel,
    fromDate?: string,
    toDate?: string
  ): Observable<any> {
    let queryString = FilterUtils.buildQueryParamsFromGrid(sort, filter, true, pageIndex, pageSize);
    if (fromDate) {
      queryString += `&FromDate=${encodeURIComponent(fromDate)}`;
    }
    if (toDate) {
      queryString += `&ToDate=${encodeURIComponent(toDate)}`;
    }
    const url = `${API_TRANSACTION_URL}/accessory-transactions/paged?${queryString}`;
    return this.http.get<ApiResponse<any[]>>(url, { observe: 'response' });
  }

  exportAccessoryTransactionsExcel(
    sort: string,
    filter: FilterModel,
    fromDate?: string,
    toDate?: string
  ): Observable<Blob> {
    let queryString = FilterUtils.buildQueryParamsFromGrid(sort, filter);
    if (fromDate) {
      queryString += `&FromDate=${encodeURIComponent(fromDate)}`;
    }
    if (toDate) {
      queryString += `&ToDate=${encodeURIComponent(toDate)}`;
    }
    const url = `${API_TRANSACTION_URL}/accessory-transactions/excel-export?${queryString}`;
    return this.http.get(url, { responseType: 'blob' });
  }
}
