using Movies.Domain.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Movies.Service.Interface;

namespace Movies.Service.Implementation
{
    public class TmdbClient : ITmdbClient
    {
        private readonly HttpClient _http;
        private static readonly JsonSerializerOptions _json = new() { PropertyNameCaseInsensitive = true };

        public TmdbClient(HttpClient http) => _http = http;

        public async Task<List<MovieCardDto>> SearchMovieCardsAsync(string query, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(query)) return new List<MovieCardDto>();

            using var resp = await _http.GetAsync($"search/movie?query={Uri.EscapeDataString(query)}", ct);
            resp.EnsureSuccessStatusCode();

            await using var stream = await resp.Content.ReadAsStreamAsync(ct);
            var tmdb = await JsonSerializer.DeserializeAsync<TmdbSearchResponse>(stream, _json, ct);

            return tmdb?.results?.Select(ToMovieCardDto).ToList() ?? new List<MovieCardDto>();
        }

        public async Task<MovieDetailsDto?> GetMovieDetailsAsync(int tmdbId, CancellationToken ct = default)
        {
            using var resp = await _http.GetAsync($"movie/{tmdbId}", ct);
            resp.EnsureSuccessStatusCode();

            await using var stream = await resp.Content.ReadAsStreamAsync(ct);
            var tmdb = await JsonSerializer.DeserializeAsync<TmdbMovieDetails>(stream, _json, ct);

            if (tmdb is null) return null;
            return ToMovieDetailsDto(tmdb);
        }

        // --- mapping ---
        private static MovieCardDto ToMovieCardDto(TmdbMovieResult m)
        {
            int? year = DateTime.TryParse(m.release_date, out var dt) ? dt.Year : null;

            return new MovieCardDto
            {
                TmdbId = m.id,
                Title = m.title,
                ReleaseYear = year,
                PosterUrl = string.IsNullOrWhiteSpace(m.poster_path) ? "" : $"https://image.tmdb.org/t/p/w500{m.poster_path}",
                RatingLabel = m.vote_average >= 7.5 ? "Great" : m.vote_average >= 6.0 ? "Good" : "Ok"
            };
        }

        private static MovieDetailsDto ToMovieDetailsDto(TmdbMovieDetails d)
        {
            DateTime? releaseDate = DateTime.TryParse(d.release_date, out var dt) ? dt : null;

            return new MovieDetailsDto
            {
                TmdbId = d.id,
                Title = d.title,
                Overview = d.overview,
                ReleaseDate = releaseDate,
                PosterUrl = string.IsNullOrWhiteSpace(d.poster_path) ? "" : $"https://image.tmdb.org/t/p/w500{d.poster_path}",
                ExternalRating = d.vote_average,
                Genres = d.genres?.Select(g => new GenreDto(g.id, g.name)).ToList()
         ?? new List<GenreDto>()
            };
        }
    }
}
