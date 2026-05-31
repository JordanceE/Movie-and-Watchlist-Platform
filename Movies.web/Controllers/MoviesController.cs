using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Movies.Domain.DomainModels;
using Movies.Service.Interface;
using Movies.Web.ViewModels;
using System.Security.Claims;

namespace Movies.Web.Controllers
{
    public class MoviesController : Controller
    {
        private readonly IMovieService _movieService;
        private readonly IReviewService _reviewService;
        private readonly IFavoriteService _favoriteService;
        private readonly IWatchlistService _watchlistService;
        private readonly ITmdbClient _tmdbService;

        public MoviesController(
            IMovieService movieService,
            IReviewService reviewService,
            IFavoriteService favoriteService,
            IWatchlistService watchlistService,
            ITmdbClient tmdbService)
        {
            _movieService = movieService;
            _reviewService = reviewService;
            _favoriteService = favoriteService;
            _watchlistService = watchlistService;
            _tmdbService = tmdbService;
        }

        // GET: /Movies?query=batman
        public async Task<IActionResult> Index(string? query, CancellationToken ct)
        {
            var vm = new MoviesIndexVm { Query = query };

            // 1) Local DB movies
            var localMovies = _movieService.GetAll(titleContains: null).ToList();
            foreach (var m in localMovies)
            {
                vm.Items.Add(new MovieListItemVm
                {
                    Source = MovieSource.Local,
                    LocalId = m.Id,
                    TmdbId = m.TmdbId,
                    Title = m.Title,
                    PosterUrl = m.PosterPath ?? "",              // adjust if your property is different
                    ReleaseYear = m.ReleaseDate?.Year,          // adjust if different
                    RatingText = "" // you can compute from reviews later if you want
                });
            }

            // 2) TMDB movies (only when searching)
            if (!string.IsNullOrWhiteSpace(query))
            {
                var tmdbCards = await _tmdbService.SearchMovieCardsAsync(query, ct);
                foreach (var c in tmdbCards)
                {
                    vm.Items.Add(new MovieListItemVm
                    {
                        Source = MovieSource.Tmdb,
                        TmdbId = c.TmdbId,
                        Title = c.Title,
                        PosterUrl = c.PosterUrl ?? "",
                        ReleaseYear = c.ReleaseYear,
                        RatingText = c.RatingLabel // or $"{c.VoteAverage:0.0}" if you have it
                    });
                }
            }

            return View(vm);
        }

        // GET: /Movies/Details?id=5  OR /Movies/Details?tmdbId=123
        public async Task<IActionResult> Details(int? id, int? tmdbId, CancellationToken ct)
        {
            if (id is null && tmdbId is null) return NotFound();

            var vm = new MovieDetailsVm();

            // Local details
            if (id is not null)
            {
                var movie = _movieService.GetById(id.Value);
                if (movie == null) return NotFound();

                vm.Source = MovieSource.Local;
                vm.LocalId = movie.Id;
                vm.TmdbId = movie.TmdbId;
                vm.Title = movie.Title;
                vm.Overview = movie.Overview;
                vm.ReleaseDate = movie.ReleaseDate;
                vm.PosterUrl = movie.PosterPath ?? "";
                vm.RatingText = "";

                var reviews = _reviewService.GetForMovie(movie.Id).ToList();
                vm.Reviews = reviews.Select(r => new MovieReviewVm
                {
                    Id = r.Id,
                    UserId = r.UserId,
                    Rating = r.Rating,
                    Comment = r.Comment
                }).ToList();

                return View(vm);
            }

            // TMDB details
            var details = await _tmdbService.GetMovieDetailsAsync(tmdbId!.Value, ct);
            if (details == null) return NotFound();

            vm.Source = MovieSource.Tmdb;
            vm.TmdbId = details.TmdbId;
            vm.Title = details.Title;
            vm.Overview = details.Overview;
            vm.ReleaseDate = details.ReleaseDate;
            vm.PosterUrl = details.PosterUrl ?? "";
            vm.RatingText = details.ExternalRating.ToString();
            vm.Genres = details.Genres?.Select(g => g.Name).ToList() ?? new List<string>();

            // Reviews are stored only for local movies (because your Review references MovieId).
            // If we already have a local movie linked to this TMDB id, show its reviews too:
            var localLinked = _movieService.GetAll().FirstOrDefault(m => m.TmdbId == details.TmdbId);
            if (localLinked != null)
            {
                vm.LocalId = localLinked.Id;
                var reviews = _reviewService.GetForMovie(localLinked.Id).ToList();
                vm.Reviews = reviews.Select(r => new MovieReviewVm
                {
                    Id = r.Id,
                    UserId = r.UserId,
                    Rating = r.Rating,
                    Comment = r.Comment
                }).ToList();
            }

            return View(vm);
        }

