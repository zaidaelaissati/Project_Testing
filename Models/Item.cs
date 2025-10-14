// ==========================
// Models/Item.cs
// ==========================
using System;


namespace Testing_project.Models
{
    /// <summary>
    /// Minimal item type to keep things simple. We mostly use string IDs.
    /// </summary>
    public class Item
    {
        public string Id { get; }
        public string Name { get; }


        public Item(string id, string name)
        {
            Id = id;
            Name = name;
        }


        public override string ToString() => Id;
    }
}