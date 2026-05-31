using Movies.Domain.Indentity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies.Domain.DomainModels
{
    public enum WatchStatus { Planned = 0, Watching = 1, Completed = 2, Dropped = 3 }

    public class WatchlistItem : BaseEntity
    {


        public string UserId { get; set; } = null!;
        public MoviesIdentityUser User { get; set; } = null!;

        public int MovieId { get; set; }
        public Movie Movie { get; set; } = null!;

        public WatchStatus Status { get; set; } = WatchStatus.Planned;
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;

        // optional progress fields
        public int? ProgressMinutes { get; set; }
    }
}
