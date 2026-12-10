using DoctorAppointment.Application.Common;
using DoctorAppointment.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoctorAppointment.API.Controllers;

[ApiController]
[Route("api")]
public class DoctorsSearchController : ControllerBase
{
    private readonly IAppDbContext _db;
    public DoctorsSearchController(IAppDbContext db) => _db = db;

    // 1. GET /api/doctors/search?name=&specialtyId=&page=1&pageSize=10
    [HttpGet("doctors/search")]
    public async Task<IActionResult> Search(
        [FromQuery] string? name,
        [FromQuery] int? specialtyId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        page = page < 1 ? 1 : page;
        pageSize = Math.Clamp(pageSize, 1, 50);

        var query = _db.Doctors
            .AsNoTracking()
            .Include(d => d.User)
            .Include(d => d.Specialty)
            .Where(d => !d.IsDeleted);

        if (!string.IsNullOrWhiteSpace(name))
            query = query.Where(d => d.User.FullName.Contains(name.Trim()));

        if (specialtyId.HasValue)
            query = query.Where(d => d.SpecialtyId == specialtyId.Value);

        var total = await query.CountAsync();
        var doctors = await query
            .OrderBy(d => d.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(d => new
            {
                d.Id,
                FullName = d.User.FullName,
                Specialty = d.Specialty.Name,
                d.Price,
                d.ClinicAdd,
                d.Latitude,
                d.Longitude
            }).ToListAsync();

        return Ok(ApiResponse<object>.Ok(new { total, page, pageSize, doctors }));
    }

    // 2. GET /api/doctors/nearby?lat=30.0444&lng=31.2357 (within 5 km)
    [HttpGet("doctors/nearby")]
    public async Task<IActionResult> GetNearby([FromQuery] double lat, [FromQuery] double lng)
    {
        if (lat < -90 || lat > 90 || lng < -180 || lng > 180)
            return BadRequest(ApiResponse.Fail("Invalid latitude or longitude coordinates."));

        const double earthRadiusKm = 6371.0;

        var allDoctors = await _db.Doctors
            .AsNoTracking()
            .Include(d => d.User)
            .Include(d => d.Specialty)
            .Where(d => !d.IsDeleted)
            .Select(d => new
            {
                d.Id,
                FullName = d.User.FullName,
                Specialty = d.Specialty.Name,
                d.Price,
                d.ClinicAdd,
                d.Latitude,
                d.Longitude
            }).ToListAsync();

        var nearbyDoctors = allDoctors
            .Select(d =>
            {
                var dLat = (d.Latitude - lat) * (Math.PI / 180.0);
                var dLon = (d.Longitude - lng) * (Math.PI / 180.0);
                var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                        Math.Cos(lat * (Math.PI / 180.0)) * Math.Cos(d.Latitude * (Math.PI / 180.0)) *
                        Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
                var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
                var distance = Math.Round(earthRadiusKm * c, 2);

                return new { Doctor = d, DistanceInKm = distance };
            })
            .Where(x => x.DistanceInKm <= 5.0)
            .OrderBy(x => x.DistanceInKm)
            .Select(x => new
            {
                x.Doctor.Id,
                x.Doctor.FullName,
                x.Doctor.Specialty,
                x.Doctor.Price,
                x.Doctor.ClinicAdd,
                distanceInKm = x.DistanceInKm
            }).ToList();

        return Ok(ApiResponse<object>.Ok(nearbyDoctors));
    }

    // 3. GET /api/specialties
    [HttpGet("specialties")]
    public async Task<IActionResult> GetSpecialties()
    {
        var specialties = await _db.Specialties
            .AsNoTracking()
            .Where(s => !s.IsDeleted)
            .Select(s => new { s.Id, s.Name })
            .ToListAsync();

        return Ok(ApiResponse<object>.Ok(specialties));
    }
}
