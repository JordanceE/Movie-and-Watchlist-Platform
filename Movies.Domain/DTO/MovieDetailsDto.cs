using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies.Domain.DTO
{
    public class MovieDetailsDto
    {
        public int? MovieId { get; set; }
        public int? TmdbId { get; set; }

        public string Title { get; set; } = "";
        public string? Overview { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public string PosterUrl { get; set; } = "";

        public List<GenreDto> Genres { get; set; } = new();
        public double? ExternalRating { get; set; }     // from TMDB
        public double? AverageUserRating { get; set; }  // from your reviews

        public bool IsInWatchlist { get; set; }
        public bool IsFavorite { get; set; }
    }
}
