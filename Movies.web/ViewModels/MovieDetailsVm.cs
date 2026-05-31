namespace Movies.Web.ViewModels
{
    public class MovieDetailsVm
    {
        public MovieSource Source { get; set; }

        public int? LocalId { get; set; }
        public int? TmdbId { get; set; }

        public string Title { get; set; } = "";
        public string? Overview { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public string PosterUrl { get; set; } = "";
        public string RatingText { get; set; } = "";

        public List<string> Genres { get; set; } = new();

        public List<MovieReviewVm> Reviews { get; set; } = new();
    }
}
