namespace HospitalPatientPortal.Api.Entities;

public class LabResult
{
    public int Id { get; set; }
    public int MedicalRecordId { get; set; }
    public string TestName { get; set; } = string.Empty;
    public string Result { get; set; } = string.Empty;
    public string ReferenceRange { get; set; } = string.Empty;
    public DateTime TestDate { get; set; }
    public string? ReportFileName { get; set; }

    public MedicalRecord MedicalRecord { get; set; } = null!;
}
