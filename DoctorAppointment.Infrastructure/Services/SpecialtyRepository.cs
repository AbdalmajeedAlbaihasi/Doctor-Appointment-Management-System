using DoctorAppointment.Application.Interfaces;
using DoctorAppointment.Domain.Entities;
using DoctorAppointment.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DoctorAppointment.Infrastructure.Repositories
{
    public class SpecialtyRepository : ISpecialtyRepository
    {
        private readonly ApplicationDbContext _context;

        public SpecialtyRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public Task<bool> NameExistsAsync(string name, int? excludeId = null)
        {
            return _context.Specialties.AnyAsync(s => !s.IsDeleted && s.Name == name && (!excludeId.HasValue || s.Id != excludeId.Value));
        }

        public Task<Specialty?> GetByIdAsync(int id)
        {
            return _context.Specialties.FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted);
        }

        public async Task<int> CreateAsync(Specialty specialty)
        {
            await _context.Specialties.AddAsync(specialty);
            await _context.SaveChangesAsync();
            return specialty.Id;
        }

        public async Task UpdateAsync(Specialty specialty)
        {
            await _context.SaveChangesAsync();
        }
    }
}
