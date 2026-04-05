import { HttpClient, HttpHeaders } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { FilterModel } from "ag-grid-community";
import { firstValueFrom, Observable } from "rxjs";
import { ApiResponse } from "src/app/models/api-response.model";
import { environment } from "src/environments/environment";
import { SoftwareInventories } from "src/app/models/dto/softwareInventories/swInventories";
import { SoftwareInventoriesRequestDto } from "src/app/models/dto/softwareInventories/swInventoriesRequestDto";
import { Organization } from "src/app/models/dto/organization/organization";
import { OrganizationDepartment } from "src/app/models/dto/organization/OrganizationDepartment";
import { ISoftwareMaster } from "src/app/models/dto/softwareInventories/ISoftwareMaster";
import { swMasterRequestDto } from "src/app/models/dto/softwareInventories/swMasterRequestDto";
import { LicenseAllocationRequestDto } from "src/app/models/dto/licenseAllocation/license-allocation-requestDto";
import { ILicenseAllocationView } from "src/app/models/dto/licenseAllocation/license-allocationView";
import { ILicenceType } from "src/app/models/dto/licenseAllocation/licenseType";
import { ITransactionType } from "src/app/models/dto/licenseAllocation/transactionType";
import { IUserLicenseView } from "src/app/models/dto/licenseView/Return/userLicenseView";
import { UserLicenceRequestDto } from "src/app/models/dto/licenseView/userLicenceRequestDto";
import { FilterUtils } from "../utils/filter-utils";
import { AvailablSoftware } from "src/app/models/dto/softwareInventories/available-softwaredto";






const API_LICENCEINVENTORIES_URL = `${environment.apiBaseUrls.v1}LicenseInventory`;
const API_Department_URL = `${environment.apiBaseUrls.v1}department`;
const API_ORG_URL = `${environment.apiBaseUrls.v1}organization`;


@Injectable({
  providedIn: 'root'
})

export class SoftwareInventoriesService {

  constructor(private http: HttpClient) {
  }

fetchPaginatedLicenceInventories(
  pageIndex: number,
  pageSize: number,
  sort: string,
  filter: FilterModel,
  sortDir: 'asc' | 'desc' = 'desc'
): Observable<any> {
  const softwareModelId = encodeURIComponent((filter?.softwareModelId?.filter ?? '').toString().trim());
  const softwareName    = encodeURIComponent((filter?.softwareName?.filter ?? '').toString().trim());
  const licenseKey      = encodeURIComponent((filter?.licenseKey?.filter ?? '').toString().trim());
  const vendorId        = encodeURIComponent((filter?.vendorId?.filter ?? '').toString().trim());
  const vendorName      = encodeURIComponent((filter?.vendorName?.filter ?? '').toString().trim());
  const organizationId  = encodeURIComponent((filter?.organizationId?.filter ?? '').toString().trim());
  const departmentId    = encodeURIComponent((filter?.departmentId?.filter ?? '').toString().trim());
  const departmentName  = encodeURIComponent((filter?.departmentName?.filter ?? '').toString().trim());
  const serialNumber  = encodeURIComponent((filter?.serialNumber?.filter ?? '').toString().trim());
  const licenceType     = encodeURIComponent((filter?.licenceType?.filter ?? '').toString().trim());
  const fromDate        = encodeURIComponent((filter?.fromDate?.filter ?? '').toString().trim());
  const toDate          = encodeURIComponent((filter?.toDate?.filter ?? '').toString().trim());
  const invoiceNumber   = encodeURIComponent((filter?.invoiceNumber?.filter ?? '').toString().trim());
  const remark          = encodeURIComponent((filter?.remark?.filter ?? '').toString().trim());
  const aboutSoftware   = encodeURIComponent((filter?.aboutSoftware?.filter ?? '').toString().trim());
  const softwareStatus   = encodeURIComponent((filter?.softwareStatus?.filter ?? '').toString().trim());
  const search          = encodeURIComponent((filter?.search?.filter ?? '').toString().trim());

  const sortParam    = encodeURIComponent((sort ?? '').toString().trim());
  const sortDirParam = encodeURIComponent((sortDir ?? 'desc').toString().trim());

  const url = `${API_LICENCEINVENTORIES_URL}/paginated`
    + `?SoftwareModelId=${softwareModelId}`
    + `&SoftwareName=${softwareName}`
    + `&LicenseKey=${licenseKey}`
    + `&VendorId=${vendorId}`
    + `&VendorName=${vendorName}`
    + `&OrganizationId=${organizationId}`
    + `&DepartmentId=${departmentId}`
    + `&DepartmentName=${departmentName}`
    + `&SerialNumber=${serialNumber}`
    + `&LicenceType=${licenceType}`
    + `&FromDate=${fromDate}`
    + `&ToDate=${toDate}`
    + `&InvoiceNumber=${invoiceNumber}`
    + `&Remark=${remark}`
    + `&AboutSoftware=${aboutSoftware}`
    + `&SoftwareStatus=${softwareStatus}`
    + `&Search=${search}`
    + `&PageIndex=${pageIndex}`
    + `&PageSize=${pageSize}`
    + `&Sort=${sortParam}`
    + `&SortDir=${sortDirParam}`;

  return this.http.get<ApiResponse<any[]>>(url, { observe: 'response' });
}




async createLicenceInventory(licenceInventoryDto: FormData): Promise<ApiResponse<SoftwareInventoriesRequestDto>> {
  return await firstValueFrom(
    this.http.post<ApiResponse<SoftwareInventoriesRequestDto>>(
      `${API_LICENCEINVENTORIES_URL}/create-update`,
      licenceInventoryDto
    )
  );
}


