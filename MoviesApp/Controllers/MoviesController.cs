
/*
Student Name: Gopichand Bollipalli 
Student ID: 8981927
*/

using Microsoft.AspNetCore.Mvc;
using MoviesApp.DTOs;
using MoviesApp.Models;
using MoviesApp.Repositories;

namespace MoviesApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly IRepository _repo;

        public MoviesController(IRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public ActionResult<object> GetAll(int pageNumber = 1, int pageSize = 5)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 5;

            var totalRecords = _repo.GetTotalCount();
            var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            var movies = _repo.GetPaged(pageNumber, pageSize)
                .Select(m => new MovieReadDto
                {
                    Id = m.Id,
                    Title = m.Title,
                    ReleaseYear = m.ReleaseYear,
                    Genre = m.Genre,
                    ImgUrl = m.ImgUrl
                })
                .ToList();

            return Ok(new
            {
                pageNumber,
                pageSize,
                totalRecords,
                totalPages,
                data = movies
            });
        }

        [HttpGet("{id}")]
        public ActionResult<MovieReadDto> GetById(int id)
        {
            var movie = _repo.GetById(id);

            if (movie == null)
                return NotFound();

            var dto = new MovieReadDto
            {
                Id = movie.Id,
                Title = movie.Title,
                ReleaseYear = movie.ReleaseYear,
                Genre = movie.Genre,
                ImgUrl = movie.ImgUrl
            };

            return Ok(dto);
        }

        [HttpPost]
        public ActionResult<MovieReadDto> Create(MovieCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var movie = new Movie
            {
                Title = dto.Title,
                ReleaseYear = dto.ReleaseYear,
                Genre = dto.Genre,
                ImgUrl = dto.ImgUrl
            };

            _repo.Add(movie);
            _repo.Save();

            var readDto = new MovieReadDto
            {
                Id = movie.Id,
                Title = movie.Title,
                ReleaseYear = movie.ReleaseYear,
                Genre = movie.Genre,
                ImgUrl = movie.ImgUrl
            };

            return CreatedAtAction(nameof(GetById), new { id = movie.Id }, readDto);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, MovieUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingMovie = _repo.GetById(id);

            if (existingMovie == null)
                return NotFound();

            existingMovie.Title = dto.Title;
            existingMovie.ReleaseYear = dto.ReleaseYear;
            existingMovie.Genre = dto.Genre;
            existingMovie.ImgUrl = dto.ImgUrl;

            _repo.Update(existingMovie);
            _repo.Save();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var movie = _repo.GetById(id);

            if (movie == null)
                return NotFound();

            _repo.Delete(movie);
            _repo.Save();

            return NoContent();
        }
    }
}