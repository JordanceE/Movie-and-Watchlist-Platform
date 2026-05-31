namespace Movies.Web.ViewModels
{
    public class EditReviewVm
    {
        public int ReviewId { get; set; }
        public int MovieId { get; set; }

        public int Rating { get; set; }
        public string? Comment { get; set; }
    }
}
