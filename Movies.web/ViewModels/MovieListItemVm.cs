namespace Movies.Web.ViewModels
{
    public enum MovieSource
    {
        Local = 0,
        Tmdb = 1
    }

    public class MovieListItemVm
    {
        public MovieSource Source { get; set; }

        // One of these will be set depending on the source
        public int? LocalId { get; set; }
        public int? TmdbId { get; set; }

        public string Title { get; set; } = "";
        public string PosterUrl { get; set; } = "";
        public string RatingText { get; set; } = ""; // e.g. "7.8" or "Great"
        public int? ReleaseYear { get; set; }
    }
}
