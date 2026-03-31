/*
Student Name: Gopichand Bollipalli 
Student ID: 8981927
*/


namespace MoviesApp.DTOs
{
    public class MovieReadDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int ReleaseYear { get; set; }
        public string Genre { get; set; } = string.Empty;
        public string ImgUrl { get; set; } = string.Empty;
    }
}