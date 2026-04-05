import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { FilterModel } from 'ag-grid-community';
import { firstValueFrom, Observable } from 'rxjs';
import { ApiResponse } from 'src/app/models/api-response.model';
import { IConnectionType } from 'src/app/models/dto/connectiontype/connectiontype';
import { IDatacard } from 'src/app/models/dto/datacard/datacard';
import { ViewDatacardInventoryView } from 'src/app/models/dto/datacard/datacard-view.dto';
import { DataCardDto } from 'src/app/models/dto/datacard/datacardDto';
import { IServcieProvider } from 'src/app/models/dto/service-provider/serviceprovider';
import { environment } from 'src/environments/environment';
const API_DATACARD_URL = `${environment.apiBaseUrls.v1}datacard`;
@Injectable({
  providedIn: 'root',
})
export class DatacardService {
  constructor(private http: HttpClient) { }

fetchPaginatedDatacard(
  pageIndex: number,
  pageSize: number,
  sort: string,
  filter: FilterModel
): Observable<any> {
  const isActiveStatus = encodeURIComponent(filter?.isActiveStatus?.filter?.trim() || '');
  const serviceProvider = encodeURIComponent(filter?.serviceProvider?.filter?.trim() || '');

  const datacardNumber = encodeURIComponent(filter?.datacardNumber?.filter?.trim() || '');
  const simNumber = encodeURIComponent(filter?.simNumber?.filter?.trim() || '');
  const accountNo = encodeURIComponent(filter?.accountNo?.filter?.trim() || '');
  const rental = encodeURIComponent(filter?.rental?.filter?.trim() || '');
  const connectionType = encodeURIComponent(filter?.connectionType?.filter?.trim() || '');
  const dateofIssue = encodeURIComponent(filter?.dateofIssue?.filter?.trim() || '');
  const suspendedDate = encodeURIComponent(filter?.suspendedDate?.filter?.trim() || '');

  const workdayId = encodeURIComponent(filter?.workdayId?.filter?.trim() || '');
  const employeeCode = encodeURIComponent(filter?.employeeCode?.filter?.trim() || '');
  const lastAssignedUser = encodeURIComponent(filter?.lastAssignedUser?.filter?.trim() || '');
  const email = encodeURIComponent(filter?.email?.filter?.trim() || '');
  const hrPosition = encodeURIComponent(filter?.hrPosition?.filter?.trim() || '');
  const contactNumber = encodeURIComponent(filter?.contactNumber?.filter?.trim() || '');
  const allocatedDate = encodeURIComponent(filter?.allocatedDate?.filter?.trim() || '');

  const previouslyUser = encodeURIComponent(filter?.previouslyUser?.filter?.trim() || '');
  const returnedDate = encodeURIComponent(filter?.returnedDate?.filter?.trim() || '');
  const returnedToUser = encodeURIComponent(filter?.returnedToUser?.filter?.trim() || '');

  const department = encodeURIComponent(filter?.department?.filter?.trim() || '');
  const organization = encodeURIComponent(filter?.organization?.filter?.trim() || '');
  const status = encodeURIComponent(filter?.status?.filter?.trim() || '');

  const isActive = encodeURIComponent(filter?.isActive?.filter?.trim() || '');
  const createdDate = encodeURIComponent(filter?.createdDate?.filter?.trim() || '');
  const updatedDate = encodeURIComponent(filter?.updatedDate?.filter?.trim() || '');

  const sortParam = encodeURIComponent(sort?.trim() || '');

  const url = `${API_DATACARD_URL}/paginated?ServiceProvider=${serviceProvider}` +
  
    `&isActiveStatus=${isActiveStatus}` +
    `&DatacardNumber=${datacardNumber}` +
    `&SimNumber=${simNumber}` +
    `&AccountNo=${accountNo}` +
    `&Rental=${rental}` +
    `&ConnectionType=${connectionType}` +
    `&DateofIssue=${dateofIssue}` +
    `&SuspendedDate=${suspendedDate}` +

    `&WorkdayId=${workdayId}` +
    `&EmployeeCode=${employeeCode}` +
    `&LastAssignedUser=${lastAssignedUser}` +
    `&Email=${email}` +
    `&HRPosition=${hrPosition}` +
    `&ContactNumber=${contactNumber}` +
    `&AllocatedDate=${allocatedDate}` +

    `&PreviouslyUser=${previouslyUser}` +
    `&ReturnedDate=${returnedDate}` +
    `&ReturnedToUser=${returnedToUser}` +

    `&Department=${department}` +
    `&Organization=${organization}` +
    `&Status=${status}` +

    `&IsActive=${isActive}` +
    `&CreatedDate=${createdDate}` +
    `&UpdatedDate=${updatedDate}` +

    `&PageIndex=${pageIndex}` +
    `&PageSize=${pageSize}` +
    `&Sort=${sortParam}`;

  return this.http.get<ApiResponse<DataCardDto[]>>(url, {
    observe: 'response',
  });
}

exportExcelFile(sort: string, filter: FilterModel): Observable<Blob> {
  const serviceProvider = encodeURIComponent(filter?.serviceProvider?.filter?.trim() || '');
  const datacardNumber = encodeURIComponent(filter?.datacardNumber?.filter?.trim() || '');
  const simNumber = encodeURIComponent(filter?.simNumber?.filter?.trim() || '');
  const accountNo = encodeURIComponent(filter?.accountNo?.filter?.trim() || '');
  const rental = encodeURIComponent(filter?.rental?.filter?.trim() || '');
  const connectionType = encodeURIComponent(filter?.connectionType?.filter?.trim() || '');
  const dateofIssue = encodeURIComponent(filter?.dateofIssue?.filter?.trim() || '');
  const suspendedDate = encodeURIComponent(filter?.suspendedDate?.filter?.trim() || '');

  const workdayId = encodeURIComponent(filter?.workdayId?.filter?.trim() || '');
  const employeeCode = encodeURIComponent(filter?.employeeCode?.filter?.trim() || '');
  const lastAssignedUser = encodeURIComponent(filter?.lastAssignedUser?.filter?.trim() || '');
  const email = encodeURIComponent(filter?.email?.filter?.trim() || '');
  const hrPosition = encodeURIComponent(filter?.hrPosition?.filter?.trim() || '');
  const contactNumber = encodeURIComponent(filter?.contactNumber?.filter?.trim() || '');
  const allocatedDate = encodeURIComponent(filter?.allocatedDate?.filter?.trim() || '');

  const previouslyUser = encodeURIComponent(filter?.previouslyUser?.filter?.trim() || '');
  const returnedDate = encodeURIComponent(filter?.returnedDate?.filter?.trim() || '');
  const returnedToUser = encodeURIComponent(filter?.returnedToUser?.filter?.trim() || '');

  const department = encodeURIComponent(filter?.department?.filter?.trim() || '');
  const branch = encodeURIComponent(filter?.branch?.filter?.trim() || '');
  const location = encodeURIComponent(filter?.location?.filter?.trim() || '');
  const organization = encodeURIComponent(filter?.organization?.filter?.trim() || '');
  const status = encodeURIComponent(filter?.status?.filter?.trim() || '');

  const isActive = encodeURIComponent(filter?.isActive?.filter?.trim() || '');
  const createdDate = encodeURIComponent(filter?.createdDate?.filter?.trim() || '');
  const updatedDate = encodeURIComponent(filter?.updatedDate?.filter?.trim() || '');

  const sortParam = encodeURIComponent(sort?.trim() || '');

  const url = `${API_DATACARD_URL}/excel-export?ServiceProvider=${serviceProvider}` +
    `&DatacardNumber=${datacardNumber}` +
    `&SimNumber=${simNumber}` +
    `&accountNo=${accountNo}` +
    `&Rental=${rental}` +
    `&ConnectionType=${connectionType}` +
    `&DateofIssue=${dateofIssue}` +
    `&SuspendedDate=${suspendedDate}` +

    `&WorkdayId=${workdayId}` +
    `&EmployeeCode=${employeeCode}` +
    `&LastAssignedUser=${lastAssignedUser}` +
    `&Email=${email}` +
    `&HRPosition=${hrPosition}` +
    `&ContactNumber=${contactNumber}` +
    `&AllocatedDate=${allocatedDate}` +

    `&PreviouslyUser=${previouslyUser}` +
    `&ReturnedDate=${returnedDate}` +
    `&ReturnedToUser=${returnedToUser}` +

    `&Department=${department}` +
    `&Branch=${branch}` +
    `&Location=${location}` +
    `&Organization=${organization}` +
    `&Status=${status}` +

    `&IsActive=${isActive}` +
    `&CreatedDate=${createdDate}` +
    `&UpdatedDate=${updatedDate}` +

    `&Sort=${sortParam}`;

  return this.http.get(url, {
    responseType: 'blob',
  });
}


