// ==========================
// Program.cs (very small demo shell — optional)
// ==========================
using System;
using Testing_project.Models;


namespace Testing_project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var rooms = GameSetup.Create();
            var inventory = new Inventory();


            Console.WriteLine(rooms.Current.Describe());
            // You can expand this into a loop later (help/look/go/take/fight). For now it's just a stub.
            // Example of wiring (not interactive):
            // var (move, msg) = rooms.Go(Direction.East, inventory.Has);
            // Console.WriteLine(msg);
        }
    }
}