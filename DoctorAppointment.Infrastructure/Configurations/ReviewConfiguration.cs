using DoctorAppointment.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DoctorAppointment.Infrastructure.Configurations
{
    public class ReviewConfiguration : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.HasIndex(r => r.BookingId).IsUnique().HasFilter("[ParentReviewId] IS NULL AND [IsDeleted] = 0");
            builder.HasIndex(r => r.ParentReviewId).IsUnique().HasFilter("[ParentReviewId] IS NOT NULL AND [IsDeleted] = 0");

            builder.HasOne(r => r.Doctor).WithMany(d => d.Reviews).HasForeignKey(r => r.DoctorId).OnDelete(DeleteBehavior.NoAction);
            builder.HasOne(r => r.Patient).WithMany(p => p.Reviews).HasForeignKey(r => r.PatientId).OnDelete(DeleteBehavior.NoAction);
            builder.HasOne(r => r.ParentReview).WithMany(r => r.Replies).HasForeignKey(r => r.ParentReviewId).OnDelete(DeleteBehavior.NoAction);

            builder.ToTable(t => t.HasCheckConstraint("CK_Review_Rating", "([ParentReviewId] IS NULL AND [Rating] BETWEEN 1 AND 5) OR ([ParentReviewId] IS NOT NULL AND [Rating] IS NULL)"));
        }
    }
}
