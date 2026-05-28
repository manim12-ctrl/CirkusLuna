using CirkusLuna.Models;

namespace CirkusLuna.Services
{
    public class ReservationService
    {
        public void ValidateReservation(Reservation reservation) 
        {
            if (reservation.NumberOfTickets > 150)
            {
                throw new Exception("Too many tickets. Maximum is 150.");
            }

            if (reservation.Show.Date < DateTime.Now)
            {
                throw new Exception("Cannot reserve tickets for past shows.");
            }
        }
    }
}