using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies.Domain.DomainModels
{
    public class Movie : BaseEntity
    {


        // If pulled from TMDB, store its id so you can link later
        public int? TmdbId { get; set; }

        // If you allow users/admin to add custom movies
        public bool IsCustom { get; set; } = false;

        public string Title { get; set; } = null!;
        public string? Overview { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public string? PosterPath { get; set; } // store "/abc.jpg" or full URL
        public double? TmdbRating { get; set; } // optional cached

        public ICollection<MovieGenre> MovieGenres { get; set; } = new List<MovieGenre>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
        public ICollection<WatchlistItem> WatchlistItems { get; set; } = new List<WatchlistItem>();
    }
}
