using HospitalPatientPortal.Api.DTOs.LabResults;
using HospitalPatientPortal.Api.DTOs.Prescriptions;

namespace HospitalPatientPortal.Api.DTOs.MedicalRecords;

public class MedicalRecordResponseDto
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public int DoctorId { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public string DoctorSpecialty { get; set; } = string.Empty;
    public string DiseaseName { get; set; } = string.Empty;
    public string Symptoms { get; set; } = string.Empty;
    public string Diagnosis { get; set; } = string.Empty;
    public string TreatmentPlan { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<PrescriptionResponseDto> Prescriptions { get; set; } = new();
    public List<LabResultResponseDto> LabResults { get; set; } = new();
}
