export interface PatientSummary {
  id: number;
  fullName: string;
  email: string;
}

export interface PatientProfile {
  id: number;
  fullName: string;
  email: string;
  dateOfBirth: string;
  gender: string;
  phone: string;
  address: string;
  bloodGroup?: string;
  allergies?: string;
  chronicDiseases?: string;
}

export interface UpdatePatientProfile {
  fullName: string;
  dateOfBirth: string;
  gender: string;
  phone: string;
  address: string;
  bloodGroup?: string;
  allergies?: string;
  chronicDiseases?: string;
}
