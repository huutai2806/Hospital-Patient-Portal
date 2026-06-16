import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTableModule } from '@angular/material/table';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { DatePipe } from '@angular/common';
import { AuthService } from '../../services/auth.service';
import { LabResultService } from '../../services/lab-result.service';
import { MedicalRecordService } from '../../services/medical-record.service';
import { NotificationService } from '../../shared/notification.service';
import { LabResult } from '../../models/lab-result.model';
import { MedicalRecord } from '../../models/medical-record.model';

@Component({
  selector: 'app-lab-result-management',
  standalone: true,
  imports: [
    RouterLink,
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatTableModule,
    MatDatepickerModule,
    MatNativeDateModule,
    DatePipe
  ],
  templateUrl: './lab-result-management.component.html',
  styleUrl: './lab-result-management.component.scss'
})
export class LabResultManagementComponent implements OnInit {
  protected readonly auth = inject(AuthService);
  private readonly fb = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly medicalRecordService = inject(MedicalRecordService);
  private readonly labResultService = inject(LabResultService);
  private readonly notification = inject(NotificationService);

  record = signal<MedicalRecord | null>(null);
  labResults = signal<LabResult[]>([]);
  loading = signal(false);
  medicalRecordId = signal(0);
  displayedColumns = ['testName', 'result', 'referenceRange', 'testDate', 'actions'];

  form = this.fb.nonNullable.group({
    testName: ['', [Validators.required, Validators.maxLength(200)]],
    result: ['', [Validators.required, Validators.maxLength(500)]],
    referenceRange: ['', [Validators.required, Validators.maxLength(200)]],
    testDate: [new Date(), Validators.required]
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
        this.labResults.set(res.data.labResults);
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

    this.labResultService.create({
      medicalRecordId: this.medicalRecordId(),
      testName: value.testName,
      result: value.result,
      referenceRange: value.referenceRange,
      testDate: value.testDate.toISOString()
    }).subscribe({
      next: res => {
        this.loading.set(false);
        if (res.success) {
          this.notification.success('Lab result added');
          this.form.patchValue({ testDate: new Date() });
          this.form.controls.testName.reset();
          this.form.controls.result.reset();
          this.form.controls.referenceRange.reset();
          this.loadData(this.medicalRecordId());
        }
      },
      error: () => this.loading.set(false)
    });
  }

  deleteLabResult(id: number): void {
    if (!confirm('Delete this lab result?')) return;

    this.labResultService.delete(id).subscribe(res => {
      if (res.success) {
        this.notification.success('Lab result deleted');
        this.loadData(this.medicalRecordId());
      }
    });
  }
}
