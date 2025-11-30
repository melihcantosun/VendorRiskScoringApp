export interface VendorDto {
  id: number;
  name: string;
  financialHealth: number;
  slaUptime: number;
  majorIncidentsLast12M: number;
  securityCerts: string[];
  contractValid: boolean;
  privacyPolicyValid: boolean;
  pentestReportValid: boolean;
}

export type VendorListItemResponse = VendorDto;

export interface CreateVendorRequest {
  name: string;
  financialHealth: number;
  slaUptime: number;
  majorIncidentsLast12M: number;
  securityCerts: string[];
  contractValid: boolean;
  privacyPolicyValid: boolean;
  pentestReportValid: boolean;
}
