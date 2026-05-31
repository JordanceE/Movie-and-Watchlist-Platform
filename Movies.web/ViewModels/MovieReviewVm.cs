namespace Movies.Web.ViewModels
{
    public class MovieReviewVm
    {
        public int Id { get; set; }
        public string UserId { get; set; } = "";
        public int Rating { get; set; }
        public string? Comment { get; set; }
    }
}
