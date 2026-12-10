
using DoctorAppointment.Application.Commands.Schedules;
using DoctorAppointment.Application.Common;
using DoctorAppointment.Application.Interfaces;

namespace DoctorAppointment.Application.Handlers.Commands.Schedules
{
    public class DeleteScheduleCommandHandler
    {
        private readonly IScheduleRepository _scheduleRepository;
        private readonly IDoctorRepository _doctorRepository;

        public DeleteScheduleCommandHandler(IScheduleRepository scheduleRepository, IDoctorRepository doctorRepository)
        {
            _scheduleRepository = scheduleRepository;
            _doctorRepository = doctorRepository;
        }

        public async Task<Result> Handle(DeleteScheduleCommand command, CancellationToken cancellationToken = default)
        {
            if (command.Id <= 0)
                return Result.Fail(ErrorType.Validation, "Invalid schedule ID.");

            if (!int.TryParse(command.UserId, out int userId) || userId <= 0)
                return Result.Fail(ErrorType.Unauthorized, "Invalid user identity.");

            var doctor = await _doctorRepository.GetByUserIdAsync(userId, cancellationToken);
            if (doctor is null)
                return Result.Fail(ErrorType.NotFound, "Doctor profile not found.");

            var slot = await _scheduleRepository.GetByIdAsync(command.Id, cancellationToken);
            if (slot is null || slot.DoctorId != doctor.Id)
                return Result.Fail(ErrorType.NotFound, "Schedule not found.");

            if (slot.StartTime <= DateTime.UtcNow)
                return Result.Fail(ErrorType.Conflict, "Cannot delete a past or started schedule.");

            if (await _scheduleRepository.HasActiveBookingAsync(doctor.Id, slot.StartTime, cancellationToken))
                return Result.Fail(ErrorType.Conflict, "Cannot delete a booked schedule.");

            slot.IsDeleted = true;
            slot.UpdatedAt = DateTime.UtcNow;
            slot.UpdatedBy = command.UserId;

            await _scheduleRepository.SaveChangesAsync(cancellationToken);
            return Result.Ok();
        }
    }
}
