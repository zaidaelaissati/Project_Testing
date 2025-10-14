namespace Testing_project.Models
{
    // Een eenvoudig voorwerp in het spel
    public class Item
    {
        public string Id;
        public string Description;

        public Item(string id, string description)
        {
            Id = id;
            Description = description;
        }
    }
}
