import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatSelectModule } from '@angular/material/select';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { PatientService } from '../../services/patient.service';
import { NotificationService } from '../../shared/notification.service';

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatSelectModule,
    MatDatepickerModule,
    MatNativeDateModule
  ],
  templateUrl: './profile.component.html',
  styleUrl: './profile.component.scss'
})
export class ProfileComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly patientService = inject(PatientService);
  private readonly notification = inject(NotificationService);

  loading = signal(false);
  email = signal('');

  form = this.fb.nonNullable.group({
    fullName: ['', [Validators.required, Validators.maxLength(100)]],
    dateOfBirth: [new Date(), Validators.required],
    gender: ['Male', Validators.required],
    phone: [''],
    address: [''],
    bloodGroup: [''],
    allergies: [''],
    chronicDiseases: ['']
  });

  ngOnInit(): void {
    this.patientService.getProfile().subscribe(res => {
      if (res.success && res.data) {
        this.email.set(res.data.email);
        this.form.patchValue({
          fullName: res.data.fullName,
          dateOfBirth: new Date(res.data.dateOfBirth),
          gender: res.data.gender,
          phone: res.data.phone,
          address: res.data.address,
          bloodGroup: res.data.bloodGroup ?? '',
          allergies: res.data.allergies ?? '',
          chronicDiseases: res.data.chronicDiseases ?? ''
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

    this.patientService.updateProfile({
      ...value,
      dateOfBirth: value.dateOfBirth.toISOString()
    }).subscribe({
      next: res => {
        this.loading.set(false);
        if (res.success) {
          this.notification.success('Profile updated successfully!');
        }
      },
      error: () => this.loading.set(false)
    });
  }
}
