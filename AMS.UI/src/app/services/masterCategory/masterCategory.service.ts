import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { ApiResponse } from "src/app/models/api-response.model";
import { MasterCategory } from "src/app/models/dto/masterCategories/masterCategories";
import { MasterCategoryRequestDto } from "src/app/models/dto/masterCategories/MasterCategoryRequestDto";
import { environment } from "src/environments/environment";

const API_MasterCategory_URL = `${environment.apiBaseUrls.v1}asset`;


@Injectable({
providedIn: 'root'
})

 export class MasterCategoryService {
  
   constructor(private http: HttpClient) {
   }

   fetchMasterCategorys(): Observable<ApiResponse<MasterCategory[]>> {
     return this.http.get<ApiResponse<MasterCategory[]>>(API_MasterCategory_URL + '/assets-category-master')
   }
 }