        // Only logged-in users can add to watchlist
        [Authorize]
        public async Task<IActionResult> AddToWatchlist(int? id, int? tmdbId, CancellationToken ct)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var localMovieId = await EnsureLocalMovieIdAsync(id, tmdbId, ct);
            _watchlistService.Add(userId, localMovieId);

            return RedirectToAction(nameof(Details), new { id = (int?)localMovieId });
        }

        [Authorize]
        public async Task<IActionResult> AddToFavorite(int? id, int? tmdbId, CancellationToken ct)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var localMovieId = await EnsureLocalMovieIdAsync(id, tmdbId, ct);
            _favoriteService.Add(userId, localMovieId);

            return RedirectToAction(nameof(Details), new { id = (int?)localMovieId });
        }

        // Admin: Add Movie
        [Authorize(Roles = "Admin")]
        public IActionResult Create() => View();

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Movie movie)
        {
            if (!ModelState.IsValid) return View(movie);

            _movieService.Create(movie);
            return RedirectToAction(nameof(Index));
        }

        // Admin: Edit Movie
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var movie = _movieService.GetById(id);
            if (movie == null) return NotFound();
            return View(movie);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Movie movie)
        {
            if (!ModelState.IsValid) return View(movie);

            _movieService.Update(movie);
            return RedirectToAction(nameof(Details), new { id = movie.Id });
        }

        // Admin: Delete Movie
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var movie = _movieService.GetById(id);
            if (movie == null) return NotFound();
            return View(movie);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _movieService.Delete(id);
            return RedirectToAction(nameof(Index));
        }

        // Admin: Delete Review
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteReview(int reviewId, int movieId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var review = _reviewService.GetById(reviewId);
            if (review == null) return NotFound();

            if (User.IsInRole("Admin"))
            {
                // admin can delete any review, so delete directly via repository-style:
                // easiest: call Delete with the owner’s id
                _reviewService.Delete(reviewId, review.UserId);
            }
            else
            {
                // normal user can delete only their review
                _reviewService.Delete(reviewId, userId);
            }

            return RedirectToAction(nameof(Details), new { id = movieId });
        }

        // --- Helper: ensure we have a local MovieId for DB relations ---
        private async Task<int> EnsureLocalMovieIdAsync(int? localId, int? tmdbId, CancellationToken ct)
        {
            if (localId is not null) return localId.Value;
            if (tmdbId is null) throw new InvalidOperationException("Movie id missing.");

            // If we already have a local movie linked to this TMDB movie, reuse it
            var existing = _movieService.GetAll().FirstOrDefault(m => m.TmdbId == tmdbId.Value);
            if (existing != null) return existing.Id;

            // Create a lightweight local record from TMDB details
            var details = await _tmdbService.GetMovieDetailsAsync(tmdbId.Value, ct);
            if (details == null) throw new InvalidOperationException("TMDB movie not found.");

            var movie = new Movie
            {
                Title = details.Title,
                Overview = details.Overview,
                ReleaseDate = details.ReleaseDate,
                PosterPath = details.PosterUrl,
                TmdbId = details.TmdbId
            };

            var created = _movieService.Create(movie);
            return created.Id;
        }
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(AddReviewVm vm, CancellationToken ct)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            // Ensure local movie exists (works for both local and TMDB)
            var localMovieId = await EnsureLocalMovieIdAsync(vm.LocalMovieId, vm.TmdbId, ct);

            _reviewService.AddOrUpdate(userId, localMovieId, vm.Rating, vm.Comment);

            return RedirectToAction(nameof(Details), new { id = localMovieId });
        }

        // Admin (or owner) edit page
        [Authorize]
        public IActionResult EditReview(int reviewId)
        {
            var review = _reviewService.GetById(reviewId);
            if (review == null) return NotFound();

            // owner OR admin can open
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            if (!User.IsInRole("Admin") && review.UserId != userId) return Forbid();

            var vm = new EditReviewVm
            {
                ReviewId = review.Id,
                MovieId = review.MovieId,
                Rating = review.Rating,
                Comment = review.Comment
            };

            return View(vm); // Views/Movies/EditReview.cshtml
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditReview(EditReviewVm vm)
        {
            var review = _reviewService.GetById(vm.ReviewId);
            if (review == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            if (User.IsInRole("Admin"))
            {
                _reviewService.UpdateAsAdmin(vm.ReviewId, vm.Rating, vm.Comment);
            }
            else
            {
                // owner: use AddOrUpdate (safe and simple)
                if (review.UserId != userId) return Forbid();
                _reviewService.AddOrUpdate(userId, review.MovieId, vm.Rating, vm.Comment);
            }

            return RedirectToAction(nameof(Details), new { id = review.MovieId });
        }

      
    }
}
