using CirkusLuna.Models;
using CirkusLuna.Interfaces;

namespace CirkusLuna.Repositories
{
    public class ShowRepository : IRepository<Show>
    {
        private List<Show> shows;

        public ShowRepository()
        {
            shows = new List<Show>();
        }

        public void Add(Show show)
        {
            shows.Add(show);
        }

        public List<Show> GetAll()
        {
            return shows;
        }

        public Show GetById(int id)
        {
            foreach (Show show in shows)
            {
                if (show.Id == id)
                {
                    return show;
                }
            }

            return null;
        }

        public List<Show> SearchByCity(string city) // finder en show via city
        {
            List<Show> result = new List<Show>();

            foreach (Show show in shows)
            {
                if (show.City.ToLower() == city.ToLower())
                {
                    result.Add(show);
                }
            }

            return result;
        }
    
public List<Show> SortShowsByCity() // sortere byer alfabetisk 
        {
            for (int i = 0; i < shows.Count - 1; i++)  // går igennem listen af shows
            {
                for (int j = i + 1; j < shows.Count; j++) // sammenligner den nuværende show i med de resterende shows som her er j
                {
                    if (shows[i].City.CompareTo(shows[j].City) > 0) // // CompareTo sammenligner to string alfabetisk
                                                                    // hvis unicode > 0 så er rækkefølgen forkert osv.
                    {
                        Show temp = shows[i]; // midlertidig variabel for udskiftningen holder position [i]
                        shows[i] = shows[j]; // // showet fra position j flyttes til position i
                        shows[j] = temp;  //  showet som oprindeligt lå på position i sættes nu ind på position j
                    }
                }
            }

            return shows;
        } } }






    
