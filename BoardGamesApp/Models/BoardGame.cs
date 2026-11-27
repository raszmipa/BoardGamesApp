using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace BoardGamesApp.Models
{
    public class BoardGame
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Podaj tytuł gry")]
        [StringLength(100)]
        [Display(Name = "Tytuł gry")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Podaj główną mechanikę")]
        [Display(Name = "Mechanika")]
        public string Mechanic { get; set; } = string.Empty;

        [Range(1900, 2100, ErrorMessage = "Podaj prawidłowy rok wydania")]
        [Display(Name = "Rok wydania")]
        public int ReleaseYear { get; set; }

        [Range(0, 10, ErrorMessage = "Ocena musi być od 0 do 10")]
        [Display(Name = "Ocena")]
        public decimal Rating { get; set; }

        [Display(Name = "Opis gry")]
        public string? Description { get; set; }

        public int? PublisherId { get; set; }

        [JsonIgnore]
        public Publisher? Publisher { get; set; }
    }
}