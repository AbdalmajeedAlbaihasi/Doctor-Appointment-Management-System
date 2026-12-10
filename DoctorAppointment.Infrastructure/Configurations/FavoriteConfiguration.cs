
using DoctorAppointment.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DoctorAppointment.Infrastructure.Configurations
{
    public class FavoriteConfiguration : IEntityTypeConfiguration<Favorite>
    {
        public void Configure(EntityTypeBuilder<Favorite> builder)
        {
            builder.HasKey(f => new { f.PatientId, f.DoctorId });
            builder.HasIndex(f => new { f.PatientId, f.DoctorId }).IsUnique();

            builder.HasOne(f => f.Patient).WithMany(p => p.Favorites).HasForeignKey(f => f.PatientId).OnDelete(DeleteBehavior.NoAction);
            builder.HasOne(f => f.Doctor).WithMany(d => d.Favorites).HasForeignKey(f => f.DoctorId).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
