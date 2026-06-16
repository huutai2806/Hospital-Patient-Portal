using HospitalPatientPortal.Api.DTOs.Stats;
using HospitalPatientPortal.Api.Helpers;
using HospitalPatientPortal.Api.Interfaces;

namespace HospitalPatientPortal.Api.Services;

public class StatsService : IStatsService
{
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IPatientRepository _patientRepository;
    private readonly IMedicalRecordRepository _medicalRecordRepository;
    private readonly IPrescriptionRepository _prescriptionRepository;
    private readonly ILabResultRepository _labResultRepository;
    private readonly IDoctorRepository _doctorRepository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly IAppointmentHistoryRepository _historyRepository;

    public StatsService(
        IAppointmentRepository appointmentRepository,
        IPatientRepository patientRepository,
        IMedicalRecordRepository medicalRecordRepository,
        IPrescriptionRepository prescriptionRepository,
        ILabResultRepository labResultRepository,
        IDoctorRepository doctorRepository,
        IPaymentRepository paymentRepository,
        IAppointmentHistoryRepository historyRepository)
    {
        _appointmentRepository = appointmentRepository;
        _patientRepository = patientRepository;
        _medicalRecordRepository = medicalRecordRepository;
        _prescriptionRepository = prescriptionRepository;
        _labResultRepository = labResultRepository;
        _doctorRepository = doctorRepository;
        _paymentRepository = paymentRepository;
        _historyRepository = historyRepository;
    }

