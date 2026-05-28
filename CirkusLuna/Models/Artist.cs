namespace CirkusLuna.Models
{
    public class Artist : Person  // arv fra Person klassen
    {
        public string ActType { get; set; }

        public Artist(int id, string name, string email, string actType)
            : base(id, name, email)  // konstruktør fra Person klassen
        {
            ActType = actType;   
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $" - {ActType}"; // tilføjer ActType til GetInfo metoden
        }
    }
}