using DoctorAppointment.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DoctorAppointment.Infrastructure.Configurations
{
    public class PatientConfiguration : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            builder.HasOne(p => p.User).WithOne(u => u.Patient).HasForeignKey<Patient>(p => p.UserId).OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(p => p.Notifications).WithOne(n => n.Patient).HasForeignKey(n => n.PatientId).OnDelete(DeleteBehavior.NoAction);

            builder.Ignore(d => d.FullName);
            builder.Ignore(d => d.Email);
        }
    }
}
