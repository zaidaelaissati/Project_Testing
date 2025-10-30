using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Testing_project.Models;

namespace Testing_Project.Testing
{
    [TestClass]
    public class MonstersTests
    {
       [TestMethod]
        public void Constructor_ShouldAssignValues()
        {
            // Arrange
            Monsters monster = new Monsters("111", "ZaidaRat");
            // Act

            // Asert
            Assert.AreEqual("111", monster.Id);
            Assert.AreEqual("ZaidaRat", monster.Name);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void Constructor_ShouldThrow_WhenIdsNull()
        {
            Monsters monster = new Monsters(null,"Rizwan");
        }


        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void Constructor_ShouldThrow_WhenWeaponsNull()
        {
            Monsters monster = new Monsters("M11",null);
        }

        [TestMethod]
        public void ToString_ShouldReturnFormattedString()
        {
            Monsters monster = new Monsters("001","Vampire");

            string result = monster.ToString();

            Assert.AreEqual("001: Vampire", result);
        }
    }
}
