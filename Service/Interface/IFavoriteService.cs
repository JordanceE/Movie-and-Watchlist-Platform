using Movies.Domain.DomainModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies.Service.Interface
{
    public interface IFavoriteService
    {
        Favorite Add(string userId, int movieId);
        void Remove(string userId, int movieId);

        bool IsFavorite(string userId, int movieId);
        IEnumerable<Favorite> GetUserFavorites(string userId);
        void RemoveFavorite(string userId, int movieId);
    }
}
