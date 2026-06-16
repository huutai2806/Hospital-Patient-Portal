namespace HospitalPatientPortal.Api.Entities;

public class Patient
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? BloodGroup { get; set; }
    public string? Allergies { get; set; }
    public string? ChronicDiseases { get; set; }

    public User User { get; set; } = null!;
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<MedicalRecord> MedicalRecords { get; set; } = new List<MedicalRecord>();
}
