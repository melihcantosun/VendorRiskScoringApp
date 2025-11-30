import { CommonModule } from '@angular/common';
import { Component, Input, OnChanges, SimpleChanges } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { ChartConfiguration } from 'chart.js';
import { BaseChartDirective } from 'ng2-charts';
import { RiskHistoryItemResponse } from '../../../../core/models/risk-history.model';

@Component({
  selector: 'app-risk-history',
  standalone: true,
  imports: [CommonModule, MatCardModule, BaseChartDirective],
  templateUrl: './risk-history.component.html',
  styleUrls: ['./risk-history.component.scss']
})
export class RiskHistoryComponent implements OnChanges {
  @Input() history: RiskHistoryItemResponse[] | null = null;

  chartData: ChartConfiguration<'line'>['data'] = { datasets: [], labels: [] };
  chartOptions: ChartConfiguration<'line'>['options'] = {
    responsive: true,
    plugins: {
      legend: { display: false }
    },
    scales: {
      y: { min: 0, max: 1 }
    }
  };

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['history']) {
      this.updateChart();
    }
  }

  private updateChart(): void {
    if (!this.history || !this.history.length) {
      this.chartData = { datasets: [], labels: [] };
      return;
    }

    const sorted = [...this.history].sort(
      (a, b) => new Date(a.calculatedAt).getTime() - new Date(b.calculatedAt).getTime()
    );

    this.chartData = {
      labels: sorted.map(item => new Date(item.calculatedAt).toLocaleDateString()),
      datasets: [
        {
          data: sorted.map(item => item.score),
          label: 'Risk Score',
          fill: false,
          tension: 0.3,
          borderColor: '#1e88e5',
          backgroundColor: '#1e88e5'
        }
      ]
    };
  }
}
