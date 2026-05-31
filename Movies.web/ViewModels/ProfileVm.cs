using Microsoft.AspNetCore.Mvc;

namespace Movies.Web.ViewModels
{
    public class ProfileVm
    {
        public List<MovieCardVm> FavoriteMovies { get; set; } = new();
        public List<MovieCardVm> WatchlistMovies { get; set; } = new();
    }

    public class MovieCardVm
    {
        public int? LocalId { get; set; }
        public int? TmdbId { get; set; } // optional if you also store tmdb ids
        public string Title { get; set; } = "";
        public string PosterUrl { get; set; } = "";
        public string RatingText { get; set; } = "";
        public string? WatchStatus { get; set; } // only for watchlist cards
    }
}
