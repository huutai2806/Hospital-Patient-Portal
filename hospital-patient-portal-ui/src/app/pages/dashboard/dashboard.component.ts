import { Component, inject, OnInit, signal, computed } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { DatePipe } from '@angular/common';
import { AuthService } from '../../services/auth.service';
import { AppointmentService } from '../../services/appointment.service';
import { StatsService } from '../../services/stats.service';
import { Appointment } from '../../models/appointment.model';
import { DashboardStats } from '../../models/stats.model';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [MatCardModule, MatIconModule, DatePipe],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss'
})
export class DashboardComponent implements OnInit {
  protected readonly auth = inject(AuthService);
  private readonly appointmentService = inject(AppointmentService);
  private readonly statsService = inject(StatsService);

  appointments = signal<Appointment[]>([]);
  stats = signal<DashboardStats | null>(null);

  maxStatusCount = computed(() => {
    const counts = this.stats()?.statusCounts.map(s => s.count) ?? [1];
    return Math.max(...counts, 1);
  });

  maxMonthlyTotal = computed(() => {
    const totals = this.stats()?.monthlyTrend.map(m => m.total) ?? [1];
    return Math.max(...totals, 1);
  });

  maxDiseaseCount = computed(() => {
    const counts = this.stats()?.diseaseStatistics.map(d => d.count) ?? [1];
    return Math.max(...counts, 1);
  });

  ngOnInit(): void {
    this.statsService.getDashboard().subscribe(res => {
      if (res.success && res.data) this.stats.set(res.data);
    });

    this.appointmentService.getAll().subscribe(res => {
      if (res.success && res.data) this.appointments.set(res.data);
    });
  }

  formatCurrency(value: number): string {
    return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(value);
  }

  statusBarHeight(count: number): string {
    return `${(count / this.maxStatusCount()) * 100}%`;
  }

  monthBarHeight(total: number): string {
    return `${(total / this.maxMonthlyTotal()) * 100}%`;
  }

  diseaseWidth(count: number): number {
    return (count / this.maxDiseaseCount()) * 100;
  }
}
