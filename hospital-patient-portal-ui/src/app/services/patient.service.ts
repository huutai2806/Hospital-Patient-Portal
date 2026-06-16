import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import { PatientProfile, PatientSummary, UpdatePatientProfile } from '../models/patient.model';

@Injectable({ providedIn: 'root' })
export class PatientService {
  private readonly apiUrl = `${environment.apiUrl}/patients`;

  constructor(private readonly http: HttpClient) {}

  getAll() {
    return this.http.get<ApiResponse<PatientSummary[]>>(this.apiUrl);
  }

  getById(id: number) {
    return this.http.get<ApiResponse<PatientProfile>>(`${this.apiUrl}/${id}`);
  }

  getProfile() {
    return this.http.get<ApiResponse<PatientProfile>>(`${this.apiUrl}/profile`);
  }

  updateProfile(request: UpdatePatientProfile) {
    return this.http.put<ApiResponse<PatientProfile>>(`${this.apiUrl}/profile`, request);
  }
}
