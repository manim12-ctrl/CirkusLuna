using Microsoft.AspNetCore.Mvc.RazorPages;
using CirkusLuna.Models;

namespace CirkusLuna.Pages.Reservations
{
    public class IndexModel : PageModel
    {
        public List<Reservation> Reservations { get; set; }

        public void OnGet()
        {
            Customer customer1 = new Customer(
                1,
                "Ali",
                "ali@email.com",
                "12345678"
            );

            Show show1 = new Show(
                1,
                "Roskilde",
                DateTime.Now.AddDays(5)
            );

            Reservation reservation1 = new Reservation(
                1,
                customer1,
                show1,
                3,
                BilletType.Deluxe
            );

            Reservations = new List<Reservation>();

            Reservations.Add(reservation1);
        }
    }
}