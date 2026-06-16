import { Component, inject, OnInit, signal, computed } from '@angular/core';
import { MatTableModule } from '@angular/material/table';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../services/auth.service';
import { AppointmentService } from '../../services/appointment.service';
import { PaymentService } from '../../services/payment.service';
import { NotificationService } from '../../shared/notification.service';
import { Appointment } from '../../models/appointment.model';
import { APPOINTMENT_STATUSES } from '../../models/appointment.model';
import { AppointmentDetailDialogComponent } from './appointment-detail-dialog.component';
import { AppointmentHistoryDialogComponent } from './appointment-history-dialog.component';

@Component({
  selector: 'app-appointment-list',
  standalone: true,
  imports: [
    MatTableModule,
    MatPaginatorModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatIconModule,
    MatDialogModule,
    DatePipe,
    FormsModule
  ],
  templateUrl: './appointment-list.component.html',
  styleUrl: './appointment-list.component.scss'
})
export class AppointmentListComponent implements OnInit {
  protected readonly auth = inject(AuthService);
  private readonly appointmentService = inject(AppointmentService);
  private readonly paymentService = inject(PaymentService);
  private readonly notification = inject(NotificationService);
  private readonly dialog = inject(MatDialog);

  allAppointments = signal<Appointment[]>([]);
  searchTerm = signal('');
  statusFilter = signal('All');
  pageIndex = signal(0);
  pageSize = signal(5);

  statuses = ['All', ...APPOINTMENT_STATUSES];

  displayedColumns = computed(() => {
    const cols = ['doctorName', 'appointmentDate', 'status'];
    if (this.auth.isPatient()) {
      return [...cols, 'payment', 'actions'];
    }
    if (this.auth.isAdmin()) {
      return ['patientName', ...cols, 'actions'];
    }
    return [...cols, 'actions'];
  });

  filteredAppointments = computed(() => {
    let data = this.allAppointments();
    const search = this.searchTerm().toLowerCase();
    const status = this.statusFilter();

    if (search) {
      data = data.filter(a =>
        a.doctorName.toLowerCase().includes(search) ||
        a.patientName.toLowerCase().includes(search) ||
        a.status.toLowerCase().includes(search)
      );
    }

    if (status !== 'All') {
      data = data.filter(a => a.status === status);
    }

    return data;
  });

  pagedAppointments = computed(() => {
    const start = this.pageIndex() * this.pageSize();
    return this.filteredAppointments().slice(start, start + this.pageSize());
  });

  ngOnInit(): void {
    this.loadAppointments();
  }

  loadAppointments(): void {
    this.appointmentService.getAll().subscribe(res => {
      if (res.success && res.data) {
        this.allAppointments.set(res.data);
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

  onStatusFilter(value: string): void {
    this.statusFilter.set(value);
    this.pageIndex.set(0);
  }

  viewDetails(appointment: Appointment): void {
    this.dialog.open(AppointmentDetailDialogComponent, {
      width: '480px',
      data: appointment
    });
  }

  viewHistory(appointment: Appointment): void {
    this.dialog.open(AppointmentHistoryDialogComponent, {
      width: '520px',
      data: appointment
    });
  }

  approve(id: number): void {
    this.appointmentService.approve(id).subscribe(res => {
      if (res.success) {
        this.notification.success('Appointment approved');
        this.loadAppointments();
      }
    });
  }

  reject(id: number): void {
    this.appointmentService.reject(id).subscribe(res => {
      if (res.success) {
        this.notification.success('Appointment rejected');
        this.loadAppointments();
      }
    });
  }

  cancel(id: number): void {
    this.appointmentService.cancel(id).subscribe(res => {
      if (res.success) {
        this.notification.success('Appointment cancelled');
        this.loadAppointments();
      }
    });
  }

  payWithVNPay(appointmentId: number): void {
    this.paymentService.createVNPay(appointmentId).subscribe(res => {
      if (res.success && res.data?.paymentUrl) {
        window.location.href = res.data.paymentUrl;
      }
    });
  }

  canPay(row: Appointment): boolean {
    return row.status === 'Approved' && row.paymentStatus !== 'Paid';
  }
}
