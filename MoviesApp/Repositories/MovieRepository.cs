
/*
Student Name: Gopichand Bollipalli 
Student ID: 8981927
*/
using Microsoft.EntityFrameworkCore;
using MoviesApp.Data;
using MoviesApp.Models;

namespace MoviesApp.Repositories
{
    public class MovieRepository : IRepository
    {
        private readonly MoviesDbContext _db;

        public MovieRepository(MoviesDbContext db)
        {
            _db = db;
        }

        public IEnumerable<Movie> GetAll()
            => _db.Movies.AsNoTracking().OrderBy(m => m.Title).ToList();

        public Movie? GetById(int id)
            => _db.Movies.FirstOrDefault(m => m.Id == id);

        public void Add(Movie movie) => _db.Movies.Add(movie);

        public void Update(Movie movie) => _db.Movies.Update(movie);

        public void Delete(Movie movie) => _db.Movies.Remove(movie);

        public void Save() => _db.SaveChanges();
    }
}