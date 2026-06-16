import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTableModule } from '@angular/material/table';
import { DatePipe } from '@angular/common';
import { AuthService } from '../../services/auth.service';
import { AppointmentService } from '../../services/appointment.service';
import { MedicalRecordService } from '../../services/medical-record.service';
import { PatientService } from '../../services/patient.service';
import { Appointment } from '../../models/appointment.model';
import { MedicalRecord } from '../../models/medical-record.model';
import { PatientProfile } from '../../models/patient.model';
@Component({
  selector: 'app-patient-detail',
  standalone: true,
  imports: [
    RouterLink,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatTableModule,
    DatePipe
  ],
  templateUrl: './patient-detail.component.html',
  styleUrl: './patient-detail.component.scss'
})
export class PatientDetailComponent implements OnInit {
  protected readonly auth = inject(AuthService);
  private readonly route = inject(ActivatedRoute);
  private readonly patientService = inject(PatientService);
  private readonly medicalRecordService = inject(MedicalRecordService);
  private readonly appointmentService = inject(AppointmentService);

  profile = signal<PatientProfile | null>(null);
  medicalRecords = signal<MedicalRecord[]>([]);
  appointments = signal<Appointment[]>([]);

  diagnosedDiseases = computed(() =>
    [...new Set(this.medicalRecords().map(r => r.diseaseName))]
  );

  allPrescriptions = computed(() =>
    this.medicalRecords().flatMap(r => r.prescriptions)
  );

  allLabResults = computed(() =>
    this.medicalRecords().flatMap(r => r.labResults)
      .sort((a, b) => new Date(b.testDate).getTime() - new Date(a.testDate).getTime())
  );

  recordColumns = ['diseaseName', 'doctorName', 'diagnosis', 'createdAt', 'actions'];
  appointmentColumns = ['doctorName', 'appointmentDate', 'status'];
  prescriptionColumns = ['medicineName', 'dosage', 'frequency', 'duration'];
  labColumns = ['testName', 'result', 'referenceRange', 'testDate'];

  ngOnInit(): void {
    if (this.auth.isPatient()) {
      this.loadPatientData();
      return;
    }

    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (id) {
      this.patientService.getById(id).subscribe(res => {
        if (res.success && res.data) {
          this.profile.set(res.data);
        }
      });
      this.medicalRecordService.getByPatientId(id).subscribe(res => {
        if (res.success && res.data) {
          this.medicalRecords.set(res.data);
        }
      });
      this.appointmentService.getAll().subscribe(res => {
        if (res.success && res.data) {
          this.appointments.set(res.data.filter(a => a.patientId === id));
        }
      });
    }
  }

  private loadPatientData(): void {
    this.patientService.getProfile().subscribe(res => {
      if (res.success && res.data) {
        this.profile.set(res.data);
        this.medicalRecordService.getByPatientId(res.data.id).subscribe(mr => {
          if (mr.success && mr.data) {
            this.medicalRecords.set(mr.data);
          }
        });
      }
    });

    this.appointmentService.getAll().subscribe(res => {
      if (res.success && res.data) {
        this.appointments.set(res.data);
      }
    });
  }
}
