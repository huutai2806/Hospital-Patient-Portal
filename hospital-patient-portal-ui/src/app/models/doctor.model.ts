export interface Doctor {
  id: number;
  fullName: string;
  specialty: string;
  phone?: string;
  isActive: boolean;
  createdAt: string;
}

export interface CreateDoctorRequest {
  fullName: string;
  specialty: string;
  phone?: string;
}

export interface UpdateDoctorRequest extends CreateDoctorRequest {
  isActive: boolean;
}
