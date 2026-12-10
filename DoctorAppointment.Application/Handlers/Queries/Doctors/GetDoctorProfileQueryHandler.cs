
using DoctorAppointment.Application.Common;
using DoctorAppointment.Application.DTO.Doctors;
using DoctorAppointment.Application.Interfaces;
using DoctorAppointment.Application.Queries.Doctors;

namespace DoctorAppointment.Application.Handlers.Queries.Doctors
{
    public class GetDoctorProfileQueryHandler
    {
        private readonly IDoctorRepository _repository;

        public GetDoctorProfileQueryHandler(IDoctorRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<DoctorProfileDto>> Handle(GetDoctorProfileQuery query)
        {
            if (query.DoctorId <= 0)
                return Result<DoctorProfileDto>.Fail(ErrorType.Validation, "Invalid doctor ID.");

            var doctor = await _repository.GetByIdAsync(query.DoctorId);
            if (doctor is null)
                return Result<DoctorProfileDto>.Fail(ErrorType.NotFound, "Doctor not found.");

            var response = new DoctorProfileDto
            {
                Id = doctor.Id,
                FullName = doctor.User.FullName,
                SpecialtyId = doctor.SpecialtyId,
                SpecialtyName = doctor.Specialty.Name,
                ClinicAdd = doctor.ClinicAdd,
                Latitude = doctor.Latitude,
                Longitude = doctor.Longitude,
                Price = doctor.Price,
                Bio = doctor.Bio
            };

            return Result<DoctorProfileDto>.Ok(response);
        }
    }
}
