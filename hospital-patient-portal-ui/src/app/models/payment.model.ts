export interface Payment {
  id: number;
  appointmentId: number;
  amount: number;
  status: string;
  provider: string;
  transactionRef: string;
  paymentUrl?: string;
  createdAt: string;
  paidAt?: string;
}
