using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Moq;
using Testing_project.Models;
using Testing_project.Models.Interfaces;

namespace Testing_Project.Testing
{

    [TestClass]
    public class MonstersCatalogTests
    {
        public readonly Mock<IGetRandomMonster> getRandom;

        public MonstersCatalogTests()
        {
            getRandom = new Mock<IGetRandomMonster>();
        }

        [DataTestMethod]
        [DataRow("M01", "Goblin")]
        [DataRow("M02", "Orc")]
        [DataRow("M03", "Slime")]
        [DataRow("M04", "Dragon")]
        [DataRow("M05", "Skeleton")]
        public void GetRandomMonsters_ShouldReturn_OneOfTheItems(string id , string monster)
        {
            // Arrange
            Monsters expected = new Monsters(id,monster);

            // Act
            getRandom.Setup(i => i.GetRandomMonster()).Returns(expected);

            Monsters result = getRandom.Object.GetRandomMonster();

            // Assert
            Assert.AreEqual(id,result.Id);
            Assert.AreEqual(monster, result.Name);
        }

        [TestMethod]

        public void GetRandomMonsters_ShouldReturn_ValidItem()
        {
            MonstersCatalog catalog = new MonstersCatalog();

            Monsters result = catalog.GetRandomMonster();

            Assert.IsNotNull(result);
            Assert.IsFalse(string.IsNullOrEmpty(result.Id));
            Assert.IsFalse(string.IsNullOrEmpty(result.Name));
        }
    } 
}
