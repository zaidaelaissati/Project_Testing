using Testing_project.Models.Interfaces;

namespace Testing_project.Models;

public class Monsters
{
    public string Id { get; }
    public string Name { get; }
    private readonly Random random;
    public string RequiredWeapon { get; set; }


    public Monsters(string id, string name)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Name = name ?? throw new ArgumentNullException(nameof(name));
        RequiredWeapon = null;
           }


    public Monsters(string id, string name, string requiredWeapon)
    {
        Id = id;
        Name = name;
        RequiredWeapon = requiredWeapon;
    }

    public override string ToString()
    {
        return $"{Id}: {Name}";
    }

}