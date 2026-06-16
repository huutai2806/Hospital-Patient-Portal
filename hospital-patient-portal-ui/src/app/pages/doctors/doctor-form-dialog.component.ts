import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { Doctor } from '../../models/doctor.model';

export interface DoctorFormDialogData {
  doctor?: Doctor;
}

@Component({
  selector: 'app-doctor-form-dialog',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatSlideToggleModule
  ],
  template: `
    <h2 mat-dialog-title>{{ data.doctor ? 'Edit Doctor' : 'Add Doctor' }}</h2>
    <mat-dialog-content>
      <form [formGroup]="form" class="form">
        <mat-form-field appearance="outline" class="full-width">
          <mat-label>Full Name</mat-label>
          <input matInput formControlName="fullName" />
        </mat-form-field>
        <mat-form-field appearance="outline" class="full-width">
          <mat-label>Specialty</mat-label>
          <input matInput formControlName="specialty" />
        </mat-form-field>
        <mat-form-field appearance="outline" class="full-width">
          <mat-label>Phone</mat-label>
          <input matInput formControlName="phone" />
        </mat-form-field>
        @if (data.doctor) {
          <mat-slide-toggle formControlName="isActive">Active</mat-slide-toggle>
        }
      </form>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button mat-dialog-close>Cancel</button>
      <button mat-flat-button color="primary" [disabled]="form.invalid" (click)="submit()">
        Save
      </button>
    </mat-dialog-actions>
  `,
  styles: `
    .form { display: flex; flex-direction: column; gap: 0.25rem; min-width: 320px; }
    .full-width { width: 100%; }
  `
})
export class DoctorFormDialogComponent {
  readonly data = inject<DoctorFormDialogData>(MAT_DIALOG_DATA);
  private readonly dialogRef = inject(MatDialogRef<DoctorFormDialogComponent>);
  private readonly fb = inject(FormBuilder);

  readonly result = signal<ReturnType<typeof this.form.getRawValue> | null>(null);

  form = this.fb.nonNullable.group({
    fullName: [this.data.doctor?.fullName ?? '', [Validators.required, Validators.maxLength(100)]],
    specialty: [this.data.doctor?.specialty ?? '', [Validators.required, Validators.maxLength(100)]],
    phone: [this.data.doctor?.phone ?? ''],
    isActive: [this.data.doctor?.isActive ?? true]
  });

  submit(): void {
    if (this.form.invalid) return;
    this.dialogRef.close(this.form.getRawValue());
  }
}
