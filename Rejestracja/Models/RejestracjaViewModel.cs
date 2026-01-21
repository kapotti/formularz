using System.ComponentModel.DataAnnotations;

namespace Rejestracja.Models
{
    public class RejestracjaViewModel
    {
        [Required(ErrorMessage = "Proszę podać imię")]
        [MinLength(2, ErrorMessage = "Imię musi mieć co najmniej 2 znaki")]
        public string Imie { get; set; }

        [Required(ErrorMessage = "Proszę podać nazwisko")]
        [MinLength(2, ErrorMessage = "Nazwisko musi mieć co najmniej 2 znaki")]
        public string Nazwisko { get; set; }

        [Required(ErrorMessage = "Proszę podać adres e-mail")]
        [EmailAddress(ErrorMessage = "Proszę podać poprawny adres e-mail")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Proszę podać hasło")]
        [DataType(DataType.Password)]
        [RegularExpression(@"^(?=.*[0-9])(?=.*[a-z])(?=.*[A-Z]).{8,}$",
            ErrorMessage = "Hasło musi mieć min. 8 znaków, jedną cyfrę, jedną małą i jedną dużą literę")]
        public string Haslo { get; set; }

        [Required(ErrorMessage = "Proszę potwierdzić hasło")]
        [DataType(DataType.Password)]
        [Compare("Haslo", ErrorMessage = "Hasła muszą być takie same")]
        public string PotwierdzenieHasla { get; set; }

        [Phone(ErrorMessage = "Proszę podać poprawny numer telefonu")]
        [DataType(DataType.PhoneNumber)]
        public string Telefon { get; set; }

        [Range(11, 80, ErrorMessage = "Wiek musi być w przedziale 11–80 lat")]
        public int? Wiek { get; set; }

        [Required(ErrorMessage = "Proszę wybrać miasto")]
        public Miasto? Miasto { get; set; }
    }

    public enum Miasto
    {
        Warszawa = 1,
        Krakow = 2,
        Gdansk = 3,
        Poznan = 4,
        Wroclaw = 5
    }
}
