using DoctorAppointment.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DoctorAppointment.Infrastructure.Configurations
{
    public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder.HasOne(d => d.User).WithOne(u => u.Doctor).HasForeignKey<Doctor>(d => d.UserId).OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(d => d.Notifications).WithOne(n => n.Doctor).HasForeignKey(n => n.DoctorId).OnDelete(DeleteBehavior.NoAction);

            builder.Property(d => d.Price).HasPrecision(18, 2);
            builder.Property(d => d.ClinicAdd).HasMaxLength(200);
            builder.Property(d => d.LicenseNumber).HasMaxLength(50);

            builder.Ignore(d => d.FullName);
            builder.Ignore(d => d.Email);
        }
    }
}
