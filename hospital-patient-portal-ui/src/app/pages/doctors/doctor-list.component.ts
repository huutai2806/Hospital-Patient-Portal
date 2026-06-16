import { Component, inject, OnInit, signal } from '@angular/core';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatChipsModule } from '@angular/material/chips';
import { DatePipe } from '@angular/common';
import { DoctorService } from '../../services/doctor.service';
import { NotificationService } from '../../shared/notification.service';
import { Doctor } from '../../models/doctor.model';
import { DoctorFormDialogComponent } from './doctor-form-dialog.component';

@Component({
  selector: 'app-doctor-list',
  standalone: true,
  imports: [
    MatTableModule,
    MatButtonModule,
    MatIconModule,
    MatDialogModule,
    MatChipsModule,
    DatePipe
  ],
  templateUrl: './doctor-list.component.html',
  styleUrl: './doctor-list.component.scss'
})
export class DoctorListComponent implements OnInit {
  private readonly doctorService = inject(DoctorService);
  private readonly notification = inject(NotificationService);
  private readonly dialog = inject(MatDialog);

  doctors = signal<Doctor[]>([]);
  displayedColumns = ['fullName', 'specialty', 'phone', 'isActive', 'createdAt', 'actions'];

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.doctorService.getAll(false).subscribe(res => {
      if (res.success && res.data) {
        this.doctors.set(res.data);
      }
    });
  }

  openCreate(): void {
    const ref = this.dialog.open(DoctorFormDialogComponent, { width: '420px' });
    ref.afterClosed().subscribe(value => {
      if (!value) return;
      this.doctorService.create({
        fullName: value.fullName,
        specialty: value.specialty,
        phone: value.phone || undefined
      }).subscribe(res => {
        if (res.success) {
          this.notification.success('Doctor added');
          this.load();
        }
      });
    });
  }

  openEdit(doctor: Doctor): void {
    const ref = this.dialog.open(DoctorFormDialogComponent, {
      width: '420px',
      data: { doctor }
    });
    ref.afterClosed().subscribe(value => {
      if (!value) return;
      this.doctorService.update(doctor.id, {
        fullName: value.fullName,
        specialty: value.specialty,
        phone: value.phone || undefined,
        isActive: value.isActive
      }).subscribe(res => {
        if (res.success) {
          this.notification.success('Doctor updated');
          this.load();
        }
      });
    });
  }

  deactivate(doctor: Doctor): void {
    if (!confirm(`Deactivate ${doctor.fullName}?`)) return;
    this.doctorService.deactivate(doctor.id).subscribe(res => {
      if (res.success) {
        this.notification.success('Doctor deactivated');
        this.load();
      }
    });
  }
}
