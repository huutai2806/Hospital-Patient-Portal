import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import { CreateDoctorRequest, Doctor, UpdateDoctorRequest } from '../models/doctor.model';

@Injectable({ providedIn: 'root' })
export class DoctorService {
  private readonly apiUrl = `${environment.apiUrl}/doctors`;

  constructor(private readonly http: HttpClient) {}

  getAll(activeOnly = true) {
    return this.http.get<ApiResponse<Doctor[]>>(this.apiUrl, {
      params: { activeOnly: String(activeOnly) }
    });
  }

  getById(id: number) {
    return this.http.get<ApiResponse<Doctor>>(`${this.apiUrl}/${id}`);
  }

  create(request: CreateDoctorRequest) {
    return this.http.post<ApiResponse<Doctor>>(this.apiUrl, request);
  }

  update(id: number, request: UpdateDoctorRequest) {
    return this.http.put<ApiResponse<Doctor>>(`${this.apiUrl}/${id}`, request);
  }

  deactivate(id: number) {
    return this.http.delete<ApiResponse<unknown>>(`${this.apiUrl}/${id}`);
  }
}
