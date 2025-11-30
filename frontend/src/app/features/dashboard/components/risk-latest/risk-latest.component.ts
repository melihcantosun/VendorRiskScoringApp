import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { MatListModule } from '@angular/material/list';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { AssessVendorRiskResponse } from '../../../../core/models/risk-assessment.model';

@Component({
  selector: 'app-risk-latest',
  standalone: true,
  imports: [
    CommonModule,
    MatButtonModule,
    MatCardModule,
    MatChipsModule,
    MatListModule,
    MatProgressSpinnerModule
  ],
  templateUrl: './risk-latest.component.html',
  styleUrls: ['./risk-latest.component.scss']
})
export class RiskLatestComponent {
  @Input() risk: AssessVendorRiskResponse | null = null;
  @Input() calculating = false;
  @Output() calculate = new EventEmitter<void>();

  onCalculate(): void {
    this.calculate.emit();
  }
}
