// ==========================
// Models/GameSetup.cs
// ==========================
using System;
using System.Collections.Generic;

namespace Testing_project.Models
{
    /// <summary>
    /// Builds the world: rooms, items, and connections.
    /// </summary>
    public static class GameSetup
    {
        public static Rooms Create()
        {
            // 1) Make all rooms (explicit types, no 'var')
            Room start = CreateStartRoom();
            Room west = CreateWestRoom();
            Room east = CreateEastRoom();
            Room north = CreateNorthRoom();
            Room south = CreateSouthRoom();
            Room deeper = CreateDeeperRoom();

            // 2) Place items
            PlaceItems(east, south);

            // 3) Connect rooms
            ConnectRooms(start, west, east, north, south, deeper);

            // 4) Build index and create world manager
            Dictionary<string, Room> all = BuildRoomIndex(start, west, east, north, south, deeper);
            Rooms world = new Rooms(start, all);
            return world;
        }

        // ----- Create rooms (each returns a Room) -----
        private static Room CreateStartRoom()
        {
            Room room = new Room("start", "Start", "You are in the starting room.");
            return room;
        }

        private static Room CreateWestRoom()
        {
            Room room = new Room("west", "Dark Pit", "A dark pit yawns before you.");
            room.IsDeadly = true;
            return room;
        }

        private static Room CreateEastRoom()
        {
            Room room = new Room("east", "Supply Nook", "Dusty shelves line the walls. Something glints.");
            return room;
        }

        private static Room CreateNorthRoom()
        {
            Room room = new Room("north", "Locked Door", "A sturdy door blocks your way. It seems to require a key.");
            room.IsLocked = true;
            room.RequiredItemId = "key";
            room.IsWinRoom = true;
            return room;
        }

        private static Room CreateSouthRoom()
        {
            Room room = new Room("south", "Storage", "Crates and old gear are piled here.");
            return room;
        }

        private static Room CreateDeeperRoom()
        {
            Room room = new Room("deeper", "Cavern", "A low, echoing cavern. You sense danger.");
            room.HasMonster = true;
            room.MonsterAlive = true;
            return room;
        }

        // ----- Place items -----
        private static void PlaceItems(Room east, Room south)
        {
            east.AddItem("key");
            south.AddItem("sword");
        }

        // ----- Wire exits -----
        private static void ConnectRooms(
            Room start,
            Room west,
            Room east,
            Room north,
            Room south,
            Room deeper)
        {
            start.AddExit(Direction.West, west);
            start.AddExit(Direction.East, east);
            start.AddExit(Direction.North, north);
            start.AddExit(Direction.South, south);

            south.AddExit(Direction.South, deeper);
            deeper.AddExit(Direction.North, south);

            east.AddExit(Direction.West, start);
            west.AddExit(Direction.East, start);
            north.AddExit(Direction.South, start);
        }

        // ----- Build lookup table -----
        private static Dictionary<string, Room> BuildRoomIndex(
            Room start,
            Room west,
            Room east,
            Room north,
            Room south,
            Room deeper)
        {
            Dictionary<string, Room> all = new Dictionary<string, Room>(StringComparer.OrdinalIgnoreCase);
            all[start.Id] = start;
            all[west.Id] = west;
            all[east.Id] = east;
            all[north.Id] = north;
            all[south.Id] = south;
            all[deeper.Id] = deeper;
            return all;
        }
    }
}
