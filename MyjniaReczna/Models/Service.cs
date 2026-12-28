using System.ComponentModel.DataAnnotations;

namespace MyjniaReczna.Models
{
    public class Service
    {
        public int Id { get; set; }

        [Display(Name = "Nazwa")]
        [Required(ErrorMessage = "Podaj nazwę")]
        [StringLength(80, ErrorMessage = "Maksymalnie 80 znaków")]
        public string Name { get; set; } = "";

        [Display(Name = "Opis")]
        [Required(ErrorMessage = "Podaj opis")]
        [StringLength(500, ErrorMessage = "Maksymalnie 500 znaków")]
        public string Description { get; set; } = "";

        [Display(Name = "Cena (zł)")]
        [Range(1, 5000, ErrorMessage = "Cena musi być od 1 do 5000 zł")]
        public decimal Price { get; set; }

        [Display(Name = "Czas mycia (min)")]
        [Range(10, 480, ErrorMessage = "Czas musi być od 10 do 480 minut")]
        public int DurationMinutes { get; set; }

        [Display(Name = "Widoczna w ofercie")]
        public bool IsActive { get; set; } = true;

        public List<Reservation> Reservations { get; set; } = new();
    }
}
