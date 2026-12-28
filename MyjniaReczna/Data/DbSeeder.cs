using Microsoft.AspNetCore.Identity;
using MyjniaReczna.Models;

namespace MyjniaReczna.Data
{
    public class DbSeeder
    {
        public static async Task SeedAsync(AppDbContext context, UserManager<AppUser> userManager)
        {
            if (context.Users.Any())
            {
                return;
            }

            await AddUser(userManager, "admin@myjnia.test", "Anna", "Nowak", "Admin");
            var client = await AddUser(userManager, "sebastian@myjnia.test", "Sebastian", "Goździński", "User");
            var client2 = await AddUser(userManager, "jan@myjnia.test", "Jan", "Kowalski", "User");

            for (int i = -7; i <= 14; i++)
            {
                var day = DateTime.Today.AddDays(i);
                if (day.DayOfWeek == DayOfWeek.Sunday)
                {
                    continue;
                }

                context.TimeSlots.Add(new TimeSlot { StartsAt = day.AddHours(8), DurationMinutes = 120 });
                context.TimeSlots.Add(new TimeSlot { StartsAt = day.AddHours(10), DurationMinutes = 120 });
                context.TimeSlots.Add(new TimeSlot { StartsAt = day.AddHours(12), DurationMinutes = 180 });
                context.TimeSlots.Add(new TimeSlot { StartsAt = day.AddHours(15), DurationMinutes = 180 });
            }
            await context.SaveChangesAsync();

            var services = context.Services.OrderBy(s => s.Id).ToList();
            var tomorrow = DateTime.Today.AddDays(1);
            var oldSlots = context.TimeSlots.Where(t => t.StartsAt < tomorrow).OrderBy(t => t.StartsAt).ToList();
            var newSlots = context.TimeSlots.Where(t => t.StartsAt >= tomorrow).OrderBy(t => t.StartsAt).ToList();

            for (int i = 0; i < oldSlots.Count; i += 2)
            {
                string car = i % 4 == 0 ? "Subaru Impreza" : "Ford Focus";
                string plate = i % 4 == 0 ? "SG710EM" : "SG6006Y";
                AddReservation(context, client, services[i % 3], oldSlots[i], ReservationStatus.Approved, car, plate);
            }

            AddReservation(context, client, services[2], newSlots[1], ReservationStatus.Approved, "Subaru Impreza", "SG710EM");
            AddReservation(context, client, services[4], newSlots[2], ReservationStatus.Pending, "Ford Focus", "SG6006Y");
            AddReservation(context, client, services[3], newSlots[5], ReservationStatus.Pending, "Subaru Impreza", "SG710EM");
            AddReservation(context, client, services[0], newSlots[8], ReservationStatus.Approved, "Ford Focus", "SG6006Y");

            AddReservation(context, client2, services[0], oldSlots[1], ReservationStatus.Approved, "Opel Astra", "SG4821K");
            AddReservation(context, client2, services[2], newSlots[4], ReservationStatus.Approved, "Opel Astra", "SG4821K");
            AddReservation(context, client2, services[1], newSlots[9], ReservationStatus.Pending, "Opel Astra", "SG4821K");
            await context.SaveChangesAsync();
        }

        private static async Task<AppUser> AddUser(UserManager<AppUser> userManager, string email, string firstName, string lastName, string role)
        {
            var user = new AppUser { UserName = email, Email = email, FirstName = firstName, LastName = lastName };
            await userManager.CreateAsync(user, "Haslo123");
            await userManager.AddToRoleAsync(user, role);
            return user;
        }

        private static void AddReservation(AppDbContext context, AppUser user, Service service, TimeSlot slot, ReservationStatus status, string car, string plate)
        {
            context.Reservations.Add(new Reservation
            {
                UserId = user.Id,
                ServiceId = service.Id,
                TimeSlotId = slot.Id,
                Date = slot.StartsAt,
                Price = service.Price,
                Status = status,
                LicensePlate = plate,
                CarModel = car,
                CreatedAt = slot.StartsAt.AddDays(-2)
            });
        }
    }
}
