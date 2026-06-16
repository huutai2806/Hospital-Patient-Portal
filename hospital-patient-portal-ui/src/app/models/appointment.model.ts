export interface Appointment {
  id: number;
  patientId: number;
  patientName: string;
  doctorId: number;
  doctorName: string;
  doctorSpecialty: string;
  appointmentDate: string;
  status: string;
  note?: string;
  consultationFee: number;
  paymentStatus: string;
  createdAt: string;
}

export interface CreateAppointmentRequest {
  doctorId: number;
  appointmentDate: string;
  note?: string;
}

export interface UpdateAppointmentRequest {
  doctorId?: number;
  appointmentDate?: string;
  note?: string;
  status?: string;
}

export const APPOINTMENT_STATUSES = ['Pending', 'Approved', 'Rejected', 'Cancelled'] as const;
