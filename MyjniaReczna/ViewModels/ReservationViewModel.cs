using System.ComponentModel.DataAnnotations;

namespace MyjniaReczna.ViewModels
{
    public class ReservationViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Usługa")]
        [Required(ErrorMessage = "Wybierz usługę")]
        public int? ServiceId { get; set; }

        [Display(Name = "Dzień oddania auta")]
        [Required(ErrorMessage = "Wybierz dzień")]
        [DataType(DataType.Date)]
        public DateTime? Date { get; set; }

        [Display(Name = "Godzina oddania auta")]
        [Required(ErrorMessage = "Wybierz godzinę")]
        public int? TimeSlotId { get; set; }

        [Display(Name = "Numer rejestracyjny")]
        [Required(ErrorMessage = "Podaj numer rejestracyjny")]
        [RegularExpression("^[A-Za-z0-9 ]{4,10}$", ErrorMessage = "Od 4 do 10 liter i cyfr, np. SG 12345")]
        public string LicensePlate { get; set; } = "";

        [Display(Name = "Marka i model")]
        [Required(ErrorMessage = "Podaj markę i model")]
        [StringLength(60, ErrorMessage = "Maksymalnie 60 znaków")]
        public string CarModel { get; set; } = "";

        [Display(Name = "Uwagi")]
        [StringLength(300, ErrorMessage = "Maksymalnie 300 znaków")]
        public string? Notes { get; set; }
    }
}
