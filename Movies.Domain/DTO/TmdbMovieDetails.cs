using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies.Domain.DTO
{
    public class TmdbMovieDetails
    {
        public int id { get; set; }
        public string title { get; set; } = "";
        public string? overview { get; set; }
        public string? poster_path { get; set; }
        public string? release_date { get; set; }
        public double vote_average { get; set; }
        public List<TmdbGenreItem> genres { get; set; } = new();
    }
}
