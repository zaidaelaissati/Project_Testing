using Testing_project.Models;
namespace Testing_project.Models
{
    public class Room
{
    public string Id;
    public string Name;
    public string Description;

    public bool IsDeadly = false;
    public bool IsWinRoom = false;
    public bool IsLocked = false;
    public string RequiredItemId = "";
    public bool HasMonster = false;
    public bool MonsterAlive = false;

    public Dictionary<Direction, Room> Exits = new Dictionary<Direction, Room>();
    public List<Item> Items = new List<Item>();

    public Room(string id, string name, string description)
    {
        Id = id;
        Name = name;
        Description = description;
    }

    public void AddExit(Direction dir, Room target)
    {
        Exits[dir] = target;
    }

    public void AddItem(Item item)
    {
        Items.Add(item);
    }

    public void RemoveItem(string id)
    {
        Item found = null;
        foreach (var i in Items)
        {
            if (i.Id == id)
            {
                found = i;
                break;
            }
        }
        if (found != null) Items.Remove(found);
    }

    public string Describe()
    {
        string text = "\n=== " + Name + " ===\n" + Description + "\n";

            if (Items.Count > 0)
            {
                text += "Items: ";
                foreach (var item in Items)
                {
                    text += item.weapon + " ";  // show the weapon name instead of the ID
                }
                text += "\n";
            }
            text += "Ga naar: ";
        foreach (var e in Exits.Keys)
        {
            text += e + " ";
        }
        text += "\n";
        return text;
    }
}
}