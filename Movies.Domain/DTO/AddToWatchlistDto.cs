using Movies.Domain.DomainModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies.Domain.DTO
{
    public class AddToWatchlistDto
    {
        public int MovieId { get; set; }
        public WatchStatus Status { get; set; } = WatchStatus.Planned;
    }
}
