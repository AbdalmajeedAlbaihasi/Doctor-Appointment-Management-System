using DoctorAppointment.Application.Common;
using DoctorAppointment.Application.DTO.Schedules;
using DoctorAppointment.Application.Interfaces;
using DoctorAppointment.Application.Queries.Schedules;

namespace DoctorAppointment.Application.Handlers.Queries.Schedules
{
    public class GetDoctorSchedulesQueryHandler
    {
        private readonly IScheduleRepository _scheduleRepository;
        private readonly IDoctorRepository _doctorRepository;

        public GetDoctorSchedulesQueryHandler(IScheduleRepository scheduleRepository, IDoctorRepository doctorRepository)
        {
            _scheduleRepository = scheduleRepository;
            _doctorRepository = doctorRepository;
        }

        public async Task<Result<List<ScheduleDto>>> Handle(GetDoctorSchedulesQuery query, CancellationToken cancellationToken = default)
        {
            if (query.DoctorId <= 0 || query.Date == default)
                return Result<List<ScheduleDto>>.Fail(ErrorType.Validation, "Invalid doctor ID or date.");

            var doctor = await _doctorRepository.GetByIdAsync(query.DoctorId, cancellationToken);
            if (doctor is null)
                return Result<List<ScheduleDto>>.Fail(ErrorType.NotFound, "Doctor not found.");

            var dayStart = query.Date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            var slots = await _scheduleRepository.GetAvailableAsync(query.DoctorId, dayStart, dayStart.AddDays(1), cancellationToken);

            var response = slots.Select(s => new ScheduleDto
            {
                Id = s.Id,
                DoctorId = s.DoctorId,
                StartTime = DateTime.SpecifyKind(s.StartTime, DateTimeKind.Utc),
                EndTime = DateTime.SpecifyKind(s.EndTime, DateTimeKind.Utc)
            }).ToList();

            return Result<List<ScheduleDto>>.Ok(response);
        }
    }
}
