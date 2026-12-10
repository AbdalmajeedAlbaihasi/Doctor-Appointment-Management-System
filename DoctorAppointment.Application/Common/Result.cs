
namespace DoctorAppointment.Application.Common
{
    public enum ErrorType { Validation, NotFound, Conflict, Unauthorized }

    public record Result(bool IsSuccess, ErrorType? ErrorType = null, string? Error = null)
    {
        public static Result Ok() => new(true);
        public static Result Fail(ErrorType type, string message) => new(false, type, message);
    }

    public record Result<T>(bool IsSuccess, T? Value = default, ErrorType? ErrorType = null, string? Error = null)
    {
        public static Result<T> Ok(T value) => new(true, value);
        public static Result<T> Fail(ErrorType type, string message) => new(false, default, type, message);
    }
}
