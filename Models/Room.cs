// ==========================
// Models/Room.cs
// ==========================
using System;
using System.Collections.Generic;
using System.Linq;


namespace Testing_project.Models
{
    /// <summary>
    /// A place in the world. Holds exits, a description, and simple flags for special behavior.
    /// Items are represented by their string IDs for simplicity (e.g., "key", "sword").
    /// </summary>
    public class Room
    {
        public string Id { get; }
        public string Name { get; }
        public string Description { get; set; }


        private readonly Dictionary<Direction, Room> _exits = new();
        public IReadOnlyDictionary<Direction, Room> Exits => _exits;


        private readonly HashSet<string> _items = new(StringComparer.OrdinalIgnoreCase);
        public IReadOnlyCollection<string> Items => _items;


        // Special properties
        public bool IsDeadly { get; set; } = false; // entering = instant death
        public bool IsWinRoom { get; set; } = false; // entering = instant win (if accessible)
        public bool IsLocked { get; set; } = false; // requires RequiredItemId to enter
        public string? RequiredItemId { get; set; } = null; // e.g., "key"


        // Monster support (only relevant for the monster room)
        public bool HasMonster { get; set; } = false; // room contains a monster
        public bool MonsterAlive { get; set; } = false; // whether the monster is still alive


        public Room(string id, string name, string description)
        {
            Id = id;
            Name = name;
            Description = description;
        }


        public void AddExit(Direction dir, Room target) => _exits[dir] = target;
        public bool TryGetExit(Direction dir, out Room? next) => _exits.TryGetValue(dir, out next);


        public void AddItem(string itemId) => _items.Add(itemId);
        public bool TakeItem(string itemId) => _items.Remove(itemId);


        /// <summary>
        /// Returns a simple, self-contained description used by a potential 'look' command.
        /// </summary>
        public string Describe()
        {
            var exits = _exits.Count == 0 ? "none" : string.Join(", ", _exits.Keys);
            var items = _items.Count == 0 ? "(none)" : string.Join(", ", _items.OrderBy(x => x));


            var flags = new List<string>();
            if (IsDeadly) flags.Add("deadly");
            if (IsWinRoom) flags.Add("goal");
            if (IsLocked && !string.IsNullOrWhiteSpace(RequiredItemId)) flags.Add($"locked: {RequiredItemId}");