import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import { Payment } from '../models/payment.model';

@Injectable({ providedIn: 'root' })
export class PaymentService {
  private readonly apiUrl = `${environment.apiUrl}/payments`;

  constructor(private readonly http: HttpClient) {}

  createVNPay(appointmentId: number) {
    return this.http.post<ApiResponse<Payment>>(`${this.apiUrl}/vnpay/create`, { appointmentId });
  }

  getByAppointment(appointmentId: number) {
    return this.http.get<ApiResponse<Payment>>(`${this.apiUrl}/appointment/${appointmentId}`);
  }
}
