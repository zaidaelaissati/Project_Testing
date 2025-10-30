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
    public class ItemCatalogTests
    {
        public readonly Mock<IGetRandom> getRandom;

        public ItemCatalogTests()
        {
            getRandom = new Mock<IGetRandom>();
        }

        [DataTestMethod]
        [DataRow("001", "Iron Sword")]
        [DataRow("002", "Wooden Bow")]
        [DataRow("003", "Steel Axe")]
        [DataRow("004", "Poison Dagger")]
        [DataRow("005", "Fire Staff")]
        public void GetRandomItem_ShouldReturn_OneOfTheItems(string id , string weapon)
        {
            // Arrange
            Item expected = new Item(id,weapon);

            // Act
            getRandom.Setup(i => i.GetRandomItem()).Returns(expected);

            Item result = getRandom.Object.GetRandomItem();

            // Assert
            Assert.AreEqual(id,result.Id);
            Assert.AreEqual(weapon, result.Weapon);
        }

        [TestMethod]

        public void GetRandomItem_ShouldReturn_ValidItem()
        {
            ItemCatalog catalog = new ItemCatalog();

            Item result = catalog.GetRandomItem();

            Assert.IsNotNull(result);
            Assert.IsFalse(string.IsNullOrEmpty(result.Id));
            Assert.IsFalse(string.IsNullOrEmpty(result.Weapon));
        }
    } 
}
