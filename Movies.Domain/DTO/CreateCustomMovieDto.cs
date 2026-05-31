using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies.Domain.DTO
{
    public class CreateCustomMovieDto
    {
        public string Title { get; set; } = null!;
        public string? Overview { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public string? PosterUrlOrPath { get; set; }
        public List<int> GenreIds { get; set; } = new();
    }
}
