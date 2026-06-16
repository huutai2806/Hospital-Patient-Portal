export interface DashboardStats {
  totalAppointments: number;
  totalPatients: number;
  totalDoctors: number;
  activeDiseases: number;
  medicalRecordsCount: number;
  currentPrescriptions: number;
  todaysAppointments: number;
  medicalRecordsCreated: number;
  pendingCases: number;
  upcomingAppointments: number;
  activeTreatments: number;
  labReportsCount: number;
  totalRevenue: number;
  monthlyRevenue: number;
  statusCounts: StatusCount[];
  monthlyTrend: MonthlyStat[];
  diseaseStatistics: DiseaseStat[];
  recentActivities: RecentActivity[];
}

export interface DiseaseStat {
  diseaseName: string;
  count: number;
}

export interface RecentActivity {
  type: string;
  title: string;
  description: string;
  createdAt: string;
}

export interface StatusCount {
  status: string;
  count: number;
}

export interface MonthlyStat {
  month: string;
  total: number;
  approved: number;
  pending: number;
}
