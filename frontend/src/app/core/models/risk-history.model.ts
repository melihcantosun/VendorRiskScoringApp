import { DimensionRiskDto } from './dimension-risk.model';

export interface RiskHistoryItemResponse {
  assessmentId: number;
  score: number;
  level: string;
  calculatedAt: string;
  dimensions: DimensionRiskDto[];
  globalReasons: string[];
}
