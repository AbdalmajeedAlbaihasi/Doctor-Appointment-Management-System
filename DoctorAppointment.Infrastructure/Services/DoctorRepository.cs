
using DoctorAppointment.Application.Interfaces;
using DoctorAppointment.Domain.Entities;
using DoctorAppointment.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DoctorAppointment.Infrastructure.Repositories
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly ApplicationDbContext _context;

        public DoctorRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public Task<bool> SpecialtyExistsAsync(int specialtyId, CancellationToken cancellationToken = default)
        {
            return _context.Specialties.AnyAsync(s => s.Id == specialtyId && !s.IsDeleted, cancellationToken);
        }

        public Task<bool> LicenseExistsAsync(string licenseNumber, CancellationToken cancellationToken = default)
        {
            return _context.Doctors.AnyAsync(d => d.LicenseNumber == licenseNumber && !d.IsDeleted, cancellationToken);
        }

        public Task<bool> PhoneExistsAsync(string phoneNumber, CancellationToken cancellationToken = default)
        {
            return _context.Users.AnyAsync(u => u.PhoneNumber == phoneNumber, cancellationToken);
        }

        public Task<User?> GetUserByPhoneAsync(string phoneNumber, CancellationToken cancellationToken = default)
        {
            return _context.Users.FirstOrDefaultAsync(u => u.PhoneNumber == phoneNumber, cancellationToken);
        }

        public Task<Doctor?> GetByIdAsync(int doctorId, CancellationToken cancellationToken = default)
        {
            return _context.Doctors.Include(d => d.User).Include(d => d.Specialty).FirstOrDefaultAsync(d => d.Id == doctorId && !d.IsDeleted, cancellationToken);
        }

        public Task<Doctor?> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default)
        {
            return _context.Doctors.FirstOrDefaultAsync(d => d.UserId == userId && !d.IsDeleted, cancellationToken);
        }

        public async Task<int> AddAsync(Doctor doctor, CancellationToken cancellationToken = default)
        {
            await _context.Doctors.AddAsync(doctor, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return doctor.Id;
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
