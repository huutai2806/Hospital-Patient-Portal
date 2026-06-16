import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import { AppointmentHistory } from '../models/appointment-history.model';
import {
  Appointment,
  CreateAppointmentRequest,
  UpdateAppointmentRequest
} from '../models/appointment.model';

@Injectable({ providedIn: 'root' })
export class AppointmentService {
  private readonly apiUrl = `${environment.apiUrl}/appointments`;

  constructor(private readonly http: HttpClient) {}

  getAll() {
    return this.http.get<ApiResponse<Appointment[]>>(this.apiUrl);
  }

  getById(id: number) {
    return this.http.get<ApiResponse<Appointment>>(`${this.apiUrl}/${id}`);
  }

  getHistory(id: number) {
    return this.http.get<ApiResponse<AppointmentHistory[]>>(`${this.apiUrl}/${id}/history`);
  }

  create(request: CreateAppointmentRequest) {
    return this.http.post<ApiResponse<Appointment>>(this.apiUrl, request);
  }

  update(id: number, request: UpdateAppointmentRequest) {
    return this.http.put<ApiResponse<Appointment>>(`${this.apiUrl}/${id}`, request);
  }

  delete(id: number) {
    return this.http.delete<ApiResponse<unknown>>(`${this.apiUrl}/${id}`);
  }

  approve(id: number) {
    return this.update(id, { status: 'Approved' });
  }

  reject(id: number) {
    return this.update(id, { status: 'Rejected' });
  }

  cancel(id: number) {
    return this.update(id, { status: 'Cancelled' });
  }
}
