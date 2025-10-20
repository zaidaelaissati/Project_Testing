namespace Testing_project.Models;

public class Monsters
{
    private static List<Monsters> monsters = new List<Monsters>
    {
        new Monsters("M01", "Goblin"),
        new Monsters("M02", "Orc"),
        new Monsters("M03", "Slime"),
        new Monsters("M04", "Dragon"),
        new Monsters("M05", "Skeleton")
    };

    public string Id;
    public string Name;

    public Monsters(string id, string name)
    {
        Id = id;
        Name = name;
    }
    
    public static Monsters GetRandomMonster()
    {
        Random random = new Random();
        int index = random.Next(monsters.Count);
        return monsters[index];
    }
}