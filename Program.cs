using System;
using Testing_project.Models;

namespace Testing_project
{
    class Program
    {
        static void Main()
        {
            Rooms world = GameSetup.Create();

            Console.WriteLine("Welkom bij het Mini Text Adventure!");
            Console.WriteLine("Typ 'help' voor een lijst met commando’s.\n");

            bool playing = true;
            while (playing)
            {
                Console.Write("> ");
                string input = Console.ReadLine().Trim().ToLower();

                if (input == "quit")
                {
                    Console.WriteLine("Spel afgesloten.");
                    playing = false;
                }
                else if (input == "help")
                {
                    Console.WriteLine("Commando’s:");
                    Console.WriteLine("help - toon deze lijst");
                    Console.WriteLine("look - beschrijf de kamer");
                    Console.WriteLine("inventory - toon je spullen");
                    Console.WriteLine("go n|e|s|w - beweeg in een richting");
                    Console.WriteLine("take <id> - neem een item op");
                    Console.WriteLine("fight - vecht als er een monster is");
                    Console.WriteLine("quit - stop het spel");
                }
                else if (input == "look")
                {
                    world.Look();
                }
                else if (input == "inventory")
                {
                    world.ShowInventory();
                }
                else if (input.StartsWith("go "))
                {
                    string dir = input.Substring(3);
                    Direction direction;
                    if (dir == "n") direction = Direction.North;
                    else if (dir == "e") direction = Direction.East;
                    else if (dir == "s") direction = Direction.South;
                    else if (dir == "w") direction = Direction.West;
                    else
                    {
                        Console.WriteLine("Ongeldige richting.");
                        continue;
                    }
                    world.Go(direction);
                }
                else if (input.StartsWith("take "))
                {
                    string item = input.Substring(5);
                    world.Take(item);
                }
                else if (input == "fight")
                {
                    world.Fight();
                }
                else
                {
                    Console.WriteLine("Onbekend commando. Typ 'help' voor hulp.");
                }
            }
        }
    }
}
