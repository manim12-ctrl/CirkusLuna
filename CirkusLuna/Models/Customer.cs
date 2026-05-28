using System;

namespace CirkusLuna.Models
{

    public class Customer : Person  // arv fra Person klassen
    {
        public string PhoneNumber { get; set; }
        public Customer()
{
}

        public Customer(int id, string name, string email, string phoneNumber) : base(id, name, email) // +konstruktør fra Person klassen
        {
            PhoneNumber = phoneNumber;
        }



    public override string GetInfo()
        {
            return base.GetInfo() + $" - {PhoneNumber}";  // tilføjer Phonenumber til GetInfo metoden 
        }
    }
}