using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Movies.Domain.DomainModels;

namespace Movies.Domain.Indentity
{

    public class MoviesIdentityUser : IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }

        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<WatchlistItem> WatchlistItems { get; set; } = new List<WatchlistItem>();
        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    }
}
