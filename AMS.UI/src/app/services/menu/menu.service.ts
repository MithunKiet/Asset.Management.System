import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { firstValueFrom, Observable } from "rxjs";
import { ApiResponse } from "src/app/models/api-response.model";
import { environment } from "src/environments/environment";
import { MenuItem, RollMenuMappingDto } from "src/app/models/dto/menu/sideNavBar/sideBarMenu";
import { MenuMapping, RoleMenuMappingDto, RollSubMenuMapping } from "src/app/models/dto/menu/menuMapping/menuMapping";

const API_Menu_URL = `${environment.apiBaseUrls.v1}Menu`;

@Injectable({
  providedIn: 'root'
})

export class MenuService {

  constructor(private http: HttpClient) { }

  getAuthorizedMenus(): Observable<ApiResponse<MenuItem[]>> {
    return this.http.get<ApiResponse<MenuItem[]>>(API_Menu_URL + '/authorized-menus');
  }


  fetchRoleMenuMappings(organizationId: number, departmentId: number, roleId: number): Observable<ApiResponse<MenuMapping[]>> {
    const url = `${API_Menu_URL}/get-menus-by-role/organizationId/${organizationId}/departmentId/${departmentId}/roleId/${roleId}`;
    return this.http.get<ApiResponse<MenuMapping[]>>(url);
  }

  // saveRoleMenuMappings(mappings: (MenuMapping | RoleMenuMappingDto)[]) {
  //   return this.http.post<any>(`${API_Menu_URL}/manage-menu-access-mappings`, mappings);
  // }
 async saveRoleMenuMappings(mappings: RoleMenuMappingDto[]): Promise<ApiResponse<any>> {
    return await firstValueFrom(
      this.http.post<ApiResponse<any>>(`${API_Menu_URL}/manage-menu-access-mappings`, mappings)
    );
  }
}