    fetchdatacardByUserContext(): Observable<ApiResponse<IDatacard[]>> {
      return this.http.get<ApiResponse<IDatacard[]>>(
        API_DATACARD_URL + '/by-user-context'
      );
    }

    exportDatacardTemplate(): Observable<Blob> {
        // GET request with responseType set to 'blob' to handle binary data
        return this.http.get(`${API_DATACARD_URL}/export-datacard-inventory-template`, { responseType: 'blob' });
    }

    async addDatacard(inventory: DataCardDto): Promise<ApiResponse<DataCardDto>> {
        return await firstValueFrom(
            this.http.post<ApiResponse<DataCardDto>>(`${API_DATACARD_URL}/create-update`, inventory)
        );
    }
    
    fetchdatacardById(id: number): Observable<ApiResponse<ViewDatacardInventoryView>> {
        return this.http.get<ApiResponse<ViewDatacardInventoryView>>(API_DATACARD_URL + '/asset-by-id/' + id);
    }

    fetchActivateServiceProvider(): Observable<ApiResponse<IServcieProvider[]>> {
        return this.http.get<ApiResponse<IServcieProvider[]>>(API_DATACARD_URL + '/active-service-providers');
    }

    fetchActivateConnectionType(): Observable<ApiResponse<IConnectionType[]>> {
        return this.http.get<ApiResponse<IConnectionType[]>>(API_DATACARD_URL + '/active-connection-types');
    }

    triggerDatacardImport(requestNumber: string, updateSapAdminCode: boolean): Observable<ApiResponse<any>> {
    const encodedRequestNumber = encodeURIComponent(requestNumber);
    const encodedUpdateFlag = encodeURIComponent(String(updateSapAdminCode));      
    const url = `${API_DATACARD_URL}/import-datacard-inventory?requestNumber=${encodedRequestNumber}&updateSapAdminCode=${encodedUpdateFlag}`;
    return this.http.get<ApiResponse<any>>(url);
    }

      async validateAndDumpDatacardInventoryFile(file: File): Promise<ApiResponse<any>> {
    
        try {
          const formData = new FormData();
          formData.append('file', file);
    
          return await firstValueFrom(
            this.http.post<ApiResponse<any>>(`${API_DATACARD_URL}/validate-and-dump-asset-inventory`, formData)
          );
        } catch (error) {
          console.error('File upload failed:', error);
          throw new Error('Failed to upload inventory file. Please try again.');
        }
      }
}