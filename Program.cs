using System;
using Testing_project.Models;

class Program
{
    static void Main()
    {
        bool playing = true;

        while (playing)
        {
            // Start een nieuwe wereld
            Rooms world = GameSetup.Create();
            bool alive = true;

            Console.WriteLine("Welkom bij het Mini Text Adventure!");
            Console.WriteLine("Typ 'help' voor commando’s.\n");

            while (alive)
            {
                Console.Write("> ");
                string input = Console.ReadLine().Trim().ToLower();

                if (input == "quit")
                {
                    alive = false;
                    playing = false;
                    Console.WriteLine("Bedankt voor het spelen!");
                }
                else if (input == "help")
                {
                    Console.WriteLine("Beschikbare commando’s:");
                  
                    Console.WriteLine("help - toon deze lijst");
                    Console.WriteLine("look - beschrijf de kamer");
                    Console.WriteLine("inventory - toon je spullen");
                    Console.WriteLine("go n|e|s|w - beweeg in een richting");
                    Console.WriteLine("take <item> - neem een item op");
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
                    string dirStr = input.Substring(3);
                    Direction dir;

                    if (dirStr == "n") dir = Direction.North;
                    else if (dirStr == "e") dir = Direction.East;
                    else if (dirStr == "s") dir = Direction.South;
                    else if (dirStr == "w") dir = Direction.West;
                    else
                    {
                        Console.WriteLine("Ongeldige richting. Gebruik go n/e/s/w.");
                        continue;
                    }

                    alive = world.Go(dir); // Go geeft terug of speler leeft
                }
                else if (input.StartsWith("take "))
                {
                    string item = input.Substring(5);
                    world.Take(item);
                }
                else if (input == "fight")
                {
                    alive = world.Fight(); // Fight geeft terug of speler leeft
                }
                else
                {
                    Console.WriteLine("Onbekend commando. Typ 'help'");
                }

                // Controleer of de speler dood of gewonnen is
                if (!alive)
                {
                    //Console.WriteLine("\nWil je opnieuw spelen? (ja/nee)");
                    //string again = Console.ReadLine().Trim().ToLower();
                    //if (again == "ja")
                    //{
                    //    Console.WriteLine("Het spel wordt opnieuw gestart...\n");
                    //    break; // start nieuwe ronde
                    //}
                    //else
                    //{
                    //    playing = false;
                    //    Console.WriteLine("Bedankt voor het spelen!");
                    //}

                    while (true)
                    {
                        Console.WriteLine("\nWil je opnieuw spelen? (ja/nee)");
                        Console.Write("> ");
                        string again = Console.ReadLine().Trim().ToLower();

                        if (again == "ja")
                        {
                            Console.WriteLine("Het spel wordt opnieuw gestart...\n");
                            break; // start nieuwe ronde (gaat terug naar while(playing))
                        }
                        else if (again == "nee")
                        {
                            Console.WriteLine("Bedankt voor het spelen!");
                            playing = false;
                            break; // breek uit beide lussen
                        }
                        else
                        {
                            Console.WriteLine("Ongeldig antwoord. Typ 'ja' of 'nee'.");
                        }
                    }


                }
            }
        }
    }
}
