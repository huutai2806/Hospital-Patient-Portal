import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatSelectModule } from '@angular/material/select';
import { AuthService } from '../../services/auth.service';
import { DoctorService } from '../../services/doctor.service';
import { MedicalRecordService } from '../../services/medical-record.service';
import { PatientService } from '../../services/patient.service';
import { NotificationService } from '../../shared/notification.service';
import { Doctor } from '../../models/doctor.model';
import { PatientSummary } from '../../models/patient.model';

@Component({
  selector: 'app-medical-record-create',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatSelectModule
  ],
  templateUrl: './medical-record-create.component.html',
  styleUrl: './medical-record-create.component.scss'
})
export class MedicalRecordCreateComponent implements OnInit {
  protected readonly auth = inject(AuthService);
  private readonly fb = inject(FormBuilder);
  private readonly medicalRecordService = inject(MedicalRecordService);
  private readonly patientService = inject(PatientService);
  private readonly doctorService = inject(DoctorService);
  private readonly router = inject(Router);
  private readonly notification = inject(NotificationService);

  loading = signal(false);
  patients = signal<PatientSummary[]>([]);
  doctors = signal<Doctor[]>([]);

  form = this.fb.nonNullable.group({
    patientId: [null as number | null, Validators.required],
    doctorId: [null as number | null],
    diseaseName: ['', [Validators.required, Validators.maxLength(200)]],
    symptoms: ['', [Validators.required, Validators.maxLength(1000)]],
    diagnosis: ['', [Validators.required, Validators.maxLength(1000)]],
    treatmentPlan: ['', [Validators.required, Validators.maxLength(1000)]],
    notes: ['']
  });

  ngOnInit(): void {
    if (this.auth.isAdmin()) {
      this.patientService.getAll().subscribe(res => {
        if (res.success && res.data) {
          this.patients.set(res.data);
        }
      });

      this.doctorService.getAll(true).subscribe(res => {
        if (res.success && res.data) {
          this.doctors.set(res.data);
          this.form.controls.doctorId.setValidators(Validators.required);
        }
      });
    }
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    if (value.patientId === null) return;

    this.loading.set(true);
    this.medicalRecordService.create({
      patientId: value.patientId,
      doctorId: value.doctorId ?? undefined,
      diseaseName: value.diseaseName,
      symptoms: value.symptoms,
      diagnosis: value.diagnosis,
      treatmentPlan: value.treatmentPlan,
      notes: value.notes || undefined
    }).subscribe({
      next: res => {
        this.loading.set(false);
        if (res.success && res.data) {
          this.notification.success('Medical record created successfully!');
          this.router.navigate(['/medical-records', res.data.id]);
        }
      },
      error: () => this.loading.set(false)
    });
  }
}
