namespace Testing_project.Models
{
    // Een eenvoudig voorwerp in het spel
    public class Item
    {
        private static List<Item> items = new List<Item>
        {
            new Item("001", "Iron Sword"),
            new Item("002", "Wooden Bow"),
            new Item("003", "Steel Axe"),
            new Item("004", "Poison Dagger"),
            new Item("005", "Fire Staff")
        };

        public string Id;
        public string weapon;

        public Item(string id, string weapon)
        {
            Id = id;
            this.weapon = weapon;
        }
        
        public static Item GetRandomItem()
        {
            Random random = new Random();
            int index = random.Next(items.Count);
            return items[index];
        }
    }
}