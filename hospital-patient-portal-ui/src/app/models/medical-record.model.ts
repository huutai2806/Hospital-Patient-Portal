import { LabResult } from './lab-result.model';
import { Prescription } from './prescription.model';

export interface MedicalRecord {
  id: number;
  patientId: number;
  patientName: string;
  doctorId: number;
  doctorName: string;
  doctorSpecialty: string;
  diseaseName: string;
  symptoms: string;
  diagnosis: string;
  treatmentPlan: string;
  notes?: string;
  createdAt: string;
  updatedAt: string;
  prescriptions: Prescription[];
  labResults: LabResult[];
}

export interface CreateMedicalRecordRequest {
  patientId: number;
  doctorId?: number;
  diseaseName: string;
  symptoms: string;
  diagnosis: string;
  treatmentPlan: string;
  notes?: string;
}

export interface UpdateMedicalRecordRequest {
  diseaseName?: string;
  symptoms?: string;
  diagnosis?: string;
  treatmentPlan?: string;
  notes?: string;
}
