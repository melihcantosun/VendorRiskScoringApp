import { DimensionRiskDto } from './dimension-risk.model';

export interface AssessVendorRiskResponse {
  vendorId: number;
  score: number;
  level: string;
  dimensions: DimensionRiskDto[];
  similarityReasons: string[];
}
