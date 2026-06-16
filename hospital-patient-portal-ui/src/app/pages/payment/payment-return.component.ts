import { Component, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { HttpClient } from '@angular/common/http';

import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';

import { environment } from '../../../environments/environment';
import { ApiResponse } from '../../models/api-response.model';
import { Payment } from '../../models/payment.model';

@Component({
  selector: 'app-payment-return',
  standalone: true,
  imports: [
    RouterLink,
    MatCardModule,
    MatButtonModule,
    MatIconModule
  ],
  template: `
    <mat-card class="return-card hpp-card">

      @if (loading()) {
        <p>Processing VNPay payment...</p>
      }

      @else if (success()) {
        <mat-icon class="success">check_circle</mat-icon>
        <h1>Payment Successful</h1>
        <p>Your appointment payment has been confirmed via VNPay.</p>
      }

      @else {
        <mat-icon class="failed">error</mat-icon>
        <h1>Payment Failed</h1>
        <p>{{ message() }}</p>
      }

      <a
        mat-flat-button
        color="primary"
        routerLink="/appointments">
        Back to Appointments
      </a>

    </mat-card>
  `,
  styles: [`
    .return-card {
      max-width: 480px;
      margin: 4rem auto;
      padding: 2rem;
      text-align: center;
      display: grid;
      gap: 1rem;
      justify-items: center;
    }

    .success {
      color: #2e7d32;
      font-size: 3rem;
      width: 3rem;
      height: 3rem;
    }

    .failed {
      color: #c62828;
      font-size: 3rem;
      width: 3rem;
      height: 3rem;
    }
  `]
})
export class PaymentReturnComponent implements OnInit {

  private readonly route = inject(ActivatedRoute);
  private readonly http = inject(HttpClient);

  loading = signal(true);
  success = signal(false);
  message = signal('Payment could not be completed.');

  ngOnInit(): void {

    // Lấy toàn bộ query string VNPay
    const params = this.route.snapshot.queryParams;

    // Chuyển thành query string
    const query = new URLSearchParams(
      Object.entries(params).reduce(
        (acc, [key, value]) => {
          acc[key] = String(value);
          return acc;
        },
        {} as Record<string, string>
      )
    ).toString();

    this.http
      .get<ApiResponse<Payment>>(
        `${environment.apiUrl}/payments/vnpay/return?${query}`
      )
      .subscribe({
        next: (res) => {

          this.loading.set(false);

          const paymentStatus =
            (res.data as any)?.status ??
            (res.data as any)?.paymentStatus;

          if (
            res.success &&
            paymentStatus === 'Paid'
          ) {
            this.success.set(true);
          } else {
            this.success.set(false);
            this.message.set(
              res.message ?? 'Payment was not successful.'
            );
          }
        },

        error: (error) => {

          console.error(error);

          this.loading.set(false);
          this.success.set(false);
          this.message.set(
            'Unable to verify payment with server.'
          );
        }
      });
  }
}