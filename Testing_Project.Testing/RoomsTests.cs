using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Testing_project.Models;

namespace Testing_Project.Testing
{
    [TestClass]
    public class RoomsTests
    {
        private Rooms world;

        [TestInitialize]
        public void Setup()
        {
            world = GameSetup.Create();
        }

        [TestMethod]
        public void Go_ShouldMovePlayerToNewRoom()
        {
            Room start = world.Current;

            bool result = world.Go(Direction.South);

            Assert.IsTrue(result);
            Assert.AreNotEqual(start.Id, world.Current.Id);
        }

        [TestMethod]
        public void Take_ShouldRemoveItemFromCurrentRoom()
        {
            Room east = world.Map["east"];
            world.SetCurrentRoom(east);
            int before = east.Items.Count;

            world.Take("sleutel");

            int after = east.Items.Count;
            Assert.IsTrue(after < before);
        }

        [TestMethod]
        public void Fight_WithoutWeapon_ShouldKillPlayer()
        {
            Room deeper = world.Map["deeper"];
            deeper.MonsterAlive = true;
            world.SetCurrentRoom(deeper);

            bool alive = world.Fight();

            Assert.IsFalse(alive); // speler sterft
        }

        [TestMethod]
        public void Fight_WithWeapon_ShouldDefeatMonster()
        {
            Room deeper = world.Map["deeper"];
            deeper.MonsterAlive = true;
            world.SetCurrentRoom(deeper);
            
            world.Current.AddItem(GameSetup.SelectedWeapon);
            world.Take(GameSetup.SelectedWeapon.Weapon);

            bool alive = world.Fight();

            Assert.IsTrue(alive);                  
            Assert.IsFalse(deeper.MonsterAlive);   
        }

        [TestMethod]
        public void Take_ShouldUpdateEastRoomDescription_WhenKeyTaken()
        {
            Room east = world.Map["east"];
            world.SetCurrentRoom(east);

            world.Take("sleutel");

            StringAssert.Contains(east.Description, "sleutel al gepakt");
            Assert.AreEqual("Lege Kamer", east.Name);
        }
    }
}

