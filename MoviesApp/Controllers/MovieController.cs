
/*
Student Name: Gopichand Bollipalli 
Student ID: 8981927
*/

using Microsoft.AspNetCore.Mvc;
using MoviesApp.Models;
using MoviesApp.Repositories;

namespace MoviesApp.Controllers
{
    public class MovieController : Controller
    {
        private readonly IRepository _repo;

        private static readonly List<string> AllowedGenres = new()
        {
            "Action", "Comedy", "Drama", "Horror", "SciFi"
        };

        public MovieController(IRepository repo)
        {
            _repo = repo;
        }

        public IActionResult Index()
        {
            return View(_repo.GetAll());
        }

        public IActionResult Details(int id)
        {
            var movie = _repo.GetById(id);
            if (movie == null) return NotFound();
            return View(movie);
        }

        public IActionResult Create()
        {
            ViewBag.Genres = AllowedGenres;
            return View(new Movie());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Movie movie)
        {
            ViewBag.Genres = AllowedGenres;

            if (!ModelState.IsValid)
                return View(movie);

            _repo.Add(movie);
            _repo.Save();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var movie = _repo.GetById(id);
            if (movie == null) return NotFound();

            ViewBag.Genres = AllowedGenres;
            return View(movie);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Movie movie)
        {
            ViewBag.Genres = AllowedGenres;

            if (id != movie.Id) return BadRequest();

            if (!ModelState.IsValid)
                return View(movie);

            _repo.Update(movie);
            _repo.Save();
            return RedirectToAction(nameof(Index));
        }

        // Delete confirmation page
        public IActionResult Delete(int id)
        {
            var movie = _repo.GetById(id);
            if (movie == null) return NotFound();
            return View(movie);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var movie = _repo.GetById(id);
            if (movie == null) return NotFound();

            _repo.Delete(movie);
            _repo.Save();
            return RedirectToAction(nameof(Index));
        }
    }
}