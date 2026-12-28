using System.ComponentModel.DataAnnotations;

namespace MyjniaReczna.ViewModels
{
    public class RegisterViewModel
    {
        [Display(Name = "Imię")]
        [Required(ErrorMessage = "Podaj imię")]
        [StringLength(50, ErrorMessage = "Maksymalnie 50 znaków")]
        public string FirstName { get; set; } = "";

        [Display(Name = "Nazwisko")]
        [Required(ErrorMessage = "Podaj nazwisko")]
        [StringLength(50, ErrorMessage = "Maksymalnie 50 znaków")]
        public string LastName { get; set; } = "";

        [Display(Name = "E-mail")]
        [Required(ErrorMessage = "Podaj e-mail")]
        [EmailAddress(ErrorMessage = "Niepoprawny adres e-mail")]
        public string Email { get; set; } = "";

        [Display(Name = "Hasło")]
        [Required(ErrorMessage = "Podaj hasło")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Hasło musi mieć minimum 8 znaków")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";

        [Display(Name = "Powtórz hasło")]
        [Required(ErrorMessage = "Powtórz hasło")]
        [Compare("Password", ErrorMessage = "Hasła nie są takie same")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = "";
    }
}
