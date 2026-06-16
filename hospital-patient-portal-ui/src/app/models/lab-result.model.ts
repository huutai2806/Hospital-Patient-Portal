export interface LabResult {
  id: number;
  medicalRecordId: number;
  testName: string;
  result: string;
  referenceRange: string;
  testDate: string;
  reportFileName?: string;
  reportFileUrl?: string;
}

export interface CreateLabResultRequest {
  medicalRecordId: number;
  testName: string;
  result: string;
  referenceRange: string;
  testDate: string;
}
