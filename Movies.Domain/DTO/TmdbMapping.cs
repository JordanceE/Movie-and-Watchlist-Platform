using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies.Domain.DTO
{
    public static class TmdbMapping
    {
        public static MovieCardDto ToCardDto(TmdbMovieResult m)
        {
            int? year = DateTime.TryParse(m.release_date, out var dt) ? dt.Year : null;

            return new MovieCardDto
            {
                MovieId = null, // not stored
                TmdbId = m.id,
                Title = m.title,
                ReleaseYear = year,
                PosterUrl = string.IsNullOrWhiteSpace(m.poster_path)
                    ? ""
                    : $"https://image.tmdb.org/t/p/w500{m.poster_path}",
                RatingLabel = m.vote_average >= 7.5 ? "Great" :
                              m.vote_average >= 6.0 ? "Good" : "Ok"
            };
        }
    }
}
