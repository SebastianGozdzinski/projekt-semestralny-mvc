using System.Net;
using System.Net.Mail;
using MyjniaReczna.Models;

namespace MyjniaReczna.Services
{
    public class EmailService
    {
        private readonly IConfiguration _config;
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration config, IWebHostEnvironment env, ILogger<EmailService> logger)
        {
            _config = config;
            _env = env;
            _logger = logger;
        }

        public async Task SendReservationEmail(Reservation reservation, string email)
        {
            string subject = "Rezerwacja przyjęta";
            string text = "Twoja rezerwacja czeka na zatwierdzenie.";

            if (reservation.Status == ReservationStatus.Approved)
            {
                subject = "Rezerwacja zatwierdzona";
                text = "Twoja rezerwacja została zatwierdzona. Prosimy oddać auto o wybranej godzinie.";
            }
            else if (reservation.Status == ReservationStatus.Rejected)
            {
                subject = "Rezerwacja odrzucona";
                text = "Twoja rezerwacja została odrzucona. Prosimy wybrać inny termin.";
            }
            else if (reservation.Status == ReservationStatus.Cancelled)
            {
                subject = "Rezerwacja anulowana";
                text = "Twoja rezerwacja została anulowana.";
            }

            string body = text + "\n\n" +
                "Usługa: " + reservation.Service.Name + "\n" +
                "Oddanie auta: " + reservation.Date.ToString("dd.MM.yyyy HH:mm") + "\n" +
                "Odbiór auta około: " + reservation.Date.AddMinutes(reservation.Service.DurationMinutes).ToString("HH:mm") + "\n" +
                "Samochód: " + reservation.CarModel + ", " + reservation.LicensePlate + "\n" +
                "Cena: " + reservation.Price.ToString("0.00") + " zł\n\n" +
                "Myjnia Ręczna";

            try
            {
                using var client = CreateClient();
                using var message = new MailMessage(_config["Mail:From"]!, email, subject, body);
                await client.SendMailAsync(message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Nie udało się wysłać maila");
            }
        }

        private SmtpClient CreateClient()
        {
            var client = new SmtpClient();
            string? host = _config["Mail:Host"];

            if (string.IsNullOrEmpty(host))
            {
                string folder = Path.Combine(_env.ContentRootPath, _config["Mail:Folder"]!);
                Directory.CreateDirectory(folder);
                client.DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory;
                client.PickupDirectoryLocation = folder;
            }
            else
            {
                client.Host = host;
                client.Port = _config.GetValue<int>("Mail:Port");
                client.EnableSsl = true;
                client.Credentials = new NetworkCredential(_config["Mail:User"], _config["Mail:Password"]);
            }

            return client;
        }
    }
}
