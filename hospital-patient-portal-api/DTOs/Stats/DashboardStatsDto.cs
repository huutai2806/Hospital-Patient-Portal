namespace HospitalPatientPortal.Api.DTOs.Stats;

public class DashboardStatsDto
{
    public int TotalAppointments { get; set; }
    public int TotalPatients { get; set; }
    public int TotalDoctors { get; set; }
    public int ActiveDiseases { get; set; }
    public int MedicalRecordsCount { get; set; }
    public int CurrentPrescriptions { get; set; }
    public int TodaysAppointments { get; set; }
    public int MedicalRecordsCreated { get; set; }
    public int PendingCases { get; set; }
    public int UpcomingAppointments { get; set; }
    public int ActiveTreatments { get; set; }
    public int LabReportsCount { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal MonthlyRevenue { get; set; }
    public List<StatusCountDto> StatusCounts { get; set; } = new();
    public List<MonthlyStatDto> MonthlyTrend { get; set; } = new();
    public List<DiseaseStatDto> DiseaseStatistics { get; set; } = new();
    public List<RecentActivityDto> RecentActivities { get; set; } = new();
}

public class DiseaseStatDto
{
    public string DiseaseName { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class RecentActivityDto
{
    public string Type { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class StatusCountDto
{
    public string Status { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class MonthlyStatDto
{
    public string Month { get; set; } = string.Empty;
    public int Total { get; set; }
    public int Approved { get; set; }
    public int Pending { get; set; }
}
