using System;
using System.Collections.Generic;

namespace Testing_project.Models
{
    // Maakt de kamers en verbindingen aan
    public static class GameSetup
    {

        public static Monsters SelectedMonster;
        public static Item SelectedWeapon;


        public static Rooms Create()
        {
            MonstersCatalog monstersCatalog = new MonstersCatalog();
            SelectedMonster = monstersCatalog.GetRandomMonster();
            ItemCatalog catalog = new ItemCatalog();
            SelectedWeapon = catalog.GetRandomItem();

            // Kamers maken
            Room start = new Room("start", "Start", "Je staat in het midden van een mysterieus gangenstelsel.");
            Room west = new Room("west", "Donkere Put", "Een diepe put opent zich onder je voeten...");
            Room east = new Room("east", "Kleine item ","Er glimt iets in de hoek.\nWil je de sleutel pakken? zo ja? typ: 'take sleutel'"); // true niet vergeten
            Room north = new Room("north", "Gesloten Deur", "Een stevige deur met een slot.");
            Room south = new Room("south", "Voorraadkamer", "Een paar oude kisten liggen hier.");
            Room deeper = new Room("deeper", "Monsterkamer", "Je hoort gegrom in de duisternis...");

            // Speciale eigenschappen
            west.IsDeadly = true;
            north.IsLocked = true;
            north.RequiredItemId = "key";
            north.IsWinRoom = true;
            deeper.HasMonster = true;
            deeper.MonsterAlive = true; 

            // Items plaatsen
            east.AddItem(new Item("key", "sleutel"));
            south.AddItem(SelectedWeapon);


            // Verbindingen
            start.AddExit(Direction.West, west);
            start.AddExit(Direction.East, east);
            start.AddExit(Direction.North, north);
            start.AddExit(Direction.South, south);

            south.AddExit(Direction.South, deeper);
            deeper.AddExit(Direction.North, south);
            east.AddExit(Direction.West, start);
            west.AddExit(Direction.East, start);
            north.AddExit(Direction.South, start);

            // Alles samenbrengen
            Dictionary<string, Room> map = new Dictionary<string, Room>();
            map.Add("start", start);
            map.Add("west", west);
            map.Add("east", east);
            map.Add("north", north);
            map.Add("south", south);
            map.Add("deeper", deeper);

            return new Rooms(start, map);
        }
    }
}