    public async Task<DashboardStatsDto> GetDashboardStatsAsync(int userId, string role)
    {
        IEnumerable<Entities.Appointment> appointments;
        IEnumerable<Entities.MedicalRecord> medicalRecords;

        if (role == Roles.Admin)
        {
            appointments = await _appointmentRepository.GetAllAsync();
            medicalRecords = await _medicalRecordRepository.GetAllAsync();
        }
        else if (role == Roles.Doctor)
        {
            var doctor = await _doctorRepository.GetByUserIdAsync(userId)
                ?? throw new UnauthorizedAccessException("Doctor profile not found.");

            var allAppointments = await _appointmentRepository.GetAllAsync();
            appointments = allAppointments.Where(a => a.DoctorId == doctor.Id);
            medicalRecords = await _medicalRecordRepository.GetByDoctorIdAsync(doctor.Id);
        }
        else
        {
            var patient = await _patientRepository.GetByUserIdAsync(userId)
                ?? throw new UnauthorizedAccessException("Patient profile not found.");

            appointments = await _appointmentRepository.GetByPatientIdAsync(patient.Id);
            medicalRecords = await _medicalRecordRepository.GetByPatientIdAsync(patient.Id);
        }

        var appointmentList = appointments.ToList();
        var recordList = medicalRecords.ToList();
        var now = DateTime.UtcNow;
        var today = now.Date;

        var statusCounts = new[]
        {
            AppointmentStatuses.Pending,
            AppointmentStatuses.Approved,
            AppointmentStatuses.Rejected,
            AppointmentStatuses.Cancelled
        }.Select(status => new StatusCountDto
        {
            Status = status,
            Count = appointmentList.Count(a => a.Status == status)
        }).ToList();

        var monthlyTrend = Enumerable.Range(0, 6)
            .Select(i => now.AddMonths(-i))
            .OrderBy(d => d)
            .Select(d => new MonthlyStatDto
            {
                Month = d.ToString("MMM yyyy"),
                Total = appointmentList.Count(a => a.CreatedAt.Year == d.Year && a.CreatedAt.Month == d.Month),
                Approved = appointmentList.Count(a =>
                    a.CreatedAt.Year == d.Year && a.CreatedAt.Month == d.Month &&
                    a.Status == AppointmentStatuses.Approved),
                Pending = appointmentList.Count(a =>
                    a.CreatedAt.Year == d.Year && a.CreatedAt.Month == d.Month &&
                    a.Status == AppointmentStatuses.Pending)
            })
            .ToList();

        var patientEntity = role == Roles.Patient
            ? await _patientRepository.GetByUserIdAsync(userId)
            : null;

        var prescriptions = patientEntity is not null
            ? (await _prescriptionRepository.GetByPatientIdAsync(patientEntity.Id)).ToList()
            : new List<Entities.Prescription>();

        var labResults = patientEntity is not null
            ? (await _labResultRepository.GetByPatientIdAsync(patientEntity.Id)).ToList()
            : new List<Entities.LabResult>();

        var totalPatients = role == Roles.Admin
            ? (await _patientRepository.GetAllAsync()).Count()
            : role == Roles.Doctor
                ? appointmentList.Select(a => a.PatientId).Distinct().Count()
                : 0;

        var totalDoctors = role == Roles.Admin
            ? (await _doctorRepository.GetAllAsync(activeOnly: false)).Count()
            : 0;

        var paidPayments = (await _paymentRepository.GetPaidPaymentsAsync()).ToList();
        var totalRevenue = role == Roles.Admin ? paidPayments.Sum(p => p.Amount) : 0;
        var monthlyRevenue = role == Roles.Admin
            ? paidPayments.Where(p => p.PaidAt.HasValue &&
                p.PaidAt.Value.Year == now.Year && p.PaidAt.Value.Month == now.Month)
                .Sum(p => p.Amount)
            : 0;

        var diseaseStatistics = recordList
            .GroupBy(r => r.DiseaseName)
            .Select(g => new DiseaseStatDto { DiseaseName = g.Key, Count = g.Count() })
            .OrderByDescending(d => d.Count)
            .Take(6)
            .ToList();

        var recentActivities = await BuildRecentActivitiesAsync(appointmentList, recordList, role);

        return new DashboardStatsDto
        {
            TotalAppointments = appointmentList.Count,
            TotalPatients = totalPatients,
            TotalDoctors = totalDoctors,
            ActiveDiseases = recordList.Select(r => r.DiseaseName).Distinct().Count(),
            MedicalRecordsCount = recordList.Count,
            CurrentPrescriptions = prescriptions.Count,
            TodaysAppointments = appointmentList.Count(a => a.AppointmentDate.Date == today),
            MedicalRecordsCreated = recordList.Count,
            PendingCases = appointmentList.Count(a => a.Status == AppointmentStatuses.Pending),
            UpcomingAppointments = appointmentList.Count(a =>
                a.AppointmentDate >= now && a.Status == AppointmentStatuses.Approved),
            ActiveTreatments = recordList.Count,
            LabReportsCount = labResults.Count,
            TotalRevenue = totalRevenue,
            MonthlyRevenue = monthlyRevenue,
            StatusCounts = statusCounts,
            MonthlyTrend = monthlyTrend,
            DiseaseStatistics = diseaseStatistics,
            RecentActivities = recentActivities
        };
    }

    private async Task<List<RecentActivityDto>> BuildRecentActivitiesAsync(
        List<Entities.Appointment> appointments,
        List<Entities.MedicalRecord> records,
        string role)
    {
        var activities = new List<RecentActivityDto>();

        activities.AddRange(appointments
            .OrderByDescending(a => a.CreatedAt)
            .Take(5)
            .Select(a => new RecentActivityDto
            {
                Type = "Appointment",
                Title = $"Appointment with {a.Doctor.FullName}",
                Description = $"Status: {a.Status}",
                CreatedAt = a.CreatedAt
            }));

        activities.AddRange(records
            .OrderByDescending(r => r.CreatedAt)
            .Take(5)
            .Select(r => new RecentActivityDto
            {
                Type = "MedicalRecord",
                Title = r.DiseaseName,
                Description = $"Patient: {r.Patient.User.FullName}",
                CreatedAt = r.CreatedAt
            }));

        if (role == Roles.Admin)
        {
            var histories = await _historyRepository.GetRecentAsync(5);
            activities.AddRange(histories.Select(h => new RecentActivityDto
            {
                Type = "History",
                Title = h.Action,
                Description = h.Note ?? $"Appointment #{h.AppointmentId}",
                CreatedAt = h.CreatedAt
            }));
        }

        return activities
            .OrderByDescending(a => a.CreatedAt)
            .Take(8)
            .ToList();
    }
}
