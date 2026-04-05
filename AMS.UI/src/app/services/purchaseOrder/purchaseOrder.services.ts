import { HttpClient, HttpHeaders } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { FilterModel } from "ag-grid-community";
import { firstValueFrom, Observable } from "rxjs";
import { ApiResponse } from "src/app/models/api-response.model";
import { environment } from "src/environments/environment";
import { IPurchaseOrder } from "src/app/models/dto/purchaseOrder/IPurchaseOrderMaster";
import { IPurchaseOrderTypes } from "src/app/models/dto/purchaseOrder/IPurchaseOrderTypes";
import { PurchaseOrderReqDto } from "src/app/models/dto/purchaseOrder/purchaseOrderRequestDto";


const API_PurchaseOrder_URL = `${environment.apiBaseUrls.v1}PurchaseOrder`;
const API_TransactionOrder_URL = `${environment.apiBaseUrls.v1}Transaction`;

@Injectable({
  providedIn: 'root'
})

export class PurchaseOrderService {

  constructor(private http: HttpClient) {
  }

  fetchPaginatedPurchaseOrders(
    pageIndex: number,
    pageSize: number,
    sort: string,
    filter: FilterModel
  ): Observable<any> {
    const orderPurchaseCode = encodeURIComponent(filter?.orderPurchaseCode?.filter || '');
    const statusFilter = encodeURIComponent(filter?.status?.filter || '');
    const vendorNameFilter = encodeURIComponent(filter?.vendorName?.filter || '');
    const shippingAddressFilter = encodeURIComponent(filter?.shippingAddress?.filter || '');
    const reference0Filter = encodeURIComponent(filter?.reference0?.filter || '');
    const reference1Filter = encodeURIComponent(filter?.reference1?.filter || '');
    const remarkFilter = encodeURIComponent(filter?.remark?.filter || '');
    const orderTypeNameFilter = encodeURIComponent(filter?.orderTypeName?.filter || '');
    const oasCodeFilter = encodeURIComponent(filter?.oasCode?.filter || '');
    const departmentNameFilter = encodeURIComponent(filter?.departmentName?.filter || '');
    const billingAddressFilter = encodeURIComponent(filter?.billingAddress?.filter || '');
    const sortParam = encodeURIComponent(sort || '');

    return this.http.get<ApiResponse<IPurchaseOrder[]>>(
      API_PurchaseOrder_URL +
      `/paginated?orderPurchaseCode=${orderPurchaseCode}&status=${statusFilter}&VendorName=${vendorNameFilter}&ShippingAddress=${shippingAddressFilter}&Reference0=${reference0Filter}&Reference1=${reference1Filter}&Remark=${remarkFilter}&OrderTypeName=${orderTypeNameFilter}&OasCode=${oasCodeFilter}&DepartmentName=${departmentNameFilter}&BillingAddress=${billingAddressFilter}&PageIndex=${pageIndex}&PageSize=${pageSize}&Sort=${sort}`,
      {
        observe: 'response', // ✅ Get full HTTP response (headers + body)
      }
    );
  }

  fetchPurchaseOrderTypes(): Observable<ApiResponse<IPurchaseOrderTypes[]>> {
    return this.http.get<ApiResponse<IPurchaseOrderTypes[]>>(`${API_PurchaseOrder_URL}/purchase-order-type`);
  }

  async createPurchaseOrder(newPurchaseOrder: PurchaseOrderReqDto): Promise<ApiResponse<PurchaseOrderReqDto>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<PurchaseOrderReqDto>>(`${API_PurchaseOrder_URL}/create-update`, newPurchaseOrder)
    );
  }

  fetchPODetailsById(id: number): Observable<ApiResponse<IPurchaseOrder>> {
    return this.http.get<ApiResponse<IPurchaseOrder>>(`${API_PurchaseOrder_URL}/po-details-by-Id?id=${id}`);
  }

  async deletePurchaseOrder(id: number): Promise<ApiResponse<PurchaseOrderReqDto>> {
    return await firstValueFrom(
      this.http.delete<ApiResponse<PurchaseOrderReqDto>>(`${API_PurchaseOrder_URL}/delete?id=` + id));
  }

  fatchPurchaseOrderCode(orderId: number): Observable<ApiResponse<string>> {
    return this.http.get<ApiResponse<string>>(API_PurchaseOrder_URL + `/${orderId}/purchaseorder-asset-code`);
  }

  generatePoInfoPdf(data: string): Observable<Blob> {
    const purchaseOrderNumber = encodeURIComponent(data);
    // GET request with responseType set to 'blob' to handle binary data
    return this.http.get(`${API_TransactionOrder_URL}/po-acknowledge-details/${purchaseOrderNumber}`, { responseType: 'blob' });
  }

  private buildFilterQuery(filter: FilterModel): string {
    const keys = Object.keys(filter || {});
    return keys
      .map(key => `${key}=${encodeURIComponent(filter[key]?.filter?.trim() || '')}`)
      .join('&');
  }

  exportExcelFile(sort: string, filter: FilterModel): Observable<Blob> {
    const url = `${API_PurchaseOrder_URL}/excel-export?${this.buildFilterQuery(filter)}&Sort=${encodeURIComponent(sort || '')}`;
    return this.http.get(url, { responseType: 'blob' });
  }

  async uploadInventoryOASFile(file: File, purchaseorderId: number): Promise<ApiResponse<PurchaseOrderReqDto[]>> {
      try {
        const formData = new FormData();
        formData.append('file', file);
        return await firstValueFrom(
          this.http.post<ApiResponse<PurchaseOrderReqDto[]>>(
            `${API_PurchaseOrder_URL}/${purchaseorderId}/upload-oas-file`,
            formData
          )
        );
      } catch (error) {
        console.error('File upload failed:', error);
        throw new Error('Failed to upload inventory file. Please try again.');
      }
    }

}