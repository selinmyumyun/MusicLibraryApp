using System.ComponentModel.DataAnnotations;

namespace MusicLibraryApp.Domain.Entities
{
    public class Song
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Заглавието на песента е задължително!")]
        [StringLength(100, ErrorMessage = "Заглавието не може да бъде по-дълго от {1} символа.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Името на изпълнителя е задължително!")]
        [StringLength(100, ErrorMessage = "Името на изпълнителя не може да бъде по-дълго от {1} символа.")]
        public string Artist { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Жанрът не може да бъде по-дълго от {1} символа.")]
        [RegularExpression(@"^[a-zA-Zа-яА-Я\s-]+$", ErrorMessage = "Жанрът може да съдържа само букви!")]
        public string Genre { get; set; } = string.Empty;

        [Range(1, 3600, ErrorMessage = "Времетраенето трябва да бъде между {1} и {2} секунди.")]
        public int DurationInSeconds { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
