import { Routes } from '@angular/router';
import { authGuard } from './guards/auth.guard';
import { roleGuard } from './guards/role.guard';
import { ROLES } from './core/constants';

export const routes: Routes = [
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
  {
    path: 'login',
    loadComponent: () => import('./pages/login/login.component').then(m => m.LoginComponent)
  },
  {
    path: 'register',
    loadComponent: () => import('./pages/register/register.component').then(m => m.RegisterComponent)
  },
  {
    path: 'payment/return',
    loadComponent: () => import('./pages/payment/payment-return.component').then(m => m.PaymentReturnComponent)
  },
  {
    path: '',
    canActivate: [authGuard],
    loadComponent: () => import('./layouts/main-layout/main-layout.component').then(m => m.MainLayoutComponent),
    children: [
      {
        path: 'dashboard',
        loadComponent: () => import('./pages/dashboard/dashboard.component').then(m => m.DashboardComponent)
      },
      {
        path: 'appointments',
        loadComponent: () => import('./pages/appointments/appointment-list.component').then(m => m.AppointmentListComponent)
      },
      {
        path: 'doctors',
        canActivate: [roleGuard([ROLES.Admin])],
        loadComponent: () => import('./pages/doctors/doctor-list.component').then(m => m.DoctorListComponent)
      },
      {
        path: 'appointments/create',
        canActivate: [roleGuard([ROLES.Patient])],
        loadComponent: () => import('./pages/appointments/appointment-create.component').then(m => m.AppointmentCreateComponent)
      },
      {
        path: 'profile',
        canActivate: [roleGuard([ROLES.Patient])],
        loadComponent: () => import('./pages/profile/profile.component').then(m => m.ProfileComponent)
      },
      {
        path: 'medical-records',
        loadComponent: () => import('./pages/medical-records/medical-record-list.component').then(m => m.MedicalRecordListComponent)
      },
      {
        path: 'medical-records/create',
        canActivate: [roleGuard([ROLES.Admin, ROLES.Doctor])],
        loadComponent: () => import('./pages/medical-records/medical-record-create.component').then(m => m.MedicalRecordCreateComponent)
      },
      {
        path: 'medical-records/:id',
        loadComponent: () => import('./pages/medical-records/medical-record-detail.component').then(m => m.MedicalRecordDetailComponent)
      },
      {
        path: 'medical-records/:id/edit',
        canActivate: [roleGuard([ROLES.Admin, ROLES.Doctor])],
        loadComponent: () => import('./pages/medical-records/medical-record-edit.component').then(m => m.MedicalRecordEditComponent)
      },
      {
        path: 'medical-records/:id/prescriptions',
        loadComponent: () => import('./pages/medical-records/prescription-management.component').then(m => m.PrescriptionManagementComponent)
      },
      {
        path: 'medical-records/:id/lab-results',
        loadComponent: () => import('./pages/medical-records/lab-result-management.component').then(m => m.LabResultManagementComponent)
      },
      {
        path: 'patient-detail',
        canActivate: [roleGuard([ROLES.Patient])],
        loadComponent: () => import('./pages/patient-detail/patient-detail.component').then(m => m.PatientDetailComponent)
      },
      {
        path: 'patients/:id',
        canActivate: [roleGuard([ROLES.Admin, ROLES.Doctor])],
        loadComponent: () => import('./pages/patient-detail/patient-detail.component').then(m => m.PatientDetailComponent)
      }
    ]
  },
  { path: '**', redirectTo: 'dashboard' }
];
