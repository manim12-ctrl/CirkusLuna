using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CirkusLuna.Models;
using CirkusLuna.Repositories;

namespace CirkusLuna.Pages.Customers
{
    public class IndexModel : PageModel
    {
        private static CustomerRepository repository =
            new CustomerRepository();

        public List<Customer> Customers { get; set; }

        [BindProperty]
        public Customer NewCustomer { get; set; }

        public void OnGet()
        {
            if (repository.GetAll().Count == 0)
            {
                repository.Add(new Customer(
                    1,
                    "Ali",
                    "ali@email.com",
                    "12345678"
                ));

                repository.Add(new Customer(
                    2,
                    "Sara",
                    "sara@email.com",
                    "87654321"
                ));
            }

            Customers = repository.GetAll();
        }

        public IActionResult OnPost()
        {
            int newId = repository.GetAll().Count + 1; // gør det muligt at tilføje en ny customer 

            NewCustomer.Id = newId;

            repository.Add(NewCustomer);

            return RedirectToPage();
        }
        public IActionResult OnPostDelete(int id)
        {
            repository.Delete(id);

            return RedirectToPage();
        }
    }
}