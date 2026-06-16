import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import { CreateLabResultRequest, LabResult } from '../models/lab-result.model';

@Injectable({ providedIn: 'root' })
export class LabResultService {
  private readonly apiUrl = `${environment.apiUrl}/labresults`;

  constructor(private readonly http: HttpClient) {}

  getByMedicalRecordId(medicalRecordId: number) {
    return this.http.get<ApiResponse<LabResult[]>>(
      `${this.apiUrl}/medicalrecord/${medicalRecordId}`
    );
  }

  create(request: CreateLabResultRequest) {
    return this.http.post<ApiResponse<LabResult>>(this.apiUrl, request);
  }

  uploadReport(id: number, file: File) {
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post<ApiResponse<LabResult>>(`${this.apiUrl}/${id}/upload`, formData);
  }

  downloadReport(id: number) {
    return this.http.get(`${this.apiUrl}/${id}/download`, { responseType: 'blob' });
  }

  delete(id: number) {
    return this.http.delete<ApiResponse<unknown>>(`${this.apiUrl}/${id}`);
  }
}
