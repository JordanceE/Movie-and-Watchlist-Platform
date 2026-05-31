using Microsoft.EntityFrameworkCore;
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
    public class FavoriteService : IFavoriteService
    {
        private readonly IRepository<Favorite> _favRepo;

        public FavoriteService(IRepository<Favorite> favRepo)
        {
            _favRepo = favRepo;
        }

        public Favorite Add(string userId, int movieId)
        {
            var existing = _favRepo.Get(x => x, f => f.UserId == userId && f.MovieId == movieId);
            if (existing != null) return existing;

            return _favRepo.Insert(new Favorite { UserId = userId, MovieId = movieId });
        }

        public void Remove(string userId, int movieId)
        {
            var existing = _favRepo.Get(x => x, f => f.UserId == userId && f.MovieId == movieId);
            if (existing != null) _favRepo.Delete(existing);
        }

        public bool IsFavorite(string userId, int movieId)
            => _favRepo.Get(f => f.Id, f => f.UserId == userId && f.MovieId == movieId) != 0;

        public IEnumerable<Favorite> GetUserFavorites(string userId)
        => _favRepo.GetAll(
        selector: x => x,
        predicate: f => f.UserId == userId,
        include: q => q.Include(f => f.Movie)
    );
        public void RemoveFavorite(string userId, int movieId)
        {
            var fav = _favRepo.Get<Favorite>(
                x => x,
                f => f.UserId == userId && f.MovieId == movieId
            );

            if (fav != null)
                _favRepo.Delete(fav);
        }
    }
}
