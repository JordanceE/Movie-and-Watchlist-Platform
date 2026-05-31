using Movies.Domain.DomainModels;
using Movies.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies.Repository.Implementation
{
    public class MovieGenreRepository : IMovieGenreRepository
    {
        private readonly ApplicationDbContext _context;

        public MovieGenreRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public void ReplaceMovieGenres(int movieId, IEnumerable<int> genreIds)
        {
            var ids = genreIds.Distinct().ToList();

            var existing = _context.MovieGenres.Where(mg => mg.MovieId == movieId);
            _context.MovieGenres.RemoveRange(existing);

            foreach (var gid in ids)
            {
                _context.MovieGenres.Add(new MovieGenre { MovieId = movieId, GenreId = gid });
            }

            _context.SaveChanges();
        }

        public IEnumerable<int> GetGenreIdsForMovie(int movieId)
        {
            return _context.MovieGenres
                .Where(mg => mg.MovieId == movieId)
                .Select(mg => mg.GenreId)
                .ToList();
        }
    }
}
