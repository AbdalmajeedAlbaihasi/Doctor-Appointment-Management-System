using DoctorAppointment.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DoctorAppointment.Infrastructure.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            // full name should contains 100 chars
            builder.Property(u => u.FullName).HasMaxLength(100).IsRequired();


            // ef core by default saved enums as numbers
            // save the enum as a string, and allow it to get 20 chars
            builder.Property(u => u.Role).HasConversion<string>().HasMaxLength(20);
        }
    }
}