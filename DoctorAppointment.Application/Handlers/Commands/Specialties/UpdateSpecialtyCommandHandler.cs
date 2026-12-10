
using DoctorAppointment.Application.Commands.Specialties;
using DoctorAppointment.Application.Common;
using DoctorAppointment.Application.Interfaces;

namespace DoctorAppointment.Application.Handlers.Commands.Specialties
{
    public class UpdateSpecialtyCommandHandler
    {
        private readonly ISpecialtyRepository _repository;

        public UpdateSpecialtyCommandHandler(ISpecialtyRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result> Handle(UpdateSpecialtyCommand command)
        {
            if (command.Id <= 0)
                return Result.Fail(ErrorType.Validation, "Invalid specialty ID.");

            var name = command.Name?.Trim();

            if (string.IsNullOrWhiteSpace(name))
                return Result.Fail(ErrorType.Validation, "Specialty name is required.");

            if (name.Length > 100)
                return Result.Fail(ErrorType.Validation, "Specialty name cannot exceed 100 characters.");

            var specialty = await _repository.GetByIdAsync(command.Id);

            if (specialty is null)
                return Result.Fail(ErrorType.NotFound, "Specialty not found.");

            if (await _repository.NameExistsAsync(name, command.Id))
                return Result.Fail(ErrorType.Conflict, "Specialty already exists.");

            specialty.Name = name;
            specialty.UpdatedAt = DateTime.UtcNow;
            specialty.UpdatedBy = command.UserId;

            await _repository.UpdateAsync(specialty);

            return Result.Ok();
        }
    }
}
