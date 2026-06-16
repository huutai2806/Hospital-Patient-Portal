import { Component, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTableModule } from '@angular/material/table';
import { DatePipe } from '@angular/common';
import { AuthService } from '../../services/auth.service';
import { MedicalRecordService } from '../../services/medical-record.service';
import { MedicalRecord } from '../../models/medical-record.model';

@Component({
  selector: 'app-medical-record-detail',
  standalone: true,
  imports: [
    RouterLink,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatTableModule,
    DatePipe
  ],
  templateUrl: './medical-record-detail.component.html',
  styleUrl: './medical-record-detail.component.scss'
})
export class MedicalRecordDetailComponent implements OnInit {
  protected readonly auth = inject(AuthService);
  private readonly route = inject(ActivatedRoute);
  private readonly medicalRecordService = inject(MedicalRecordService);

  record = signal<MedicalRecord | null>(null);
  prescriptionColumns = ['medicineName', 'dosage', 'frequency', 'duration'];
  labColumns = ['testName', 'result', 'referenceRange', 'testDate'];

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.medicalRecordService.getById(id).subscribe(res => {
      if (res.success && res.data) {
        this.record.set(res.data);
      }
    });
  }
}
