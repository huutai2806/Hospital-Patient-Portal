import { Component, inject, OnInit, signal } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { DatePipe } from '@angular/common';
import { AppointmentService } from '../../services/appointment.service';
import { AppointmentHistory } from '../../models/appointment-history.model';
import { Appointment } from '../../models/appointment.model';

@Component({
  selector: 'app-appointment-history-dialog',
  standalone: true,
  imports: [MatDialogModule, MatButtonModule, DatePipe],
  template: `
    <h2 mat-dialog-title>Activity History</h2>
    <mat-dialog-content>
      <p class="subtitle">{{ data.doctorName }} — {{ data.appointmentDate | date: 'medium' }}</p>
      @if (loading()) {
        <p>Loading...</p>
      } @else if (history().length === 0) {
        <p class="empty">No history recorded yet.</p>
      } @else {
        <ul class="timeline">
          @for (item of history(); track item.id) {
            <li>
              <div class="action">{{ item.action }}</div>
              <div class="meta">
                <span>{{ item.performedByName }}</span>
                <span>{{ item.createdAt | date: 'medium' }}</span>
              </div>
              @if (item.oldStatus || item.newStatus) {
                <div class="status-change">
                  {{ item.oldStatus || '—' }} → {{ item.newStatus || '—' }}
                </div>
              }
              @if (item.note) {
                <div class="note">{{ item.note }}</div>
              }
            </li>
          }
        </ul>
      }
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button mat-dialog-close>Close</button>
    </mat-dialog-actions>
  `,
  styles: `
    .subtitle { color: #607d8b; margin-top: 0; }
    .empty { color: #78909c; }
    .timeline { list-style: none; padding: 0; margin: 0; }
    li {
      padding: 0.75rem 0;
      border-bottom: 1px solid #e8eef5;
    }
    .action { font-weight: 600; color: #1565c0; }
    .meta {
      display: flex;
      justify-content: space-between;
      font-size: 0.85rem;
      color: #607d8b;
      margin-top: 0.25rem;
      gap: 1rem;
      flex-wrap: wrap;
    }
    .status-change { font-size: 0.9rem; margin-top: 0.25rem; }
    .note { font-size: 0.85rem; color: #455a64; margin-top: 0.25rem; }
  `
})
export class AppointmentHistoryDialogComponent implements OnInit {
  readonly data = inject<Appointment>(MAT_DIALOG_DATA);
  private readonly appointmentService = inject(AppointmentService);

  history = signal<AppointmentHistory[]>([]);
  loading = signal(true);

  ngOnInit(): void {
    this.appointmentService.getHistory(this.data.id).subscribe({
      next: res => {
        this.loading.set(false);
        if (res.success && res.data) {
          this.history.set(res.data);
        }
      },
      error: () => this.loading.set(false)
    });
  }
}
