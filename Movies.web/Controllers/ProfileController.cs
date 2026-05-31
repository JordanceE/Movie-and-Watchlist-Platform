using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Movies.Service.Interface;
using Movies.Web.ViewModels;
using System.Security.Claims;

namespace Movies.Web.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly IFavoriteService _favoriteService;
        private readonly IWatchlistService _watchlistService;

        public ProfileController(IFavoriteService favoriteService, IWatchlistService watchlistService)
        {
            _favoriteService = favoriteService;
            _watchlistService = watchlistService;
        }

        public IActionResult Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            // These method names might differ in your project
            // Adjust to match your services
            var favorites = _favoriteService.GetUserFavorites(userId);
            var watchlist = _watchlistService.GetUserWatchlist(userId);

            var vm = new ProfileVm
            {
                FavoriteMovies = favorites.Select(f => new MovieCardVm
                {
                    LocalId = f.MovieId,
                    Title = f.Movie.Title,
                    PosterUrl = f.Movie.PosterPath ?? "",
                    RatingText = f.Movie.TmdbRating != null ? f.Movie.TmdbRating.ToString() : ""
                }).ToList(),

                WatchlistMovies = watchlist.Select(w => new MovieCardVm
                {
                    LocalId = w.MovieId,
                    Title = w.Movie.Title,
                    PosterUrl = w.Movie.PosterPath ?? "",
                    RatingText = w.Movie.TmdbRating != null ? w.Movie.TmdbRating.ToString() : "",
                    WatchStatus = w.Status.ToString()
                }).ToList()
            };

            return View(vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveFavorite(int localId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            _favoriteService.RemoveFavorite(userId, localId);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveWatchlist(int localId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            _watchlistService.RemoveFromWatchlist(userId, localId);
            return RedirectToAction(nameof(Index));
        }
    }

}
