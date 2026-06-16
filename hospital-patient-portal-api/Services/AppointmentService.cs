using AutoMapper;
using HospitalPatientPortal.Api.DTOs.Appointments;
using HospitalPatientPortal.Api.Entities;
using HospitalPatientPortal.Api.Helpers;
using HospitalPatientPortal.Api.Interfaces;

namespace HospitalPatientPortal.Api.Services;

public class AppointmentService : IAppointmentService
{
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IPatientRepository _patientRepository;
    private readonly IDoctorRepository _doctorRepository;
    private readonly IAppointmentHistoryRepository _historyRepository;
    private readonly IMapper _mapper;

    public AppointmentService(
        IAppointmentRepository appointmentRepository,
        IPatientRepository patientRepository,
        IDoctorRepository doctorRepository,
        IAppointmentHistoryRepository historyRepository,
        IMapper mapper)
    {
        _appointmentRepository = appointmentRepository;
        _patientRepository = patientRepository;
        _doctorRepository = doctorRepository;
        _historyRepository = historyRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<AppointmentDto>> GetAllAsync(int userId, string role)
    {
        IEnumerable<Appointment> appointments;

        if (role == Roles.Admin)
            appointments = await _appointmentRepository.GetAllAsync();
        else if (role == Roles.Doctor)
        {
            var doctor = await _doctorRepository.GetByUserIdAsync(userId)
                ?? throw new UnauthorizedAccessException("Doctor profile not found.");
            var all = await _appointmentRepository.GetAllAsync();
            appointments = all.Where(a => a.DoctorId == doctor.Id);
        }
        else
        {
            var patient = await _patientRepository.GetByUserIdAsync(userId)
                ?? throw new UnauthorizedAccessException("Patient profile not found.");
            appointments = await _appointmentRepository.GetByPatientIdAsync(patient.Id);
        }

        return _mapper.Map<IEnumerable<AppointmentDto>>(appointments);
    }

    public async Task<AppointmentDto?> GetByIdAsync(int id, int userId, string role)
    {
        var appointment = await _appointmentRepository.GetByIdAsync(id);
        if (appointment is null) return null;

        if (!CanAccess(appointment, userId, role))
            throw new UnauthorizedAccessException("You are not allowed to view this appointment.");

        return _mapper.Map<AppointmentDto>(appointment);
    }

    public async Task<IEnumerable<AppointmentHistoryDto>> GetHistoryAsync(int appointmentId, int userId, string role)
    {
        var appointment = await _appointmentRepository.GetByIdAsync(appointmentId);
        if (appointment is null)
            throw new KeyNotFoundException("Appointment not found.");

        if (!CanAccess(appointment, userId, role))
            throw new UnauthorizedAccessException("You are not allowed to view this history.");

        var history = await _historyRepository.GetByAppointmentIdAsync(appointmentId);
        return _mapper.Map<IEnumerable<AppointmentHistoryDto>>(history);
    }

    public async Task<AppointmentDto> CreateAsync(CreateAppointmentDto dto, int userId)
    {
        var patient = await _patientRepository.GetByUserIdAsync(userId)
            ?? throw new UnauthorizedAccessException("Patient profile not found.");

        var doctor = await _doctorRepository.GetByIdAsync(dto.DoctorId);
        if (doctor is null || !doctor.IsActive)
            throw new InvalidOperationException("Selected doctor is not available.");

        if (dto.AppointmentDate <= DateTime.UtcNow)
            throw new InvalidOperationException("Appointment date must be in the future.");

        var appointment = new Appointment
        {
            PatientId = patient.Id,
            DoctorId = doctor.Id,
            AppointmentDate = dto.AppointmentDate,
            Status = AppointmentStatuses.Pending,
            Note = dto.Note,
            ConsultationFee = 200_000m,
            PaymentStatus = PaymentStatuses.Unpaid,
            CreatedAt = DateTime.UtcNow
        };

        await _appointmentRepository.AddAsync(appointment);

        await RecordHistoryAsync(
            appointment.Id,
            userId,
            AppointmentHistoryActions.Created,
            null,
            AppointmentStatuses.Pending,
            "Appointment created.");

        var created = await _appointmentRepository.GetByIdAsync(appointment.Id);
        return _mapper.Map<AppointmentDto>(created);
    }

    public async Task<AppointmentDto?> UpdateAsync(int id, UpdateAppointmentDto dto, int userId, string role)
    {
        var appointment = await _appointmentRepository.GetByIdAsync(id);
        if (appointment is null) return null;

        if (!CanAccess(appointment, userId, role))
            throw new UnauthorizedAccessException("You are not allowed to update this appointment.");

        var oldStatus = appointment.Status;
        string? action = null;

        if (role == Roles.Admin)
        {
            if (!string.IsNullOrWhiteSpace(dto.Status))
            {
                if (dto.Status is not (AppointmentStatuses.Approved or AppointmentStatuses.Rejected))
                    throw new InvalidOperationException("Admin can only set status to Approved or Rejected.");

                appointment.Status = dto.Status;
                action = dto.Status == AppointmentStatuses.Approved
                    ? AppointmentHistoryActions.Approved
                    : AppointmentHistoryActions.Rejected;
            }

            if (dto.DoctorId.HasValue)
            {
                var doctor = await _doctorRepository.GetByIdAsync(dto.DoctorId.Value);
                if (doctor is null || !doctor.IsActive)
                    throw new InvalidOperationException("Selected doctor is not available.");
                appointment.DoctorId = doctor.Id;
            }

            if (dto.AppointmentDate.HasValue)
                appointment.AppointmentDate = dto.AppointmentDate.Value;

            if (dto.Note is not null)
                appointment.Note = dto.Note;
        }
        else
        {
            if (appointment.Status is AppointmentStatuses.Cancelled or AppointmentStatuses.Rejected)
                throw new InvalidOperationException("Cannot update a cancelled or rejected appointment.");

            if (dto.DoctorId.HasValue)
            {
                var doctor = await _doctorRepository.GetByIdAsync(dto.DoctorId.Value);
                if (doctor is null || !doctor.IsActive)
                    throw new InvalidOperationException("Selected doctor is not available.");
                appointment.DoctorId = doctor.Id;
            }

            if (dto.AppointmentDate.HasValue)
            {
                if (dto.AppointmentDate.Value <= DateTime.UtcNow)
                    throw new InvalidOperationException("Appointment date must be in the future.");
                appointment.AppointmentDate = dto.AppointmentDate.Value;
            }

            if (dto.Note is not null)
                appointment.Note = dto.Note;

            if (dto.Status == AppointmentStatuses.Cancelled)
            {
                if (appointment.Status != AppointmentStatuses.Pending)
                    throw new InvalidOperationException("Only pending appointments can be cancelled.");

                appointment.Status = AppointmentStatuses.Cancelled;
                action = AppointmentHistoryActions.Cancelled;
            }
        }

        await _appointmentRepository.UpdateAsync(appointment);

        if (action is not null && oldStatus != appointment.Status)
        {
            await RecordHistoryAsync(
                appointment.Id,
                userId,
                action,
                oldStatus,
                appointment.Status,
                $"Status changed from {oldStatus} to {appointment.Status}.");
        }
        else if (action is null && (dto.DoctorId.HasValue || dto.AppointmentDate.HasValue || dto.Note is not null))
        {
            await RecordHistoryAsync(
                appointment.Id,
                userId,
                AppointmentHistoryActions.Updated,
                oldStatus,
                appointment.Status,
                "Appointment details updated.");
        }

        var updated = await _appointmentRepository.GetByIdAsync(id);
        return _mapper.Map<AppointmentDto>(updated);
    }

    public async Task<bool> DeleteAsync(int id, int userId, string role)
    {
        var appointment = await _appointmentRepository.GetByIdAsync(id);
        if (appointment is null) return false;

        if (!CanAccess(appointment, userId, role))
            throw new UnauthorizedAccessException("You are not allowed to delete this appointment.");

        if (role == Roles.Patient && appointment.Status != AppointmentStatuses.Pending)
            throw new InvalidOperationException("Only pending appointments can be cancelled.");

        if (role == Roles.Patient)
        {
            var oldStatus = appointment.Status;
            appointment.Status = AppointmentStatuses.Cancelled;
            await _appointmentRepository.UpdateAsync(appointment);

            await RecordHistoryAsync(
                appointment.Id,
                userId,
                AppointmentHistoryActions.Cancelled,
                oldStatus,
                AppointmentStatuses.Cancelled,
                "Appointment cancelled by patient.");

            return true;
        }

        await RecordHistoryAsync(
            appointment.Id,
            userId,
            AppointmentHistoryActions.Deleted,
            appointment.Status,
            null,
            "Appointment deleted by admin.");

        await _appointmentRepository.DeleteAsync(appointment);
        return true;
    }

    private async Task RecordHistoryAsync(
        int appointmentId,
        int userId,
        string action,
        string? oldStatus,
        string? newStatus,
        string? note)
    {
        await _historyRepository.AddAsync(new AppointmentHistory
        {
            AppointmentId = appointmentId,
            PerformedByUserId = userId,
            Action = action,
            OldStatus = oldStatus,
            NewStatus = newStatus,
            Note = note,
            CreatedAt = DateTime.UtcNow
        });
    }

    private static bool CanAccess(Appointment appointment, int userId, string role)
    {
        if (role == Roles.Admin) return true;
        return appointment.Patient.UserId == userId;
    }
}
