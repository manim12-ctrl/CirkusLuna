using CirkusLuna.Models;
using CirkusLuna.Interfaces;

namespace CirkusLuna.Repositories
{
    public class CustomerRepository : IRepository<Customer>
    {
        private static List<Customer> customers = new List<Customer>();    

        public CustomerRepository()
        {
            customers = new List<Customer>();
        }

        public void Add(Customer customer)
        {
            customers.Add(customer);
        }

        public List<Customer> GetAll()
        {
            return customers;
        }

        public Customer GetById(int id)
        {
            foreach (Customer customer in customers)
            {
                if (customer.Id == id)
                {
                    return customer;
                }
            }

            return null;


        }

        public void Delete(int id) // gøre det muligt at slette en customer ved brug af Id
        {
            Customer customerToDelete = GetById(id);

            if (customerToDelete != null)
            {
                customers.Remove(customerToDelete);
            }
        }
    }
}