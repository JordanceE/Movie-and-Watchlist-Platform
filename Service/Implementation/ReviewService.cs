using Movies.Domain.DomainModels;
using Movies.Repository.Interface;
using Movies.Service.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies.Service.Implementation
{
    public class ReviewService : IReviewService
    {
        private readonly IRepository<Review> _reviewRepo;

        public ReviewService(IRepository<Review> reviewRepo)
        {
            _reviewRepo = reviewRepo;
        }

        public Review AddOrUpdate(string userId, int movieId, int rating, string? comment)
        {
            if (rating < 1 || rating > 10) throw new ArgumentOutOfRangeException(nameof(rating), "Rating must be 1..10.");

            var existing = _reviewRepo.Get(x => x, r => r.UserId == userId && r.MovieId == movieId);

            if (existing != null)
            {
                existing.Rating = rating;
                existing.Comment = comment;
                return _reviewRepo.Update(existing);
            }

            return _reviewRepo.Insert(new Review
            {
                UserId = userId,
                MovieId = movieId,
                Rating = rating,
                Comment = comment
            });
        }

        public Review? GetById(int reviewId) =>
            _reviewRepo.Get(x => x, r => r.Id == reviewId);

        public Review UpdateAsAdmin(int reviewId, int rating, string? comment)
        {
            if (rating < 1 || rating > 10) throw new ArgumentOutOfRangeException(nameof(rating), "Rating must be 1..10.");

            var r = GetById(reviewId) ?? throw new InvalidOperationException("Review not found.");
            r.Rating = rating;
            r.Comment = comment;
            return _reviewRepo.Update(r);
        }

        public Review Delete(int reviewId, string userId)
        {
            var r = GetById(reviewId) ?? throw new InvalidOperationException("Review not found.");
            if (r.UserId != userId) throw new UnauthorizedAccessException("Not your review.");
            return _reviewRepo.Delete(r);
        }

        public IEnumerable<Review> GetForMovie(int movieId) =>
            _reviewRepo.GetAll(x => x, r => r.MovieId == movieId);

        public double GetAverageRatingForMovie(int movieId)
        {
            var ratings = _reviewRepo.GetAll(r => r.Rating, r => r.MovieId == movieId).ToList();
            return ratings.Count == 0 ? 0.0 : ratings.Average();
        }
    }
}
