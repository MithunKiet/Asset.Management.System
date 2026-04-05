import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiResponse } from 'src/app/models/api-response.model';
import { AssetAge } from 'src/app/models/dto/masterData/asset-age.dto';
import { AssetStatus, ConditionMaster } from 'src/app/models/dto/masterData/condition-master.dto';
import { CriteriaJustification } from 'src/app/models/dto/masterData/criteria-justification.dto';
import { StockCategory } from 'src/app/models/dto/masterData/stock-category.dto';
import { environment } from 'src/environments/environment';

const API_MASTER_DATA_URL = `${environment.apiBaseUrls.v1}masterdata`;

@Injectable({
  providedIn: 'root'
})
export class MasterDataService {

  constructor(private http: HttpClient) { }

  fetchAssetAges(): Observable<ApiResponse<AssetAge[]>> {
    return this.http.get<ApiResponse<AssetAge[]>>(`${API_MASTER_DATA_URL}/asset-age`);
  }

  fetchCriteriaJustifications(): Observable<ApiResponse<CriteriaJustification[]>> {
    return this.http.get<ApiResponse<CriteriaJustification[]>>(`${API_MASTER_DATA_URL}/justification-criteria`);
  }

  fetchStockCategories(): Observable<ApiResponse<StockCategory[]>> {
    return this.http.get<ApiResponse<StockCategory[]>>(`${API_MASTER_DATA_URL}/stock-category`);
  }
  fetchConditionMaster(): Observable<ApiResponse<ConditionMaster[]>> {
    return this.http.get<ApiResponse<ConditionMaster[]>>(`${API_MASTER_DATA_URL}/condition`);
  }
  fetchAssetStatus(): Observable<ApiResponse<AssetStatus[]>> {
    return this.http.get<ApiResponse<AssetStatus[]>>(`${API_MASTER_DATA_URL}/asset-status`);
  }

}
