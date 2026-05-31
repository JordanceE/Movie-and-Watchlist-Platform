using Movies.Domain.DomainModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies.Service.Interface
{
    public interface IGenreService
    {
        Genre Create(Genre genre);
        Genre Update(Genre genre);
        Genre Delete(int id);

        Genre? GetById(int id);
        IEnumerable<Genre> GetAll();
    }
}
