namespace CirkusLuna.Models
{
    public class Show
    {
        public int Id { get; set; }

        public string City { get; set; }

        public DateTime Date { get; set; }

        public List<Artist> Artists { get; set; } // list

        public Show(int id, string city, DateTime date)
        {
            Id = id;
            City = city;
            Date = date;

            Artists = new List<Artist>();
        }

        public void AddArtist(Artist artist)
        {
            Artists.Add(artist);
        }

        public string GetShowInfo()
        {
            return $"{City} - {Date}"; // giver dato og by for shows
        }
    }
}