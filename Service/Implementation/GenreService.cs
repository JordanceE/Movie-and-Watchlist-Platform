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
    public class GenreService : IGenreService
    {
        private readonly IRepository<Genre> _genreRepo;

        public GenreService(IRepository<Genre> genreRepo)
        {
            _genreRepo = genreRepo;
        }

        public Genre Create(Genre genre) => _genreRepo.Insert(genre);
        public Genre Update(Genre genre) => _genreRepo.Update(genre);

        public Genre Delete(int id)
        {
            var g = GetById(id) ?? throw new InvalidOperationException("Genre not found.");
            return _genreRepo.Delete(g);
        }

        public Genre? GetById(int id) =>
            _genreRepo.Get(x => x, x => x.Id == id);

        public IEnumerable<Genre> GetAll() =>
            _genreRepo.GetAll(x => x);
    }
}
