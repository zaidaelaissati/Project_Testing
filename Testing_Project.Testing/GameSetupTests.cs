using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Testing_project.Models;

namespace Testing_Project.Testing
{
    [TestClass]
    public class GameSetupTests
    {
        [TestMethod]
        public void Create_Builds_World_with_Correct_Rooms_Flags_And_links()
        {
            Rooms world = GameSetup.Create();


            Assert.IsNotNull(world);
            Assert.IsNotNull(world.Start);
            Assert.IsTrue(world.Map.ContainsKey("start"));
            Assert.IsTrue(world.Map.ContainsKey("west"));
            Assert.IsTrue(world.Map.ContainsKey("east"));
            Assert.IsTrue(world.Map.ContainsKey("north"));
            Assert.IsTrue(world.Map.ContainsKey("south"));
            Assert.IsTrue(world.Map.ContainsKey("deeper"));

            Assert.IsTrue(world.Map["west"].IsDeadly);

            Assert.IsTrue(world.Map["north"].IsLocked);
            Assert.IsTrue(world.Map["north"].IsWinRoom);
            Assert.AreEqual("key", world.Map["north"].RequiredItemId);

            Assert.IsTrue(world.Map["deeper"].HasMonster);
            Assert.IsTrue(world.Map["deeper"].MonsterAlive);

            bool keyInEast = world.Map["east"].Items.Exists(i => i.Id == "key");
            Assert.IsTrue(keyInEast);

            Assert.AreSame(world.Map["west"], world.Map["start"].Exits[Direction.West]);
            Assert.AreSame(world.Map["start"], world.Map["west"].Exits[Direction.East]);
            Assert.AreSame(world.Map["south"], world.Map["start"].Exits[Direction.South]);
            Assert.AreSame(world.Map["deeper"], world.Map["south"].Exits[Direction.South]);
            Assert.AreSame(world.Map["south"], world.Map["deeper"].Exits[Direction.North]);
            
        }

        [TestMethod]
        public void Create_Sets_Selecteds_And_Places_SelectedWeapon_In_South()
        {
            Rooms world = GameSetup.Create();

            Assert.IsNotNull(GameSetup.SelectedMonster);
            Assert.IsFalse(string.IsNullOrEmpty(GameSetup.SelectedMonster.Id));
            Assert.IsFalse(string.IsNullOrEmpty(GameSetup.SelectedMonster.Name));

            Assert.IsNotNull(GameSetup.SelectedWeapon);
            Assert.IsFalse(string.IsNullOrEmpty(GameSetup.SelectedWeapon.Id));
            Assert.IsFalse(string.IsNullOrEmpty(GameSetup.SelectedWeapon.Weapon));

            bool weaponInSouth = world.Map["south"].Items.Exists(i => i.Id == GameSetup.SelectedWeapon.Id);
            Assert.IsTrue(weaponInSouth);
        }
    }
}
