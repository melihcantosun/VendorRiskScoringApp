import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { Subject, takeUntil } from 'rxjs';
import { VendorRiskService } from '../../../core/services/vendor-risk.service';
import { RiskHistoryItemResponse } from '../../../core/models/risk-history.model';
import { AssessVendorRiskResponse } from '../../../core/models/risk-assessment.model';
import { VendorDto, VendorListItemResponse } from '../../../core/models/vendor.model';
import { RiskHistoryComponent } from '../components/risk-history/risk-history.component';
import { RiskLatestComponent } from '../components/risk-latest/risk-latest.component';
import { VendorDetailsComponent } from '../components/vendor-details/vendor-details.component';
import { VendorListComponent } from '../components/vendor-list/vendor-list.component';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatProgressBarModule,
    VendorListComponent,
    VendorDetailsComponent,
    RiskLatestComponent,
    RiskHistoryComponent
  ],
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss']
})
export class DashboardComponent implements OnInit, OnDestroy {
  vendors: VendorListItemResponse[] = [];
  selectedVendorId: number | null = null;
  selectedVendor: VendorDto | null = null;
  latestRisk: AssessVendorRiskResponse | null = null;
  riskHistory: RiskHistoryItemResponse[] | null = null;
  loadingVendors = false;
  calculatingRisk = false;
  loadingRisk = false;
  loadingHistory = false;
  errorMessage: string | null = null;

  private readonly destroy$ = new Subject<void>();

  constructor(private readonly vendorRiskService: VendorRiskService) {}

  ngOnInit(): void {
    this.fetchVendors();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  onVendorSelected(vendorId: number): void {
    this.selectedVendorId = vendorId;
    this.fetchVendorDetails(vendorId);
    this.fetchRisk(vendorId);
    this.fetchRiskHistory(vendorId);
  }

  onAssessRisk(): void {
    if (!this.selectedVendorId) {
      return;
    }
    this.calculatingRisk = true;
    this.errorMessage = null;

    this.vendorRiskService.assessRisk(this.selectedVendorId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: res => {
          this.calculatingRisk = false;
          if (res.success && res.value) {
            this.latestRisk = res.value;
            this.fetchRiskHistory(this.selectedVendorId!);
          } else {
            this.errorMessage = res.errorMessage ?? 'Risk calculation failed.';
          }
        },
        error: () => {
          this.calculatingRisk = false;
          this.errorMessage = 'Risk calculation request failed.';
        }
      });
  }

  private fetchVendors(): void {
    this.loadingVendors = true;
    this.vendorRiskService.getVendors()
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: res => {
          this.loadingVendors = false;
          if (res.success && res.value) {
            this.vendors = res.value;
            if (this.vendors.length && !this.selectedVendorId) {
              this.onVendorSelected(this.vendors[0].id);
            }
          } else {
            this.errorMessage = res.errorMessage ?? 'Failed to load vendors.';
          }
        },
        error: () => {
          this.loadingVendors = false;
          this.errorMessage = 'Failed to load vendors.';
        }
      });
  }

  private fetchVendorDetails(vendorId: number): void {
    this.vendorRiskService.getVendorById(vendorId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: res => {
          if (res.success && res.value) {
            this.selectedVendor = res.value;
          } else {
            this.selectedVendor = null;
            this.errorMessage = res.errorMessage ?? 'Vendor not found.';
          }
        },
        error: () => {
          this.selectedVendor = null;
          this.errorMessage = 'Failed to load vendor details.';
        }
      });
  }

  private fetchRisk(vendorId: number): void {
    this.loadingRisk = true;
    this.vendorRiskService.getRisk(vendorId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: res => {
          this.loadingRisk = false;
          if (res.success && res.value) {
            this.latestRisk = res.value;
          } else {
            this.latestRisk = null;
          }
        },
        error: () => {
          this.loadingRisk = false;
          this.latestRisk = null;
        }
      });
  }

  private fetchRiskHistory(vendorId: number): void {
    this.loadingHistory = true;
    this.vendorRiskService.getRiskHistory(vendorId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: res => {
          this.loadingHistory = false;
          if (res.success && res.value) {
            this.riskHistory = res.value;
          } else {
            this.riskHistory = [];
          }
        },
        error: () => {
          this.loadingHistory = false;
          this.riskHistory = [];
        }
      });
  }
}
