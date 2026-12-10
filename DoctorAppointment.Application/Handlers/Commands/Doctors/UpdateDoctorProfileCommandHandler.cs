using DoctorAppointment.Application.Commands.Doctors;
using DoctorAppointment.Application.Common;
using DoctorAppointment.Application.Interfaces;

namespace DoctorAppointment.Application.Handlers.Commands.Doctors
{
    public class UpdateDoctorProfileCommandHandler
    {
        private readonly IDoctorRepository _repository;

        public UpdateDoctorProfileCommandHandler(IDoctorRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result> Handle(UpdateDoctorProfileCommand command)
        {
            if (!int.TryParse(command.UserId, out int userId) || userId <= 0)
                return Result.Fail(ErrorType.Unauthorized, "Invalid user identity.");

            if (command.Price.HasValue && (command.Price.Value < 0 || command.Price.Value > 99999999))
                return Result.Fail(ErrorType.Validation, "Invalid price.");

            if (command.Latitude.HasValue && (command.Latitude.Value < -90 || command.Latitude.Value > 90))
                return Result.Fail(ErrorType.Validation, "Invalid latitude.");

            if (command.Longitude.HasValue && (command.Longitude.Value < -180 || command.Longitude.Value > 180))
                return Result.Fail(ErrorType.Validation, "Invalid longitude.");

            if (command.ClinicAdd?.Length > 200)
                return Result.Fail(ErrorType.Validation, "Clinic address cannot exceed 200 characters.");

            var doctor = await _repository.GetByUserIdAsync(userId);
            if (doctor is null)
                return Result.Fail(ErrorType.NotFound, "Doctor profile not found.");

            if (command.ClinicAdd is not null)
                doctor.ClinicAdd = command.ClinicAdd.Trim();

            if (command.Latitude.HasValue)
                doctor.Latitude = command.Latitude.Value;

            if (command.Longitude.HasValue)
                doctor.Longitude = command.Longitude.Value;

            if (command.Price.HasValue)
                doctor.Price = command.Price.Value;

            if (command.Bio is not null)
                doctor.Bio = command.Bio.Trim();

            doctor.UpdatedAt = DateTime.UtcNow;
            doctor.UpdatedBy = command.UserId;

            await _repository.SaveChangesAsync();

            return Result.Ok();
        }
    }
}
