
/*
Student Name: Gopichand Bollipalli 
Student ID: 8981927
*/


using System.ComponentModel.DataAnnotations;
using MoviesApp.Models;

namespace MoviesApp.DTOs
{
    public class MovieCreateDto
    {
        [Required(ErrorMessage = "Title is required.")]
        [TitleMustStartWithCapital(ErrorMessage = "Title must start with a capital letter.")]
        public string Title { get; set; } = string.Empty;

        [Range(1900, 2025, ErrorMessage = "ReleaseYear must be between 1900 and 2025.")]
        public int ReleaseYear { get; set; }

        [Required(ErrorMessage = "Genre is required.")]
        [AllowedGenres(new[] { "Action", "Comedy", "Drama", "Horror", "SciFi" },
            ErrorMessage = "Genre must be one of: Action, Comedy, Drama, Horror, SciFi.")]
        public string Genre { get; set; } = string.Empty;

        [Display(Name = "Image URL")]
        [Required(ErrorMessage = "Image URL is required.")]
        [Url(ErrorMessage = "Enter a valid URL.")]
        public string ImgUrl { get; set; } = string.Empty;
    }
}