
/*
Student Name: Gopichand Bollipalli 
Student ID: 8981927
*/

using System.ComponentModel.DataAnnotations;

namespace MoviesApp.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [TitleMustStartWithCapital(ErrorMessage = "Title must start with a capital letter.")]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "Release Year")]
        [Range(1900, 2025, ErrorMessage = "Release Year must be between 1900 and 2025.")]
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

    public sealed class TitleMustStartWithCapitalAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var title = value as string;
            if (string.IsNullOrWhiteSpace(title)) return ValidationResult.Success;

            return char.IsUpper(title.Trim()[0])
                ? ValidationResult.Success
                : new ValidationResult(ErrorMessage);
        }
    }

    public sealed class AllowedGenresAttribute : ValidationAttribute
    {
        private readonly HashSet<string> _allowed;

        public AllowedGenresAttribute(string[] allowed)
        {
            _allowed = new HashSet<string>(allowed, StringComparer.OrdinalIgnoreCase);
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var genre = value as string;
            if (string.IsNullOrWhiteSpace(genre)) return ValidationResult.Success;

            return _allowed.Contains(genre.Trim())
                ? ValidationResult.Success
                : new ValidationResult(ErrorMessage);
        }
    }
}