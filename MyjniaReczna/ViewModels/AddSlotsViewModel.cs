using System.ComponentModel.DataAnnotations;

namespace MyjniaReczna.ViewModels
{
    public class AddSlotsViewModel
    {
        [Display(Name = "Dzień")]
        [Required(ErrorMessage = "Wybierz dzień")]
        [DataType(DataType.Date)]
        public DateTime? Date { get; set; }

        [Display(Name = "Od godziny")]
        [Required(ErrorMessage = "Podaj godzinę")]
        public TimeOnly? From { get; set; }

        [Display(Name = "Do godziny")]
        [Required(ErrorMessage = "Podaj godzinę")]
        public TimeOnly? To { get; set; }

        [Display(Name = "Długość terminu (min)")]
        [Range(10, 480, ErrorMessage = "Od 10 do 480 minut")]
        public int DurationMinutes { get; set; } = 120;
    }
}
