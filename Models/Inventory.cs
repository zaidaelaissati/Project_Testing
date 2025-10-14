// ==========================
// Models/Inventory.cs
// ==========================
using System;
using System.Collections.Generic;


namespace Testing_project.Models
{
    /// <summary>
    /// Super-simple inventory that stores item IDs (e.g., "key", "sword").
    /// </summary>
    public class Inventory
    {
        private readonly HashSet<string> _items = new(StringComparer.OrdinalIgnoreCase);


        public bool Has(string itemId) => _items.Contains(itemId);
        public bool Add(string itemId) => _items.Add(itemId);
        public bool Remove(string itemId) => _items.Remove(itemId);
        public IEnumerable<string> All => _items;
    }
}