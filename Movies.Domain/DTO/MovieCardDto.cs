using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies.Domain.DTO
{
    public record GenreDto(int Id, string Name);

    public class MovieCardDto
    {
        public int? MovieId { get; set; }     // your DB Id (if exists)
        public int? TmdbId { get; set; }      // TMDB id if from API
        public string Title { get; set; } = "";
        public int? ReleaseYear { get; set; }
        public string PosterUrl { get; set; } = "";
        public string RatingLabel { get; set; } = "";  // transformed label (Great/Good/etc.)
    }
}
