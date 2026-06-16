import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { AuthService } from '../services/auth.service';
import { NotificationService } from '../shared/notification.service';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const notification = inject(NotificationService);
  const auth = inject(AuthService);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      const isAuthRequest = req.url.includes('/auth/login') || req.url.includes('/auth/register');

      if (!isAuthRequest) {
        if (error.status === 401 && auth.isLoggedIn()) {
          notification.error('Session expired. Please login again.');
          auth.logout();
          return throwError(() => error);
        }

        const message =
          error.error?.message ?? 'An error occurred. Please try again.';
        notification.error(message);
      }

      return throwError(() => error);
    })
  );
};
