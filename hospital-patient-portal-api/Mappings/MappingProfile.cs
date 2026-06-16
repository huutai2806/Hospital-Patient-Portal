using AutoMapper;
using HospitalPatientPortal.Api.DTOs.Appointments;
using HospitalPatientPortal.Api.DTOs.Doctors;
using HospitalPatientPortal.Api.DTOs.LabResults;
using HospitalPatientPortal.Api.DTOs.MedicalRecords;
using HospitalPatientPortal.Api.DTOs.Patients;
using HospitalPatientPortal.Api.DTOs.Prescriptions;
using HospitalPatientPortal.Api.Entities;

namespace HospitalPatientPortal.Api.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Appointment, AppointmentDto>()
            .ForMember(dest => dest.PatientName,
                opt => opt.MapFrom(src => src.Patient.User.FullName))
            .ForMember(dest => dest.DoctorName,
                opt => opt.MapFrom(src => src.Doctor.FullName))
            .ForMember(dest => dest.DoctorSpecialty,
                opt => opt.MapFrom(src => src.Doctor.Specialty));

        CreateMap<Doctor, DoctorDto>();

        CreateMap<AppointmentHistory, AppointmentHistoryDto>()
            .ForMember(dest => dest.PerformedByName,
                opt => opt.MapFrom(src => src.PerformedByUser.FullName));

        CreateMap<Patient, PatientProfileDto>()
            .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.User.FullName))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.User.Email));

        CreateMap<MedicalRecord, MedicalRecordResponseDto>()
            .ForMember(dest => dest.PatientName,
                opt => opt.MapFrom(src => src.Patient.User.FullName))
            .ForMember(dest => dest.DoctorName,
                opt => opt.MapFrom(src => src.Doctor.FullName))
            .ForMember(dest => dest.DoctorSpecialty,
                opt => opt.MapFrom(src => src.Doctor.Specialty));

        CreateMap<Prescription, PrescriptionResponseDto>();
        CreateMap<LabResult, LabResultResponseDto>();
    }
}
