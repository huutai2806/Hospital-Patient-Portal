import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import {
  CreateMedicalRecordRequest,
  MedicalRecord,
  UpdateMedicalRecordRequest
} from '../models/medical-record.model';

@Injectable({ providedIn: 'root' })
export class MedicalRecordService {
  private readonly apiUrl = `${environment.apiUrl}/medicalrecords`;

  constructor(private readonly http: HttpClient) {}

  getAll() {
    return this.http.get<ApiResponse<MedicalRecord[]>>(this.apiUrl);
  }

  getById(id: number) {
    return this.http.get<ApiResponse<MedicalRecord>>(`${this.apiUrl}/${id}`);
  }

  getByPatientId(patientId: number) {
    return this.http.get<ApiResponse<MedicalRecord[]>>(`${this.apiUrl}/patient/${patientId}`);
  }

  create(request: CreateMedicalRecordRequest) {
    return this.http.post<ApiResponse<MedicalRecord>>(this.apiUrl, request);
  }

  update(id: number, request: UpdateMedicalRecordRequest) {
    return this.http.put<ApiResponse<MedicalRecord>>(`${this.apiUrl}/${id}`, request);
  }

  delete(id: number) {
    return this.http.delete<ApiResponse<unknown>>(`${this.apiUrl}/${id}`);
  }
}
