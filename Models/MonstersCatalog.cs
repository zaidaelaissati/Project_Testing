using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Testing_project.Models.Interfaces;

namespace Testing_project.Models
{
    public class MonstersCatalog : IGetRandomMonster
    {
        private readonly Random random;
    public MonstersCatalog()
        {
           random = new Random();
        }
        
    private static List<Monsters> monsters = new List<Monsters>
    {
        new Monsters("M01", "Goblin"),
        new Monsters("M02", "Orc"),
        new Monsters("M03", "Slime"),
        new Monsters("M04", "Dragon"),
        new Monsters("M05", "Skeleton")
    };
  public Monsters GetRandomMonster()
    {
        int index = random.Next(monsters.Count);
        return monsters[index];
    }

    }
}
