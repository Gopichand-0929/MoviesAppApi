
/*
Student Name: Gopichand Bollipalli 
Student ID: 8981927
*/
using MoviesApp.Models;

namespace MoviesApp.Repositories
{
    public interface IRepository
    {
        IEnumerable<Movie> GetAll();
        Movie? GetById(int id);
        void Add(Movie movie);
        void Update(Movie movie);
        void Delete(Movie movie);
        void Save();
    }
}