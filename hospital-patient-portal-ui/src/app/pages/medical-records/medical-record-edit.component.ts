import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MedicalRecordService } from '../../services/medical-record.service';
import { NotificationService } from '../../shared/notification.service';

@Component({
  selector: 'app-medical-record-edit',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule
  ],
  templateUrl: './medical-record-edit.component.html',
  styleUrl: './medical-record-edit.component.scss'
})
export class MedicalRecordEditComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  protected readonly router = inject(Router);
  private readonly medicalRecordService = inject(MedicalRecordService);
  private readonly notification = inject(NotificationService);

  loading = signal(false);
  recordId = signal(0);

  form = this.fb.nonNullable.group({
    diseaseName: ['', [Validators.required, Validators.maxLength(200)]],
    symptoms: ['', [Validators.required, Validators.maxLength(1000)]],
    diagnosis: ['', [Validators.required, Validators.maxLength(1000)]],
    treatmentPlan: ['', [Validators.required, Validators.maxLength(1000)]],
    notes: ['']
  });

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.recordId.set(id);

    this.medicalRecordService.getById(id).subscribe(res => {
      if (res.success && res.data) {
        this.form.patchValue({
          diseaseName: res.data.diseaseName,
          symptoms: res.data.symptoms,
          diagnosis: res.data.diagnosis,
          treatmentPlan: res.data.treatmentPlan,
          notes: res.data.notes ?? ''
        });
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

    this.medicalRecordService.update(this.recordId(), {
      diseaseName: value.diseaseName,
      symptoms: value.symptoms,
      diagnosis: value.diagnosis,
      treatmentPlan: value.treatmentPlan,
      notes: value.notes || undefined
    }).subscribe({
      next: res => {
        this.loading.set(false);
        if (res.success) {
          this.notification.success('Medical record updated successfully!');
          this.router.navigate(['/medical-records', this.recordId()]);
        }
      },
      error: () => this.loading.set(false)
    });
  }
}
