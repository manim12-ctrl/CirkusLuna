using System;  // med interface kan alle repositores følge den samme struktur uden genbrug af kode
namespace CirkusLuna.Interfaces
{
    public interface IRepository<T> // kan bruge hver type
    {
        void Add(T item); // kan tilføje hver type

        List<T> GetAll(); // skaber en liste af objekter

        T GetById(int id); // finder et objekt vha Id	 

    }
}