using System.Data;

namespace Testing_project.Models
{
    // Een eenvoudig voorwerp in het spel
    public class Item
    {
      
        public string Id { get; }
        public string Weapon { get; }

        public Item(string id, string weapon)
        {
            Id = id ?? throw new ArgumentNullException(nameof(id));
            Weapon = weapon ?? throw new ArgumentNullException(nameof(weapon));
        }
        public override string ToString()
        {
            return $"{Id}: {Weapon}";
        }
    }
}