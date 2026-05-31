using Movies.Domain.DomainModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies.Service.Interface
{

    public interface IWatchlistService
    {
        WatchlistItem Add(string userId, int movieId);
        void Remove(string userId, int movieId);

        void UpdateStatus(string userId, int movieId, WatchStatus status);
        void UpdateProgress(string userId, int movieId, int? progressMinutes);

        bool IsInWatchlist(string userId, int movieId);
        IEnumerable<WatchlistItem> GetUserWatchlist(string userId);
        void RemoveFromWatchlist(string userId, int movieId);
    }
}
