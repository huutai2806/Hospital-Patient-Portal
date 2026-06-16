import { Component, inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { DatePipe } from '@angular/common';
import { Appointment } from '../../models/appointment.model';

@Component({
  selector: 'app-appointment-detail-dialog',
  standalone: true,
  imports: [MatDialogModule, MatButtonModule, DatePipe],
  template: `
    <h2 mat-dialog-title>Appointment Details</h2>
    <mat-dialog-content>
      <p><strong>Patient:</strong> {{ data.patientName }}</p>
      <p><strong>Doctor:</strong> {{ data.doctorName }} ({{ data.doctorSpecialty }})</p>
      <p><strong>Date:</strong> {{ data.appointmentDate | date: 'full' }}</p>
      <p><strong>Status:</strong> {{ data.status }}</p>
      <p><strong>Note:</strong> {{ data.note || '—' }}</p>
      <p><strong>Created:</strong> {{ data.createdAt | date: 'medium' }}</p>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button mat-dialog-close>Close</button>
    </mat-dialog-actions>
  `
})
export class AppointmentDetailDialogComponent {
  readonly data = inject<Appointment>(MAT_DIALOG_DATA);
  readonly dialogRef = inject(MatDialogRef<AppointmentDetailDialogComponent>);
}
