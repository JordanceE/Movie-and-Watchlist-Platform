using Movies.Domain.DomainModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies.Service.Interface
{
    public interface IReviewService
    {
        // one review per user per movie (your unique index enforces it)
        Review AddOrUpdate(string userId, int movieId, int rating, string? comment);

        Review Delete(int reviewId, string userId); // only owner can delete
        Review UpdateAsAdmin(int reviewId, int rating, string? comment);
        Review? GetById(int reviewId);

        IEnumerable<Review> GetForMovie(int movieId);
        double GetAverageRatingForMovie(int movieId);

    }
}
