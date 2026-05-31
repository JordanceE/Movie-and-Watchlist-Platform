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
    public class MovieService : IMovieService
    {
        private readonly IRepository<Movie> _movieRepo;
        private readonly IRepository<Genre> _genreRepo;
        private readonly IMovieGenreRepository _movieGenreRepo;

        public MovieService(
            IRepository<Movie> movieRepo,
            IRepository<Genre> genreRepo,
            IMovieGenreRepository movieGenreRepo)
        {
            _movieRepo = movieRepo;
            _genreRepo = genreRepo;
            _movieGenreRepo = movieGenreRepo;
        }

        public Movie Create(Movie movie, IEnumerable<int>? genreIds = null)
        {
            var created = _movieRepo.Insert(movie);

            if (genreIds != null)
                SetGenres(created.Id, genreIds);

            return created;
        }

        public Movie Update(Movie movie, IEnumerable<int>? genreIds = null)
        {
            var updated = _movieRepo.Update(movie);

            if (genreIds != null)
                SetGenres(updated.Id, genreIds);

            return updated;
        }

        public Movie Delete(int movieId)
        {
            var movie = GetById(movieId) ?? throw new InvalidOperationException("Movie not found.");
            return _movieRepo.Delete(movie);
        }

        public Movie? GetById(int id)
        {
            // Include is optional; do it when you need it.
            return _movieRepo.Get(
                selector: x => x,
                predicate: x => x.Id == id
            );
        }

        public IEnumerable<Movie> GetAll(string? titleContains = null)
        {
            return _movieRepo.GetAll(
                selector: x => x,
                predicate: string.IsNullOrWhiteSpace(titleContains) ? null : m => m.Title.Contains(titleContains)
            );
        }

        public void SetGenres(int movieId, IEnumerable<int> genreIds)
        {
            var exists = _movieRepo.Get(m => m.Id, m => m.Id == movieId) != 0;
            if (!exists) throw new InvalidOperationException("Movie not found.");

            var ids = genreIds.Distinct().ToList();

            // Validate genres exist
            var existing = _genreRepo.GetAll(g => g.Id, g => ids.Contains(g.Id)).ToHashSet();
            var missing = ids.Where(id => !existing.Contains(id)).ToList();
            if (missing.Count > 0) throw new InvalidOperationException("Some genres do not exist.");

            _movieGenreRepo.ReplaceMovieGenres(movieId, ids);
        }
    }
}
