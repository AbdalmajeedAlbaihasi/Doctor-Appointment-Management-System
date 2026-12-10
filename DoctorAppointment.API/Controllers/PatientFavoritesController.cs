using System.Security.Claims;
using DoctorAppointment.Application.Common;
using DoctorAppointment.Application.Interfaces;
using DoctorAppointment.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoctorAppointment.API.Controllers;

[ApiController]
[Route("api/patient/favorites")]
[Authorize(Roles = "Patient")]
public class PatientFavoritesController : ControllerBase
{
    private readonly IAppDbContext _db;
    public PatientFavoritesController(IAppDbContext db) => _db = db;

    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // 1. POST /api/patient/favorites/{doctorId} (Toggle)
    [HttpPost("{doctorId:int}")]
    public async Task<IActionResult> ToggleFavorite(int doctorId)
    {
        var patient = await _db.Patients.FirstOrDefaultAsync(p => p.UserId == UserId);
        if (patient is null) return NotFound(ApiResponse.Fail("Patient not found."));

        var doctorExists = await _db.Doctors.AnyAsync(d => d.Id == doctorId && !d.IsDeleted);
        if (!doctorExists) return NotFound(ApiResponse.Fail("Doctor not found."));

        var favorite = await _db.Favorites
            .FirstOrDefaultAsync(f => f.PatientId == patient.Id && f.DoctorId == doctorId);

        if (favorite is not null)
        {
            _db.Favorites.Remove(favorite);
            await _db.SaveChangesAsync();
            return Ok(ApiResponse.Ok("Doctor removed from favorites."));
        }

        var newFav = new Favorite
        {
            PatientId = patient.Id,
            DoctorId = doctorId
        };

        _db.Favorites.Add(newFav);
        await _db.SaveChangesAsync();
        return Ok(ApiResponse.Ok("Doctor added to favorites."));
    }

    // 2. GET /api/patient/favorites
    [HttpGet]
    public async Task<IActionResult> GetFavorites()
    {
        var patient = await _db.Patients.FirstOrDefaultAsync(p => p.UserId == UserId);
        if (patient is null) return NotFound(ApiResponse.Fail("Patient not found."));

        var favorites = await _db.Favorites
            .AsNoTracking()
            .Include(f => f.Doctor).ThenInclude(d => d.User)
            .Include(f => f.Doctor).ThenInclude(d => d.Specialty)
            .Where(f => f.PatientId == patient.Id && !f.Doctor.IsDeleted)
            .Select(f => new
            {
                f.DoctorId,
                DoctorName = f.Doctor.User.FullName,
                Specialty = f.Doctor.Specialty.Name,
                f.Doctor.Price,
                f.Doctor.ClinicAdd
            }).ToListAsync();

        return Ok(ApiResponse<object>.Ok(favorites));
    }
}
