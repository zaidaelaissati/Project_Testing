using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Testing_project.Models.Interfaces;

namespace Testing_project.Models
{
    public class ItemCatalog : IGetRandom
    {
        
        private readonly Random _random;
        public ItemCatalog()
        {
            _random = new Random(); 
        }

        private static List<Item> _items = new List<Item>
        {
            new Item("001", "Iron Sword"),
            new Item("002", "Wooden Bow"),
            new Item("003", "Steel Axe"),
            new Item("004", "Poison Dagger"),
            new Item("005", "Fire Staff")
        };

        public Item GetRandomItem()
        {
            int index = _random.Next(_items.Count);
            return _items[index];
        }
    }
}
