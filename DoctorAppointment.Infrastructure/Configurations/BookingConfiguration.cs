using DoctorAppointment.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DoctorAppointment.Infrastructure.Configurations
{
    public class BookingConfiguration : IEntityTypeConfiguration<Booking>
    {
        public void Configure(EntityTypeBuilder<Booking> builder)
        {
            builder.Property(b => b.BookingStatus).HasConversion<string>().HasMaxLength(20);
            builder.HasIndex(b => new { b.DoctorId, b.BookingDate }).IsUnique().HasFilter("[BookingStatus] <> 'Cancelled'");

            builder.HasOne(b => b.Doctor).WithMany(d => d.Bookings).HasForeignKey(b => b.DoctorId).OnDelete(DeleteBehavior.NoAction);
            builder.HasOne(b => b.Patient).WithMany(p => p.Bookings).HasForeignKey(b => b.PatientId).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
