import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTableModule } from '@angular/material/table';
import { AuthService } from '../../services/auth.service';
import { MedicalRecordService } from '../../services/medical-record.service';
import { PrescriptionService } from '../../services/prescription.service';
import { NotificationService } from '../../shared/notification.service';
import { MedicalRecord } from '../../models/medical-record.model';
import { Prescription } from '../../models/prescription.model';

@Component({
  selector: 'app-prescription-management',
  standalone: true,
  imports: [
    RouterLink,
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatTableModule
  ],
  templateUrl: './prescription-management.component.html',
  styleUrl: './prescription-management.component.scss'
})
export class PrescriptionManagementComponent implements OnInit {
  protected readonly auth = inject(AuthService);
  private readonly fb = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly medicalRecordService = inject(MedicalRecordService);
  private readonly prescriptionService = inject(PrescriptionService);
  private readonly notification = inject(NotificationService);

  record = signal<MedicalRecord | null>(null);
  prescriptions = signal<Prescription[]>([]);
  loading = signal(false);
  medicalRecordId = signal(0);
  displayedColumns = ['medicineName', 'dosage', 'frequency', 'duration', 'instructions', 'actions'];

  form = this.fb.nonNullable.group({
    medicineName: ['', [Validators.required, Validators.maxLength(200)]],
    dosage: ['', [Validators.required, Validators.maxLength(100)]],
    frequency: ['', [Validators.required, Validators.maxLength(100)]],
    duration: ['', [Validators.required, Validators.maxLength(100)]],
    instructions: ['']
  });

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.medicalRecordId.set(id);
    this.loadData(id);
  }

  loadData(id: number): void {
    this.medicalRecordService.getById(id).subscribe(res => {
      if (res.success && res.data) {
        this.record.set(res.data);
        this.prescriptions.set(res.data.prescriptions);
      }
    });
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    this.loading.set(true);

    this.prescriptionService.create({
      medicalRecordId: this.medicalRecordId(),
      medicineName: value.medicineName,
      dosage: value.dosage,
      frequency: value.frequency,
      duration: value.duration,
      instructions: value.instructions || undefined
    }).subscribe({
      next: res => {
        this.loading.set(false);
        if (res.success) {
          this.notification.success('Prescription added');
          this.form.reset();
          this.loadData(this.medicalRecordId());
        }
      },
      error: () => this.loading.set(false)
    });
  }

  deletePrescription(id: number): void {
    if (!confirm('Delete this prescription?')) return;

    this.prescriptionService.delete(id).subscribe(res => {
      if (res.success) {
        this.notification.success('Prescription deleted');
        this.loadData(this.medicalRecordId());
      }
    });
  }
}
