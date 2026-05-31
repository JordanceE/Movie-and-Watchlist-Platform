using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Movies.Domain.DTO;

namespace Movies.Service.Interface
{
    public interface ITmdbClient
    {
        Task<List<MovieCardDto>> SearchMovieCardsAsync(string query, CancellationToken ct = default);
        Task<MovieDetailsDto?> GetMovieDetailsAsync(int tmdbId, CancellationToken ct = default);
    }
}
