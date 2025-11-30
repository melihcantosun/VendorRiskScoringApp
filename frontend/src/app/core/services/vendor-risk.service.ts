import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AppResult } from '../models/app-result.model';
import { AssessVendorRiskResponse } from '../models/risk-assessment.model';
import { RiskHistoryItemResponse } from '../models/risk-history.model';
import { CreateVendorRequest, VendorDto, VendorListItemResponse } from '../models/vendor.model';

@Injectable({
  providedIn: 'root'
})
export class VendorRiskService {
  private readonly baseUrl = `${environment.apiUrl}/api/vendors`;

  constructor(private readonly http: HttpClient) {}

  getVendors(): Observable<AppResult<VendorListItemResponse[]>> {
    return this.http.get<AppResult<VendorListItemResponse[]>>(this.baseUrl);
  }

  getVendorById(id: number): Observable<AppResult<VendorDto>> {
    return this.http.get<AppResult<VendorDto>>(`${this.baseUrl}/${id}`);
  }

  createVendor(payload: CreateVendorRequest): Observable<AppResult<number>> {
    return this.http.post<AppResult<number>>(this.baseUrl, payload);
  }

  assessRisk(vendorId: number): Observable<AppResult<AssessVendorRiskResponse>> {
    return this.http.post<AppResult<AssessVendorRiskResponse>>(
      `${this.baseUrl}/${vendorId}/risk/assess`,
      null
    );
  }

  getRisk(vendorId: number): Observable<AppResult<AssessVendorRiskResponse>> {
    return this.http.get<AppResult<AssessVendorRiskResponse>>(
      `${this.baseUrl}/${vendorId}/risk`
    );
  }

  getRiskHistory(vendorId: number): Observable<AppResult<RiskHistoryItemResponse[]>> {
    return this.http.get<AppResult<RiskHistoryItemResponse[]>>(
      `${this.baseUrl}/${vendorId}/risk-history`
    );
  }
}
