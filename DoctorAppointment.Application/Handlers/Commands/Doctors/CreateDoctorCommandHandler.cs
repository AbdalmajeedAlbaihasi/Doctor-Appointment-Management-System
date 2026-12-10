
using DoctorAppointment.Application.Commands.Doctors;
using DoctorAppointment.Application.Common;
using DoctorAppointment.Application.DTO.Doctors;
using DoctorAppointment.Application.Interfaces;
using DoctorAppointment.Domain.Entities;
using DoctorAppointment.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;
using System.Transactions;

namespace DoctorAppointment.Application.Handlers.Commands.Doctors
{
    public class CreateDoctorCommandHandler
    {
        private readonly IDoctorRepository _repository;
        private readonly UserManager<User> _userManager;

        public CreateDoctorCommandHandler(IDoctorRepository repository, UserManager<User> userManager)
        {
            _repository = repository;
            _userManager = userManager;
        }

        public async Task<Result<CreateDoctorResponseDto>> Handle(CreateDoctorCommand command, CancellationToken cancellationToken = default)
        {
            var email = command.Email.Trim();
            var phone = command.PhoneNumber.Trim();
            var license = command.LicenseNumber.Trim();

            if (string.IsNullOrWhiteSpace(command.FullName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(license))
                return Result<CreateDoctorResponseDto>.Fail(ErrorType.Validation, "Name, email, phone and license are required.");

            if (command.SpecialtyId <= 0 || command.Price < 0 || command.Latitude < -90 || command.Latitude > 90 || command.Longitude < -180 || command.Longitude > 180)
                return Result<CreateDoctorResponseDto>.Fail(ErrorType.Validation, "Invalid doctor data.");

            if (!await _repository.SpecialtyExistsAsync(command.SpecialtyId, cancellationToken))
                return Result<CreateDoctorResponseDto>.Fail(ErrorType.NotFound, "Specialty not found.");

            if (await _userManager.FindByEmailAsync(email) is not null || await _repository.PhoneExistsAsync(phone, cancellationToken))
                return Result<CreateDoctorResponseDto>.Fail(ErrorType.Conflict, "Email or phone already exists.");

            if (await _repository.LicenseExistsAsync(license, cancellationToken))
                return Result<CreateDoctorResponseDto>.Fail(ErrorType.Conflict, "License number already exists.");

            var temporaryPassword = "Aa1!" + Convert.ToHexString(RandomNumberGenerator.GetBytes(12));
            var user = new User { FullName = command.FullName.Trim(), UserName = email, Email = email, PhoneNumber = phone, Role = UserRole.Doctor, MustChangePassword = true, LockoutEnabled = true };

            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
            var createResult = await _userManager.CreateAsync(user, temporaryPassword);
            if (!createResult.Succeeded)
                return Result<CreateDoctorResponseDto>.Fail(ErrorType.Validation, string.Join("; ", createResult.Errors.Select(e => e.Description)));

            var doctor = new Doctor { UserId = user.Id, SpecialtyId = command.SpecialtyId, LicenseNumber = license, ClinicAdd = command.ClinicAdd.Trim(), Latitude = command.Latitude, Longitude = command.Longitude, Price = command.Price, Bio = command.Bio.Trim(), CreatedBy = command.AdminUserId };
            var doctorId = await _repository.AddAsync(doctor, cancellationToken);
            transaction.Complete();

            return Result<CreateDoctorResponseDto>.Ok(new CreateDoctorResponseDto { DoctorId = doctorId, TemporaryPassword = temporaryPassword });
        }
    }
}
