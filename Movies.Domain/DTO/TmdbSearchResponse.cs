using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies.Domain.DTO
{
    public class TmdbSearchResponse
    {
        public int page { get; set; }
        public List<TmdbMovieResult> results { get; set; } = new();
        public int total_pages { get; set; }
        public int total_results { get; set; }
    }
}
