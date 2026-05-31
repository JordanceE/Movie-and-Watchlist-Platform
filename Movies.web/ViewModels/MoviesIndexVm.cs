namespace Movies.Web.ViewModels
{
    public class MoviesIndexVm
    {
        public string? Query { get; set; }
        public List<MovieListItemVm> Items { get; set; } = new();
    }
}
