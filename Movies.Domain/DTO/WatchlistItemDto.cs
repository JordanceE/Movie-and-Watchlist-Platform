using Movies.Domain.DomainModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies.Domain.DTO
{
    public class WatchlistItemDto
    {
        public int Id { get; set; }
        public int MovieId { get; set; }
        public string Title { get; set; } = "";
        public string PosterUrl { get; set; } = "";
        public WatchStatus Status { get; set; }
        public DateTime AddedAt { get; set; }
    }
}
