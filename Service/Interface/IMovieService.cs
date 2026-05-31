using Movies.Domain.DomainModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies.Service.Interface
{
    public interface IMovieService
    {
        // Local DB movies (your own movies, not TMDB)
        Movie Create(Movie movie, IEnumerable<int>? genreIds = null);
        Movie Update(Movie movie, IEnumerable<int>? genreIds = null);
        Movie Delete(int movieId);

        Movie? GetById(int id);
        IEnumerable<Movie> GetAll(string? titleContains = null);

        void SetGenres(int movieId, IEnumerable<int> genreIds);
    }
}
