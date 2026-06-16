import { ROLES } from './constants';

export interface NavItem {
  label: string;
  route: string;
  icon: string;
  roles?: string[];
}

export const MAIN_NAV_ITEMS: NavItem[] = [
  { label: 'Dashboard', route: '/dashboard', icon: 'dashboard' },
  { label: 'Appointments', route: '/appointments', icon: 'event' },
  { label: 'Medical Records', route: '/medical-records', icon: 'folder_shared' },
  { label: 'Doctors', route: '/doctors', icon: 'medical_services', roles: [ROLES.Admin] },
  { label: 'New Appointment', route: '/appointments/create', icon: 'add_circle', roles: [ROLES.Patient] },
  { label: 'My Health', route: '/patient-detail', icon: 'health_and_safety', roles: [ROLES.Patient] },
  { label: 'Profile', route: '/profile', icon: 'person', roles: [ROLES.Patient] },
  { label: 'New Medical Record', route: '/medical-records/create', icon: 'note_add', roles: [ROLES.Admin, ROLES.Doctor] }
];
