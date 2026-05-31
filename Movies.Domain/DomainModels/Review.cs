using Movies.Domain.Indentity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies.Domain.DomainModels
{
    public class Review : BaseEntity
    {

        public string UserId { get; set; } = null!;
        public MoviesIdentityUser User { get; set; } = null!;

        public int MovieId { get; set; }
        public Movie Movie { get; set; } = null!;
        [Range(1,10)]
        public int Rating { get; set; } // 1..10
        [MaxLength(1500)]
        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
