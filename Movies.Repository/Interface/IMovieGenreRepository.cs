using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies.Repository.Interface
{
    public interface IMovieGenreRepository
    {
        void ReplaceMovieGenres(int movieId, IEnumerable<int> genreIds);
        IEnumerable<int> GetGenreIdsForMovie(int movieId);
    }
}
