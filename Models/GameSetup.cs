// ==========================
// Models/GameSetup.cs
// ==========================
using System;
using System.Collections.Generic;


namespace Testing_project.Models
{
    /// <summary>
    /// Helper to build the world: rooms, items, and connections.
    /// Layout:
    /// Start (center)
    /// West -> deadly
    /// East -> contains key
    /// North -> locked door (needs key) -> WIN
    /// South -> contains sword
    /// Deeper (below South) -> monster room (leaving while monster lives = death)
    /// </summary>
    public static class GameSetup
    {
        public static Rooms Create()
        {
            var start = new Room("start", "Start", "You are in the starting room.");
            var west = new Room("west", "Dark Pit", "A dark pit yawns before you.") { IsDeadly = true };
            var east = new Room("east", "Supply Nook", "Dusty shelves line the walls. Something glints.");
            var north = new Room("north", "Locked Door", "A sturdy door blocks your way. It seems to require a key.")
            {
                IsLocked = true,
                RequiredItemId = "key",
                IsWinRoom = true
            };
            var south = new Room("south", "Storage", "Crates and old gear are piled here.");
            var deeper = new Room("deeper", "Cavern", "A low, echoing cavern. You sense danger.")
            {
                HasMonster = true,
                MonsterAlive = true
            };


            // Items
            east.AddItem("key");
            south.AddItem("sword");


            // Exits
            start.AddExit(Direction.West, west);
            start.AddExit(Direction.East, east);
            start.AddExit(Direction.North, north);
            start.AddExit(Direction.South, south);


            south.AddExit(Direction.South, deeper);
            deeper.AddExit(Direction.North, south);


            east.AddExit(Direction.West, start);
            west.AddExit(Direction.East, start);
            north.AddExit(Direction.South, start);


            var all = new Dictionary<string, Room>(StringComparer.OrdinalIgnoreCase)
            {
                [start.Id] = start,
                [west.Id] = west,
                [east.Id] = east,
                [north.Id] = north,
                [south.Id] = south,
                [deeper.Id] = deeper,
            };


            return new Rooms(start, all);
        }
    }
}