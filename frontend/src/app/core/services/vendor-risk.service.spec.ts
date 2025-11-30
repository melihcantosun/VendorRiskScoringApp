import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { environment } from '../../../environments/environment';
import { AppResult } from '../models/app-result.model';
import { AssessVendorRiskResponse } from '../models/risk-assessment.model';
import { VendorListItemResponse } from '../models/vendor.model';
import { VendorRiskService } from './vendor-risk.service';

describe('VendorRiskService', () => {
  let service: VendorRiskService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [VendorRiskService]
    });

    service = TestBed.inject(VendorRiskService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should GET vendors', () => {
    const payload: AppResult<VendorListItemResponse[]> = {
      success: true,
      errorCode: null,
      errorMessage: null,
      value: [
        {
          id: 1,
          name: 'Acme',
          financialHealth: 80,
          slaUptime: 99,
          majorIncidentsLast12M: 1,
          securityCerts: ['ISO27001'],
          contractValid: true,
          privacyPolicyValid: true,
          pentestReportValid: false
        }
      ]
    };

    service.getVendors().subscribe(res => {
      expect(res.value?.length).toBe(1);
      expect(res.value?.[0].name).toBe('Acme');
    });

    const req = httpMock.expectOne(`${environment.apiUrl}/api/vendors`);
    expect(req.request.method).toBe('GET');
    req.flush(payload);
  });

  it('should POST assess risk', () => {
    const vendorId = 42;
    const payload: AppResult<AssessVendorRiskResponse> = {
      success: true,
      errorCode: null,
      errorMessage: null,
      value: {
        vendorId,
        score: 0.72,
        level: 'High',
        dimensions: [],
        similarityReasons: []
      }
    };

    service.assessRisk(vendorId).subscribe(res => {
      expect(res.value?.vendorId).toBe(vendorId);
      expect(res.value?.score).toBeCloseTo(0.72);
    });

    const req = httpMock.expectOne(`${environment.apiUrl}/api/vendors/${vendorId}/risk/assess`);
    expect(req.request.method).toBe('POST');
    req.flush(payload);
  });
});
