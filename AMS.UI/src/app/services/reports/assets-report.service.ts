import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';

const API_REPORTS_URL = `${environment.apiBaseUrls.v1}reports`;

@Injectable({
  providedIn: 'root'
})
export class AssetsReportService {

  constructor(private http: HttpClient) { }




  generateAssetInfoPdf(data: string): Observable<Blob> {
    // GET request with responseType set to 'blob' to handle binary data
    return this.http.get(`${API_REPORTS_URL}/${encodeURI(data)}/asset-info-pdf`, { responseType: 'blob' });
  }
}
