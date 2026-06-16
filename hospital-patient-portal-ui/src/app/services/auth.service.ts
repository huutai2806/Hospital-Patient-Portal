import { Injectable, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { tap } from 'rxjs';
import { environment } from '../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import { AuthResponse, AuthUser, LoginRequest, RegisterRequest } from '../models/auth.model';
import { STORAGE_KEYS } from '../core/constants';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly apiUrl = `${environment.apiUrl}/auth`;
  private readonly userState = signal<AuthUser | null>(this.loadUser());

  readonly currentUser = this.userState.asReadonly();
  readonly isLoggedIn = computed(() => !!this.userState());
  readonly userRole = computed(() => this.userState()?.role ?? '');
  readonly isAdmin = computed(() => this.userRole() === 'Admin');
  readonly isDoctor = computed(() => this.userRole() === 'Doctor');
  readonly isPatient = computed(() => this.userRole() === 'Patient');
  readonly canManageMedicalRecords = computed(() =>
    this.isAdmin() || this.isDoctor()
  );

  constructor(
    private readonly http: HttpClient,
    private readonly router: Router
  ) {}

  login(request: LoginRequest) {
    return this.http.post<ApiResponse<AuthResponse>>(`${this.apiUrl}/login`, request).pipe(
      tap(response => {
        if (response.success && response.data) {
          this.setUser(response.data);
        }
      })
    );
  }

  register(request: RegisterRequest) {
    return this.http.post<ApiResponse<AuthResponse>>(`${this.apiUrl}/register`, request).pipe(
      tap(response => {
        if (response.success && response.data) {
          this.setUser(response.data);
        }
      })
    );
  }

  logout(): void {
    localStorage.removeItem(STORAGE_KEYS.AuthUser);
    this.userState.set(null);
    this.router.navigate(['/login']);
  }

  getToken(): string | null {
    return this.userState()?.token ?? null;
  }

  private setUser(auth: AuthResponse): void {
    const user: AuthUser = { ...auth };
    localStorage.setItem(STORAGE_KEYS.AuthUser, JSON.stringify(user));
    this.userState.set(user);
  }

  private loadUser(): AuthUser | null {
    const raw = localStorage.getItem(STORAGE_KEYS.AuthUser);
    if (!raw) return null;
    try {
      return JSON.parse(raw) as AuthUser;
    } catch {
      return null;
    }
  }
}
