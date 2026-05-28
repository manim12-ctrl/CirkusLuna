using Microsoft.AspNetCore.Mvc.RazorPages;
using CirkusLuna.Models;
using CirkusLuna.Repositories;

namespace CirkusLuna.Pages.Shows
{
    public class IndexModel : PageModel
    {
        public List<Show> Shows { get; set; }

        public string SearchCity { get; set; }

        public void OnGet(string searchCity)
        {
          


            ShowRepository repository = new ShowRepository();

            Show show1 = new Show(
                1,
                "Roskilde",
                DateTime.Now.AddDays(5)
            );

            Show show2 = new Show(
                2,
                "Odense",
                DateTime.Now.AddDays(10)
            );

            repository.Add(show1);
            repository.Add(show2);

            Shows = repository.GetAll();
            SearchCity = searchCity;

            if (!string.IsNullOrEmpty(searchCity))
            {
                Shows = repository.SearchByCity(searchCity);
            }
            else
            {
                Shows = repository.GetAll();
            }

        }
    }
}