  getOrganizations(): Observable<ApiResponse<Organization[]>> {
    return this.http.get<ApiResponse<Organization[]>>(API_ORG_URL + '/organizations');
  }

  fatchDepartmentsByOrganization(): Observable<ApiResponse<OrganizationDepartment[]>> {
    return this.http.get<ApiResponse<OrganizationDepartment[]>>(`${API_Department_URL}/departments-by-org`);
  }

  fetchLicenceMaster(): Observable<ApiResponse<ISoftwareMaster[]>> {
    return this.http.get<ApiResponse<ISoftwareMaster[]>>(API_LICENCEINVENTORIES_URL + '/software-master');
  }

  async createLicenceMaster(newUser: swMasterRequestDto): Promise<ApiResponse<swMasterRequestDto>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<swMasterRequestDto>>(`${API_LICENCEINVENTORIES_URL}/create-licence-update`, newUser)
    );
  }

  fatchDepartmentLicenceCode(softwareId: number): Observable<ApiResponse<string>> {
    return this.http.get<ApiResponse<string>>(API_LICENCEINVENTORIES_URL + `/${softwareId}/department-licence-code`);
  }

  exportLicenceInventoryExcelFile(sort: string, filter: FilterModel): Observable<Blob> {
   const softwareModelId = encodeURIComponent((filter?.softwareModelId?.filter ?? '').toString().trim());
  const softwareName    = encodeURIComponent((filter?.softwareName?.filter ?? '').toString().trim());
  const licenseKey      = encodeURIComponent((filter?.licenseKey?.filter ?? '').toString().trim());
  const vendorId        = encodeURIComponent((filter?.vendorId?.filter ?? '').toString().trim());
  const vendorName      = encodeURIComponent((filter?.vendorName?.filter ?? '').toString().trim());
  const organizationId  = encodeURIComponent((filter?.organizationId?.filter ?? '').toString().trim());
  const departmentId    = encodeURIComponent((filter?.departmentId?.filter ?? '').toString().trim());
  const departmentName  = encodeURIComponent((filter?.departmentName?.filter ?? '').toString().trim());
  const serialNumber  = encodeURIComponent((filter?.serialNumber?.filter ?? '').toString().trim());
  const licenceType     = encodeURIComponent((filter?.licenceType?.filter ?? '').toString().trim());
  const fromDate        = encodeURIComponent((filter?.fromDate?.filter ?? '').toString().trim());
  const toDate          = encodeURIComponent((filter?.toDate?.filter ?? '').toString().trim());
  const invoiceNumber   = encodeURIComponent((filter?.invoiceNumber?.filter ?? '').toString().trim());
  const remark          = encodeURIComponent((filter?.remark?.filter ?? '').toString().trim());
  const aboutSoftware   = encodeURIComponent((filter?.aboutSoftware?.filter ?? '').toString().trim());
  const softwareStatus   = encodeURIComponent((filter?.softwareStatus?.filter ?? '').toString().trim());
  const search          = encodeURIComponent((filter?.search?.filter ?? '').toString().trim());

  const sortParam    = encodeURIComponent((sort ?? '').toString().trim());

  const url = `${API_LICENCEINVENTORIES_URL}/excel-export?SoftwareModelId=${softwareModelId}`
    + `&SoftwareName=${softwareName}`
    + `&LicenseKey=${licenseKey}`
    + `&VendorId=${vendorId}`
    + `&VendorName=${vendorName}`
    + `&OrganizationId=${organizationId}`
    + `&DepartmentId=${departmentId}`
    + `&DepartmentName=${departmentName}`
    + `&SerialNumber=${serialNumber}`
    + `&LicenceType=${licenceType}`
    + `&FromDate=${fromDate}`
    + `&ToDate=${toDate}`
    + `&InvoiceNumber=${invoiceNumber}`
    + `&Remark=${remark}`
    + `&AboutSoftware=${aboutSoftware}`
    + `&SoftwareStatus=${softwareStatus}`
    + `&Search=${search}`
    + `&Sort=${sortParam}`

     return this.http.get(url, {
    responseType: 'blob',
  });
  }

  async uploadSoftwareInventoryFile(file: File, Id: number): Promise<ApiResponse<SoftwareInventoriesRequestDto[]>> {
    try {
      const formData = new FormData();
      formData.append('file', file);
      return await firstValueFrom(
        this.http.post<ApiResponse<SoftwareInventoriesRequestDto[]>>(`${API_LICENCEINVENTORIES_URL}/${Id}/upload-si-file`, formData)
      );
    }
    catch (error) {
      console.error('File upload failed:', error);
      throw new Error('Failed to upload Licence Inventory file. Please try again.');
    }
  }

  fetchLicenseById(Id: number): Observable<ApiResponse<ILicenseAllocationView>> {
    return this.http.get<ApiResponse<ILicenseAllocationView>>(API_LICENCEINVENTORIES_URL + `/${Id}/license-by-id`);
  }


  fetchTransactionType(): Observable<ApiResponse<ITransactionType[]>> {
    return this.http.get<ApiResponse<ITransactionType[]>>(API_LICENCEINVENTORIES_URL + '/transaction-type');
  }

  fetchLicenseType(): Observable<ApiResponse<ILicenceType[]>> {
    return this.http.get<ApiResponse<ILicenceType[]>>(API_LICENCEINVENTORIES_URL + '/license-type');
  }

  async allocateUserLicence(userLicense: LicenseAllocationRequestDto): Promise<ApiResponse<LicenseAllocationRequestDto>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<LicenseAllocationRequestDto>>(`${API_LICENCEINVENTORIES_URL}/license-allocation`, userLicense)
    );
  }

  //#region  User Licence View

fetchAvailableSoftware(): Observable<ApiResponse<AvailablSoftware[]>> {
    return this.http.get<ApiResponse<AvailablSoftware[]>>(API_LICENCEINVENTORIES_URL + '/available-for-allocation');
  }


  fetchPaginatedUserLicenseTransaction(
    pageIndex: number,
    pageSize: number,
    sort: string,
    filter: FilterModel
  ): Observable<any> {
    const queryString = FilterUtils.buildQueryParamsFromGrid(sort, filter, true, pageIndex, pageSize);
    const url = `${API_LICENCEINVENTORIES_URL}/paginated?${queryString}`;
    return this.http.get<ApiResponse<any[]>>(url, { observe: 'response' });
  }



  async returnUserLicese(returnLicenseUser: UserLicenceRequestDto): Promise<ApiResponse<UserLicenceRequestDto>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<UserLicenceRequestDto>>(`${API_LICENCEINVENTORIES_URL}/license-return`, returnLicenseUser)
    );
  }

    async deleteSoftwareLicense(id: number): Promise<ApiResponse<any>> {
      return await firstValueFrom(
        this.http.delete<ApiResponse<any>>(`${API_LICENCEINVENTORIES_URL}/delete?id=` + id)
      )
    }
  //#endregion


}