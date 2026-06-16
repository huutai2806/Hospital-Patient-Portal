import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MatTableModule } from '@angular/material/table';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../services/auth.service';
import { MedicalRecordService } from '../../services/medical-record.service';
import { NotificationService } from '../../shared/notification.service';
import { MedicalRecord } from '../../models/medical-record.model';

@Component({
  selector: 'app-medical-record-list',
  standalone: true,
  imports: [
    RouterLink,
    MatTableModule,
    MatPaginatorModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    DatePipe,
    FormsModule
  ],
  templateUrl: './medical-record-list.component.html',
  styleUrl: './medical-record-list.component.scss'
})
export class MedicalRecordListComponent implements OnInit {
  protected readonly auth = inject(AuthService);
  private readonly medicalRecordService = inject(MedicalRecordService);
  private readonly notification = inject(NotificationService);

  allRecords = signal<MedicalRecord[]>([]);
  searchTerm = signal('');
  pageIndex = signal(0);
  pageSize = signal(10);

  displayedColumns = computed(() => {
    const cols = ['diseaseName', 'doctorName', 'createdAt', 'actions'];
    if (this.auth.isAdmin() || this.auth.isDoctor()) {
      return ['patientName', ...cols];
    }
    return cols;
  });

  filteredRecords = computed(() => {
    const search = this.searchTerm().toLowerCase();
    if (!search) return this.allRecords();

    return this.allRecords().filter(r =>
      r.diseaseName.toLowerCase().includes(search) ||
      r.patientName.toLowerCase().includes(search) ||
      r.doctorName.toLowerCase().includes(search) ||
      r.diagnosis.toLowerCase().includes(search)
    );
  });

  pagedRecords = computed(() => {
    const start = this.pageIndex() * this.pageSize();
    return this.filteredRecords().slice(start, start + this.pageSize());
  });

  ngOnInit(): void {
    this.loadRecords();
  }

  loadRecords(): void {
    this.medicalRecordService.getAll().subscribe(res => {
      if (res.success && res.data) {
        this.allRecords.set(res.data);
      }
    });
  }

  onPage(event: PageEvent): void {
    this.pageIndex.set(event.pageIndex);
    this.pageSize.set(event.pageSize);
  }

  onSearch(value: string): void {
    this.searchTerm.set(value);
    this.pageIndex.set(0);
  }

  deleteRecord(id: number): void {
    if (!confirm('Delete this medical record?')) return;

    this.medicalRecordService.delete(id).subscribe(res => {
      if (res.success) {
        this.notification.success('Medical record deleted');
        this.loadRecords();
      }
    });
  }
}
