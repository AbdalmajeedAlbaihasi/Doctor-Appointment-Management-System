using DoctorAppointment.Application.Interfaces;
using DoctorAppointment.Domain.Entities;
using DoctorAppointment.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoctorAppointment.Infrastructure.Services
{
    public class ReviewRepository:IReviewRepository
    {
        private readonly ApplicationDbContext _context;
        public ReviewRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> AddNewReview(Review review)
        {
            await _context.Reviews.AddAsync(review);
            await _context.SaveChangesAsync();
            return review.Id;
        }

        public Task<Booking?> GetBookingAsync(int bookingId)
        {
            return _context.Bookings.Include(b => b.Patient).FirstOrDefaultAsync(b => b.Id == bookingId);
        }

        public Task<bool> ReviewExistsAsync(int bookingId)
        {
            return _context.Reviews.AnyAsync(r => r.BookingId == bookingId && r.ParentReviewId == null);
        }


        public Task<Review?> GetReviewByIdAsync(int reviewId)
        {
            return _context.Reviews.FirstOrDefaultAsync(r => r.Id == reviewId && !r.IsDeleted && r.ParentReviewId == null);
        }

        public Task<Doctor?> GetDoctorByUserIdAsync(int userId)
        {
            return _context.Doctors.FirstOrDefaultAsync(d => d.UserId == userId && !d.IsDeleted);
        }

        public Task<bool> ReplyExistsAsync(int reviewId)
        {
            return _context.Reviews.AnyAsync(r => r.ParentReviewId == reviewId && !r.IsDeleted);
        }


        public Task<bool> DoctorExistsAsync(int doctorId)
        {
            return _context.Doctors.AnyAsync(d => d.Id == doctorId && !d.IsDeleted);
        }


        public Task<List<Review>> GetDoctorReviewsAsync(int doctorId)
        {
            return _context.Reviews.AsNoTracking()
                .Include(r => r.Patient).ThenInclude(p => p.User) 
                .Include(r => r.Replies.Where(reply => !reply.IsDeleted))
                .Where(r => r.DoctorId == doctorId && r.ParentReviewId == null && !r.IsDeleted)
                .OrderByDescending(r => r.CreatedAt).ToListAsync();
        }
    }
}
