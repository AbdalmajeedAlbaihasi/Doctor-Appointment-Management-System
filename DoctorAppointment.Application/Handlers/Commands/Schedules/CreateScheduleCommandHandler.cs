
using DoctorAppointment.Application.Commands.Schedules;
using DoctorAppointment.Application.Common;
using DoctorAppointment.Application.Interfaces;
using DoctorAppointment.Domain.Entities;

namespace DoctorAppointment.Application.Handlers.Commands.Schedules
{
    public class CreateScheduleCommandHandler
    {
        private readonly IScheduleRepository _scheduleRepository;
        private readonly IDoctorRepository _doctorRepository;

        public CreateScheduleCommandHandler(IScheduleRepository scheduleRepository, IDoctorRepository doctorRepository)
        {
            _scheduleRepository = scheduleRepository;
            _doctorRepository = doctorRepository;
        }

        public async Task<Result<int>> Handle(CreateScheduleCommand command, CancellationToken cancellationToken = default)
        {
            if (!int.TryParse(command.UserId, out int userId) || userId <= 0)
                return Result<int>.Fail(ErrorType.Unauthorized, "Invalid user identity.");

            var doctor = await _doctorRepository.GetByUserIdAsync(userId, cancellationToken);
            if (doctor is null)
                return Result<int>.Fail(ErrorType.NotFound, "Doctor profile not found.");

            if (command.StartTime <= DateTime.UtcNow)
                return Result<int>.Fail(ErrorType.Validation, "Start time must be in the future.");

            if (command.EndTime <= command.StartTime)
                return Result<int>.Fail(ErrorType.Validation, "End time must be after start time.");


            var duration = command.EndTime - command.StartTime;
            if (duration.TotalMinutes < 15)
                return Result<int>.Fail(ErrorType.Validation, "Slot duration must be at least 15 minutes.");
            if (duration.TotalHours > 4)
                return Result<int>.Fail(ErrorType.Validation, "Slot duration cannot exceed 4 hours.");



            if (await _scheduleRepository.HasOverlappingSlotAsync(doctor.Id, command.StartTime, command.EndTime, cancellationToken))
                return Result<int>.Fail(ErrorType.Conflict, "Schedule overlaps with an existing slot.");

            var slot = new AvailabilitySlot
            {
                DoctorId = doctor.Id,
                StartTime = command.StartTime,
                EndTime = command.EndTime,
                CreatedBy = command.UserId
            };

            var id = await _scheduleRepository.AddAsync(slot, cancellationToken);
            return Result<int>.Ok(id);
        }
    }
}
