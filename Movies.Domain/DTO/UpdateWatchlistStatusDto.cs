using Movies.Domain.DomainModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies.Domain.DTO
{
    public class UpdateWatchlistStatusDto
    {
        public WatchStatus Status { get; set; }
    }
}
