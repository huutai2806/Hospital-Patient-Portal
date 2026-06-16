import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import { CreatePrescriptionRequest, Prescription, UpdatePrescriptionRequest } from '../models/prescription.model';

@Injectable({ providedIn: 'root' })
export class PrescriptionService {
  private readonly apiUrl = `${environment.apiUrl}/prescriptions`;

  constructor(private readonly http: HttpClient) {}

  getByMedicalRecordId(medicalRecordId: number) {
    return this.http.get<ApiResponse<Prescription[]>>(
      `${this.apiUrl}/medicalrecord/${medicalRecordId}`
    );
  }

  create(request: CreatePrescriptionRequest) {
    return this.http.post<ApiResponse<Prescription>>(this.apiUrl, request);
  }

  update(id: number, request: UpdatePrescriptionRequest) {
    return this.http.put<ApiResponse<Prescription>>(`${this.apiUrl}/${id}`, request);
  }

  delete(id: number) {
    return this.http.delete<ApiResponse<unknown>>(`${this.apiUrl}/${id}`);
  }
}
