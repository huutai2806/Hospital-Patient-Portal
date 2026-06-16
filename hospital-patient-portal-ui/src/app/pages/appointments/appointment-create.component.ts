import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatSelectModule } from '@angular/material/select';
import { AppointmentService } from '../../services/appointment.service';
import { DoctorService } from '../../services/doctor.service';
import { NotificationService } from '../../shared/notification.service';
import { Doctor } from '../../models/doctor.model';

@Component({
  selector: 'app-appointment-create',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatDatepickerModule,
    MatNativeDateModule,
    MatSelectModule
  ],
  templateUrl: './appointment-create.component.html',
  styleUrl: './appointment-create.component.scss'
})
export class AppointmentCreateComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly appointmentService = inject(AppointmentService);
  private readonly doctorService = inject(DoctorService);
  private readonly router = inject(Router);
  private readonly notification = inject(NotificationService);

  loading = signal(false);
  doctors = signal<Doctor[]>([]);

  form = this.fb.nonNullable.group({
    doctorId: [null as number | null, Validators.required],
    appointmentDate: [null as Date | null, Validators.required],
    note: ['']
  });

  ngOnInit(): void {
    this.doctorService.getAll(true).subscribe(res => {
      if (res.success && res.data) {
        this.doctors.set(res.data);
      }
    });
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    if (!value.appointmentDate || value.doctorId === null) return;

    this.loading.set(true);
    this.appointmentService.create({
      doctorId: value.doctorId,
      appointmentDate: value.appointmentDate.toISOString(),
      note: value.note || undefined
    }).subscribe({
      next: res => {
        this.loading.set(false);
        if (res.success) {
          this.notification.success('Appointment created successfully!');
          this.router.navigate(['/appointments']);
        }
      },
      error: () => this.loading.set(false)
    });
  }
}
