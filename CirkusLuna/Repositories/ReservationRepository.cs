using CirkusLuna.Models;
using CirkusLuna.Interfaces;

namespace CirkusLuna.Repositories
{
    public class ReservationRepository : IRepository<Reservation> // arver reglerne fra IRepository T=Reservation her
    {
        private Dictionary<int, Reservation> reservations; // dictionary Type Reservation klassen key= integer

        public ReservationRepository()
        {
            reservations = new Dictionary<int, Reservation>(); // tom dictionary
        }

        public void Add(Reservation reservation)
        {
            reservations.Add(reservation.Id, reservation); // her er Id fra Reservation klassen brugt 
                                                           // som en key reservations dictionary kan lade sige gøre fordi begge er integers
                                                           // selve reservation er valuen  indeholder alle properties fra Reservation klassen
        }

        public List<Reservation> GetAll()
        {
            return reservations.Values.ToList(); // konverterer reservation objekterne til lister
        }

        public Reservation GetById(int id)
        {
            return reservations[id];
        }
    }
}