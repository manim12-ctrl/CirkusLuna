using System;

namespace CirkusLuna.Models
{
    public class Person  // klasse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }

        public Person()
        {
        }

        public Person(int id, string name, string email) // konstruktør
        {
            Id = id;
         Name = name;
		 Email = email;


        }

        public virtual string GetInfo() // metode
        {
            return $"{Id} - {Name} - {Email}";



        }
    } }