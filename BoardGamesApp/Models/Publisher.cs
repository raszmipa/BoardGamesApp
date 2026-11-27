using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace BoardGamesApp.Models
{
    public class Publisher
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Podaj nazwę wydawcy")]
        [StringLength(100)]
        [Display(Name = "Nazwa wydawcy")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Kraj")]
        public string? Country { get; set; }

        [Range(1800, 2100, ErrorMessage = "Podaj prawidłowy rok założenia")]
        [Display(Name = "Rok założenia")]
        public int? FoundedYear { get; set; }

        [Display(Name = "Strona WWW")]
        public string? Website { get; set; }

        [Display(Name = "Opis")]
        public string? Description { get; set; }

        [JsonIgnore]
        public ICollection<BoardGame> BoardGames { get; set; } = new List<BoardGame>();
    }
}