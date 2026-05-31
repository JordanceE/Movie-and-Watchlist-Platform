using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies.Domain.DTO
{
    public class CreateReviewDto
    {
        public int MovieId { get; set; }
        public int Rating { get; set; }   // validate 1..10
        public string? Comment { get; set; }
    }
}
