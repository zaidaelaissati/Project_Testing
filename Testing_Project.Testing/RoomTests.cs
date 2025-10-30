using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Testing_project.Models;

namespace Testing_Project.Testing
{
    [TestClass]
    public class RoomTests
    {
        private readonly Room room;

        public RoomTests()
        {
            room = new Room("start", "Startkamer", "Een rusting kamer.");
        }

        [TestMethod]

        public void AddItem_ShouldAddItemToRoom()
        {
            // Arrange
            Item item = new Item("001", "Iron Sword");
            // Act
            room.AddItem(item);
            // Assert
            Assert.AreEqual(1, room.Items.Count);
            Assert.AreEqual("001", room.Items[0].Id);
            Assert.AreEqual("Iron Sword", room.Items[0].Weapon);
        }

        [TestMethod]

        public void RemoveItem_ShouldRemoveExistingItem()
        {
            Item item = new Item("key", "Sleutel");

            room.AddItem(item);

            room.RemoveItem("key");

            Assert.AreEqual(0, room.Items.Count);
        }

        [TestMethod]
        public void AddExit_ShouldConnectRooms()
        {
            Room west = new Room("west", "Donker Put", "Een diepe put...");

            room.AddExit(Direction.West, west);

            Assert.IsTrue(room.Exits.ContainsKey(Direction.West));
            Assert.AreSame(west, room.Exits[Direction.West]);
        }

        [TestMethod]

        public void Describe_ShouldIncludeItemsAndExit_WhenNoMonster()
        {
            room.AddExit(Direction.East, new Room("East", "Oost", "Een andere kamer."));
            room.AddItem(new Item("001", "Iron Sword"));

            string description = room.Describe();

            StringAssert.Contains(description, "Iron Sword");
            StringAssert.Contains(description, "Ga naar: East");
        }

        [TestMethod]

        public void Describe_ShouldHideExits_WhenMonsterIsDead()
        {
            Room monsterRoom = new Room("deep", "Monsterkamer", "De geur vad dood vuld te kamer.");
            monsterRoom.HasMonster = true;
            monsterRoom.MonsterAlive = false;
            monsterRoom.AddExit(Direction.North, new Room("north", "Noord", "Een andere kamer."));

            string description = monsterRoom.Describe();

            StringAssert.Contains(description, "Er is hier niets.");
            Assert.IsFalse(description.Contains("Ga naar:"));
        }

        [TestMethod]

        public void Describe_ShouldReturnTextEvenWhenDeadly()
        {
            Room pit = new Room("pit", "Dodenput", "Een diepe put vol gevaren");
            pit.IsDeadly = true;

            string result = pit.Describe();

            StringAssert.Contains(result, "Dodenput");
            Assert.IsTrue(pit.IsDeadly);
        }
    }
}
