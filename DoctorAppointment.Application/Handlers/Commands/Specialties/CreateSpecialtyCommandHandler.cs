
using DoctorAppointment.Application.Commands.Specialties;
using DoctorAppointment.Application.Common;
using DoctorAppointment.Application.Interfaces;
using DoctorAppointment.Domain.Entities;

namespace DoctorAppointment.Application.Handlers.Commands.Specialties
{
    public class CreateSpecialtyCommandHandler
    {
        private readonly ISpecialtyRepository _repository;

        public CreateSpecialtyCommandHandler(ISpecialtyRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<int>> Handle(CreateSpecialtyCommand command)
        {
            var name = command.Name?.Trim();

            if (string.IsNullOrWhiteSpace(name))
                return Result<int>.Fail(ErrorType.Validation, "Specialty name is required.");

            if (name.Length > 100)
                return Result<int>.Fail(ErrorType.Validation, "Specialty name cannot exceed 100 characters.");

            if (await _repository.NameExistsAsync(name))
                return Result<int>.Fail(ErrorType.Conflict, "Specialty already exists.");

            var specialty = new Specialty { Name = name, CreatedBy = command.UserId };
            var id = await _repository.CreateAsync(specialty);

            return Result<int>.Ok(id);
        }
    }
}
