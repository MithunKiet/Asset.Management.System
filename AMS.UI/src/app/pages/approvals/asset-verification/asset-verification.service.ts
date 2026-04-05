import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { firstValueFrom, Observable } from 'rxjs';
import { environment } from 'src/environments/environment';
import { ApiEnvelope, VerificationAsset, VerificationDashboard, VerificationCycle } from './asset-verification.models';

const ASSET_VERIFICATION_API_URL = `${environment.apiBaseUrls.v1}asset-verification`;

@Injectable({
  providedIn: 'root'
})
export class AssetVerificationService {
  constructor(private http: HttpClient) { }

  triggerCycle(payload: {
    cycleMonth: string;
    openDate?: string;
    verificationWindowDays?: number;
    remarks?: string;
  }): Promise<ApiEnvelope<VerificationCycle>> {
    return firstValueFrom(this.http.post<ApiEnvelope<VerificationCycle>>(`${ASSET_VERIFICATION_API_URL}/cycles/trigger`, payload));
  }

  getAssets(verificationCycleId: number, pageIndex: number = 1, pageSize: number = 100, status?: string): Observable<any> {
    let params = new HttpParams()
      .set('verificationCycleId', verificationCycleId)
      .set('pageIndex', pageIndex)
      .set('pageSize', pageSize);

    if (status) {
      params = params.set('status', status);
    }

    return this.http.get<VerificationAsset[]>(`${ASSET_VERIFICATION_API_URL}/assets`, { params, observe: 'response' });
  }

  submitVerification(payload: {
    verificationCycleId: number;
    items: Array<{
      assetInventoryId: number;
      verificationStatus: number;
      remarks?: string;
      damageImagePath?: string;
    }>;
  }): Promise<ApiEnvelope<any>> {
    return firstValueFrom(this.http.post<ApiEnvelope<any>>(`${ASSET_VERIFICATION_API_URL}/submit`, payload));
  }

  reviewVerification(payload: {
    verificationCycleId: number;
    isApproved: boolean;
    comments?: string;
    assetInventoryIds: number[];
  }): Promise<ApiEnvelope<any>> {
    return firstValueFrom(this.http.post<ApiEnvelope<any>>(`${ASSET_VERIFICATION_API_URL}/review`, payload));
  }

  finalizeVerification(payload: {
    verificationCycleId: number;
    isApproved: boolean;
    comments?: string;
  }): Promise<ApiEnvelope<any>> {
    return firstValueFrom(this.http.post<ApiEnvelope<any>>(`${ASSET_VERIFICATION_API_URL}/finalize`, payload));
  }

  getDashboard(verificationCycleId: number): Promise<ApiEnvelope<VerificationDashboard>> {
    const params = new HttpParams().set('verificationCycleId', verificationCycleId);
    return firstValueFrom(this.http.get<ApiEnvelope<VerificationDashboard>>(`${ASSET_VERIFICATION_API_URL}/dashboard`, { params }));
  }

  sendReminders(verificationCycleId?: number): Promise<ApiEnvelope<number>> {
    return firstValueFrom(this.http.post<ApiEnvelope<number>>(`${ASSET_VERIFICATION_API_URL}/reminders/send`, {
      verificationCycleId
    }));
  }

  uploadDamageImage(assetInventoryId: number, file: File): Promise<{ assetInventoryId: number; filePath: string }> {
    const formData = new FormData();
    formData.append('image', file);
    return firstValueFrom(this.http.post<{ assetInventoryId: number; filePath: string }>(
      `${ASSET_VERIFICATION_API_URL}/assets/${assetInventoryId}/damage-image`,
      formData
    ));
  }
}
