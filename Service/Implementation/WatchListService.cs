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
    public class WatchlistService : IWatchlistService
    {
        private readonly IRepository<WatchlistItem> _watchRepo;

        public WatchlistService(IRepository<WatchlistItem> watchRepo)
        {
            _watchRepo = watchRepo;
        }

        public WatchlistItem Add(string userId, int movieId)
        {
            var existing = _watchRepo.Get(x => x, w => w.UserId == userId && w.MovieId == movieId);
            if (existing != null) return existing;

            return _watchRepo.Insert(new WatchlistItem
            {
                UserId = userId,
                MovieId = movieId,
                Status = WatchStatus.Planned,
                AddedAt = DateTime.UtcNow
            });
        }

        public void Remove(string userId, int movieId)
        {
            var existing = _watchRepo.Get(x => x, w => w.UserId == userId && w.MovieId == movieId);
            if (existing != null) _watchRepo.Delete(existing);
        }

        public void UpdateStatus(string userId, int movieId, WatchStatus status)
        {
            var item = _watchRepo.Get(x => x, w => w.UserId == userId && w.MovieId == movieId)
                ?? throw new InvalidOperationException("Movie not found in watchlist.");

            item.Status = status;
            _watchRepo.Update(item);
        }

        public void UpdateProgress(string userId, int movieId, int? progressMinutes)
        {
            if (progressMinutes is < 0) throw new ArgumentOutOfRangeException(nameof(progressMinutes));

            var item = _watchRepo.Get(x => x, w => w.UserId == userId && w.MovieId == movieId)
                ?? throw new InvalidOperationException("Movie not found in watchlist.");

            item.ProgressMinutes = progressMinutes;
            _watchRepo.Update(item);
        }

        public bool IsInWatchlist(string userId, int movieId) =>
            _watchRepo.Get(w => w.Id, w => w.UserId == userId && w.MovieId == movieId) != 0;

        public IEnumerable<WatchlistItem> GetUserWatchlist(string userId)
     => _watchRepo.GetAll(
         selector: x => x,
         predicate: w => w.UserId == userId,
         include: q => q.Include(w => w.Movie)
     );
        public void RemoveFromWatchlist(string userId, int movieId)
        {
            var item = _watchRepo.Get<WatchlistItem>(
                x => x,
                w => w.UserId == userId && w.MovieId == movieId
            );

            if (item != null)
                _watchRepo.Delete(item);
        }
    }
}
