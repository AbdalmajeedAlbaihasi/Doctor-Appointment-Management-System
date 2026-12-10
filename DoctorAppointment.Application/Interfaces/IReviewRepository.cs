using DoctorAppointment.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoctorAppointment.Application.Interfaces
{
    public interface IReviewRepository
    {
        public Task<int> AddNewReview(Review review);
        Task<Booking?> GetBookingAsync(int bookingId);
        Task<bool> ReviewExistsAsync(int bookingId);
        Task<Review?> GetReviewByIdAsync(int reviewId);
        Task<Doctor?> GetDoctorByUserIdAsync(int userId);
        Task<bool> ReplyExistsAsync(int reviewId);
        Task<bool> DoctorExistsAsync(int doctorId);
        Task<List<Review>> GetDoctorReviewsAsync(int doctorId);
    }
}
