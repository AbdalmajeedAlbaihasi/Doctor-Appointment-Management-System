
using DoctorAppointment.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DoctorAppointment.Infrastructure.Configurations
{
    public class ChatMessageConfiguration : IEntityTypeConfiguration<Chat>
    {
        public void Configure(EntityTypeBuilder<Chat> builder)
        {
            builder.Property(c => c.Message).IsRequired().HasMaxLength(2000);

            builder.HasOne(c => c.Doctor).WithMany(d => d.Chats).HasForeignKey(c => c.DoctorId).OnDelete(DeleteBehavior.NoAction);
            builder.HasOne(c => c.Patient).WithMany(p => p.Chats).HasForeignKey(c => c.PatientId).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
