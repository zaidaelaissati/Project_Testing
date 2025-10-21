using System;
using System.Collections.Generic;

namespace Testing_project.Models
{
    // Houdt bij waar de speler is en regelt de logica van beweging, vechten en winnen/verliezen
    public class Rooms
    {
        public Room Current;
        private Inventory inventory;

        public Rooms(Room startRoom, Dictionary<string, Room> allRooms)
        {
            Current = startRoom;
            inventory = new Inventory();
        }

        public void Look()
        {
            Console.WriteLine(Current.Describe());
            Console.WriteLine("Inventory: " + inventory.Describe());
        }

        public void ShowInventory()
        {
            Console.WriteLine("Je draagt: " + inventory.Describe());
        }


        public bool Go(Direction dir)
        {
            if (!Current.Exits.ContainsKey(dir))
            {
                Console.WriteLine("Je kan daar niet heen.");
                return true; // speler leeft nog
            }

            Room next = Current.Exits[dir];

            // Deur logica
            if (next.IsLocked)
            {
                Console.WriteLine("Je staat voor een gesloten deur.");
                if (inventory.Has(next.RequiredItemId))
                {
                    Console.WriteLine("Je hebt de sleutel! Wil je de deur openen? (ja/nee)");
                    string antwoord = Console.ReadLine().Trim().ToLower();
                    if (antwoord == "ja")
                    {
                        Console.WriteLine("Je gebruikt de sleutel en opent de deur...");
                        Console.WriteLine("Proficiat, je hebt gewonnen!");
                        return false; // spel eindigt (gewonnen)
                    }
                    else
                    {
                        Console.WriteLine("Je blijft voor de deur staan.");
                        return true; // speler leeft nog
                    }
                }
                else
                {
                    Console.WriteLine("De deur is op slot. Je hebt geen sleutel.");
                    return true; // speler leeft nog
                }
            }

            // Monsterkamer logica
            Monsters.GetRandomMonster();
            if (Current.HasMonster && Current.MonsterAlive && dir != Direction.North)
            {
                Console.WriteLine( $"Het {Monsters.GetRandomMonster().Name} grijpt je aan terwijl je probeert te vluchten!");
                Console.WriteLine("Je bent dood!");
                return false; // speler dood, kan opnieuw starten
            }

            // Normaal verplaatsen
            Current = next;
            Console.WriteLine(Current.Describe());

            if (Current.IsDeadly)
            {
                Console.WriteLine("Je bent in een dodelijke kamer gevallen! Game over!");
                return false; // speler dood
            }

            if (Current.IsWinRoom)
            {
                Console.WriteLine("Je hebt gewonnen! Proficiat!");
                return false; // gewonnen
            }

            return true; // speler leeft nog
        }



        public void Take(string name)
        {
            Item found = null;
            foreach (var i in Current.Items)
            {
                if (i.weapon.ToLower() == name.ToLower())  // match by weapon name, not Id
                {
                    found = i;
                    break;
                }
            }

            if (found == null)
            {
                Console.WriteLine("Dat item is hier niet.");
                return;
            }

            inventory.Add(found);
            Current.RemoveItem(found.Id);  // remove by ID (works fine)
            Console.WriteLine("Je neemt de " + found.weapon + ".");
        }


        public bool Fight()
        {
            if (!Current.HasMonster)
            {
                Console.WriteLine("Hier is niets om tegen te vechten.");
                return true;
            }

            Monsters monster = GameSetup.SelectedMonster;

            if (!inventory.Has(GameSetup.SelectedWeapon.Id))
            {
                Console.WriteLine("Je hebt geen " + GameSetup.SelectedWeapon.Id + "! Het " + monster.Name + " eet je op!");
                Console.WriteLine("GAME OVER");
                return false;
            }

            Console.WriteLine("Je vecht moedig met het " + monster.Name + "...");
            Current.MonsterAlive = false;
            Console.WriteLine("Het " + monster.Name + " is verslagen!");
            return true;
        }



    }
}
