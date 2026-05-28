namespace CirkusLuna.Models
{
    public class Reservation
    {
        public int Id { get; set; }

        public Customer Customer { get; set; }

        public Show Show { get; set; }

        public int NumberOfTickets { get; set; }

        public BilletType BilletType { get; set; }

        public Reservation(
            int id,
            Customer customer,
            Show show,
            int numberOfTickets,
            BilletType billetType)
        {
            Id = id;
            Customer = customer;
            Show = show;
            NumberOfTickets = numberOfTickets;
            BilletType = billetType;
        }

        public string GetReservationInfo()
        {
            return $"{Customer.Name} reserved {NumberOfTickets} tickets for {Show.City}";
        }
    }
}