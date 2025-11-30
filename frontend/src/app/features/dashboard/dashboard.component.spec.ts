import { ComponentFixture, TestBed } from '@angular/core/testing';
import { NoopAnimationsModule } from '@angular/platform-browser/animations';
import { of } from 'rxjs';
import { vi } from 'vitest';
import { RiskHistoryComponent } from './components/risk-history/risk-history.component';
import { DashboardComponent } from './containers/dashboard.component';
import { VendorRiskService } from '../../core/services/vendor-risk.service';
import { AssessVendorRiskResponse } from '../../core/models/risk-assessment.model';
import { RiskHistoryItemResponse } from '../../core/models/risk-history.model';
import { VendorDto, VendorListItemResponse } from '../../core/models/vendor.model';
import { AppResult } from '../../core/models/app-result.model';
import { By } from '@angular/platform-browser';

class VendorRiskServiceStub {
  vendors: VendorListItemResponse[] = [
    {
      id: 1,
      name: 'Acme',
      financialHealth: 80,
      slaUptime: 99,
      majorIncidentsLast12M: 0,
      securityCerts: ['ISO27001'],
      contractValid: true,
      privacyPolicyValid: true,
      pentestReportValid: true
    }
  ];

  vendorDetail: VendorDto = {
    ...this.vendors[0]
  };

  risk: AssessVendorRiskResponse = {
    vendorId: 1,
    score: 0.8,
    level: 'High',
    dimensions: [],
    similarityReasons: []
  };

  history: RiskHistoryItemResponse[] = [];

  getVendors = vi.fn().mockImplementation(() =>
    of({
      success: true,
      errorCode: null,
      errorMessage: null,
      value: this.vendors
    } as AppResult<VendorListItemResponse[]>)
  );

  getVendorById = vi.fn().mockImplementation(() =>
    of({
      success: true,
      errorCode: null,
      errorMessage: null,
      value: this.vendorDetail
    } as AppResult<VendorDto>)
  );

  getRisk = vi.fn().mockImplementation(() =>
    of({
      success: true,
      errorCode: null,
      errorMessage: null,
      value: this.risk
    } as AppResult<AssessVendorRiskResponse>)
  );

  assessRisk = vi.fn().mockImplementation(() =>
    of({
      success: true,
      errorCode: null,
      errorMessage: null,
      value: this.risk
    } as AppResult<AssessVendorRiskResponse>)
  );

  getRiskHistory = vi.fn().mockImplementation(() =>
    of({
      success: true,
      errorCode: null,
      errorMessage: null,
      value: this.history
    } as AppResult<RiskHistoryItemResponse[]>)
  );
}

describe('DashboardComponent', () => {
  let fixture: ComponentFixture<DashboardComponent>;
  let component: DashboardComponent;
  let service: VendorRiskServiceStub;

  beforeEach(async () => {
    service = new VendorRiskServiceStub();

    await TestBed.configureTestingModule({
      imports: [DashboardComponent, NoopAnimationsModule],
      providers: [{ provide: VendorRiskService, useValue: service }]
    }).compileComponents();
  });

  it('loads vendors and selects the first vendor', () => {
    fixture = TestBed.createComponent(DashboardComponent);
    component = fixture.componentInstance;

    fixture.detectChanges();

    expect(service.getVendors).toHaveBeenCalled();
    expect(component.vendors.length).toBe(1);
    expect(component.selectedVendorId).toBe(1);
    expect(component.selectedVendor?.name).toBe('Acme');
  });

  it('shows empty chart state when history is empty', () => {
    service.history = [];
    fixture = TestBed.createComponent(DashboardComponent);
    fixture.detectChanges();

    const historyCmp = fixture.debugElement.query(
      By.directive(RiskHistoryComponent)
    ).componentInstance as RiskHistoryComponent;

    expect(historyCmp.chartData.datasets.length).toBe(0);
  });

  it('renders chart data when history is present', () => {
    service.history = [
      {
        assessmentId: 10,
        score: 0.44,
        level: 'Medium',
        calculatedAt: new Date().toISOString(),
        dimensions: [],
        globalReasons: []
      }
    ];

    fixture = TestBed.createComponent(DashboardComponent);
    fixture.detectChanges();

    const historyCmp = fixture.debugElement.query(
      By.directive(RiskHistoryComponent)
    ).componentInstance as RiskHistoryComponent;

    expect(historyCmp.chartData.datasets[0].data.length).toBe(1);
  });
});
