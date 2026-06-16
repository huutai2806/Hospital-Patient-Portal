export interface AppointmentHistory {
  id: number;
  appointmentId: number;
  performedByName: string;
  action: string;
  oldStatus?: string;
  newStatus?: string;
  note?: string;
  createdAt: string;
}
