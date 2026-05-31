namespace Movies.Web.ViewModels
{
    public class AddReviewVm
    {
        public int? LocalMovieId { get; set; }
        public int? TmdbId { get; set; }

        public int Rating { get; set; } = 8;
        public string? Comment { get; set; }
    }
}
