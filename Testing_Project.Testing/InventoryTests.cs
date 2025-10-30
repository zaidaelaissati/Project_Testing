using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Testing_project.Models;

namespace Testing_Project.Testing
{
    [TestClass]
    public class InventoryTests
    {
        public readonly Inventory inventory;
        public InventoryTests()
        {
            inventory = new Inventory();
        }

        [TestMethod]

        public void Add_ShouldIncreaseItemCount()
        {
            // Arrange
            Item sword = new Item("001", "Sword");
            // Act
            inventory.Add(sword);
            //Assert
            Assert.IsTrue(inventory.Has("001"));
        }

        [TestMethod]

        public void Has_ShouldReturnTrue_WhenItemExits()
        {
            Item bow = new Item("002", "Wooden Bow");
            inventory.Add(bow);

            bool result = inventory.Has("002");

            Assert.IsTrue(result);
        }


        [TestMethod]

        public void Has_ShouldReturnFals_WhenItemDoesNotExits()
        {
            Item bow = new Item("002", "Wooden Bow");
            inventory.Add(bow);

            bool result = inventory.Has("999");

            Assert.IsFalse(result);
        }

        [TestMethod]

        public void Describe_ShouldReturnItemName()
        {
            inventory.Add(new Item("001", "Iron Sword"));
            inventory.Add(new Item("002", "Wooden Bow"));

            string result = inventory.Describe();

            Assert.AreEqual("Iron Sword Wooden Bow",result);
        }

        [TestMethod]

        public void Describe_ShouldReturnLeeg_WhenInventoryEmpty()
        {
            string result = inventory.Describe();

            Assert.AreEqual("(leeg)", result);
        }

        [TestMethod]

        public void HasAnyWeapon_ShouldReturnTrue_WhenInventoryEmpty()
        {
            inventory.Add(new Item("001", "Iron Sword"));

            bool result = inventory.HasAnyWeapon();

            Assert.IsTrue(result);
        }

        [TestMethod]

        public void HasAnyWeapon_ShouldReturnFalse_WhenInventoryEmpty()
        {
            bool result = inventory.HasAnyWeapon();

            Assert.IsFalse(result);
        }
    }
}
