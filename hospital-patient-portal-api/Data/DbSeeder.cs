using HospitalPatientPortal.Api.Entities;
using HospitalPatientPortal.Api.Helpers;
using Microsoft.EntityFrameworkCore;

namespace HospitalPatientPortal.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context, IConfiguration configuration, bool isDevelopment)
    {
        await context.Database.MigrateAsync();

        var email = (configuration["AdminSeed:Email"] ?? "admin@hospital.com").ToLowerInvariant();
        var password = configuration["AdminSeed:Password"] ?? "Admin@123";
        var fullName = configuration["AdminSeed:FullName"] ?? "System Administrator";

        var admin = await context.Users.FirstOrDefaultAsync(u => u.Role == Roles.Admin);

        if (admin is null)
        {
            context.Users.Add(new User
            {
                FullName = fullName,
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                Role = Roles.Admin,
                CreatedAt = DateTime.UtcNow
            });
        }
        else if (isDevelopment)
        {
            admin.FullName = fullName;
            admin.Email = email;
            admin.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
            context.Users.Update(admin);
        }

        await context.SaveChangesAsync();

        var doctorEmail = (configuration["DoctorSeed:Email"] ?? "doctor@hospital.com").ToLowerInvariant();
        var doctorPassword = configuration["DoctorSeed:Password"] ?? "Doctor@123";
        var doctorFullName = configuration["DoctorSeed:FullName"] ?? "Dr. Nguyen Van A";

        var doctorUser = await context.Users.FirstOrDefaultAsync(u => u.Role == Roles.Doctor);

        if (doctorUser is null)
        {
            doctorUser = new User
            {
                FullName = doctorFullName,
                Email = doctorEmail,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(doctorPassword),
                Role = Roles.Doctor,
                CreatedAt = DateTime.UtcNow
            };
            context.Users.Add(doctorUser);
            await context.SaveChangesAsync();
        }
        else if (isDevelopment)
        {
            doctorUser.FullName = doctorFullName;
            doctorUser.Email = doctorEmail;
            doctorUser.PasswordHash = BCrypt.Net.BCrypt.HashPassword(doctorPassword);
            context.Users.Update(doctorUser);
            await context.SaveChangesAsync();
        }

        if (!await context.Doctors.AnyAsync())
        {
            context.Doctors.AddRange(
                new Doctor { UserId = doctorUser.Id, FullName = "Dr. Nguyen Van A", Specialty = "General Medicine", Phone = "0901000001", IsActive = true, CreatedAt = DateTime.UtcNow },
                new Doctor { FullName = "Dr. Tran Thi B", Specialty = "Cardiology", Phone = "0901000002", IsActive = true, CreatedAt = DateTime.UtcNow },
                new Doctor { FullName = "Dr. Le Van C", Specialty = "Pediatrics", Phone = "0901000003", IsActive = true, CreatedAt = DateTime.UtcNow },
                new Doctor { FullName = "Dr. Pham Thi D", Specialty = "Dermatology", Phone = "0901000004", IsActive = true, CreatedAt = DateTime.UtcNow },
                new Doctor { FullName = "Dr. Hoang Van E", Specialty = "Orthopedics", Phone = "0901000005", IsActive = true, CreatedAt = DateTime.UtcNow }
            );
            await context.SaveChangesAsync();
        }
        else
        {
            var linkedDoctor = await context.Doctors.FirstOrDefaultAsync(d => d.UserId == doctorUser.Id);
            if (linkedDoctor is null)
            {
                var firstDoctor = await context.Doctors.OrderBy(d => d.Id).FirstAsync();
                firstDoctor.UserId = doctorUser.Id;
                context.Doctors.Update(firstDoctor);
                await context.SaveChangesAsync();
            }
        }

        var defaultDoctorId = await context.Doctors
            .Where(d => d.IsActive)
            .Select(d => d.Id)
            .FirstAsync();

        var appointmentsWithoutDoctor = await context.Appointments
            .Where(a => a.DoctorId == 0)
            .ToListAsync();

        foreach (var appointment in appointmentsWithoutDoctor)
            appointment.DoctorId = defaultDoctorId;

        if (appointmentsWithoutDoctor.Count > 0)
            await context.SaveChangesAsync();
    }
}
