using System;
using System.Collections.Generic;

namespace Testing_project.Models
{
    // Beheert de voorwerpen die de speler bij zich draagt
    public class Inventory
    {
        private List<Item> items = new List<Item>();

        public void Add(Item item)
        {
            items.Add(item);
        }

        public bool Has(string id)
        {
            foreach (var item in items)
            {
                if (item.Id == id)
                    return true;
            }
            return false;
        }

        public string Describe()
        {
            if (items.Count == 0)
                return "(leeg)";

            string text = "";
            foreach (var item in items)
            {
                text += item.Weapon + " ";   
            }
            return text.Trim();
        }
        public bool HasAnyWeapon()
        {
            return items.Count > 0;
        }


    }
}
