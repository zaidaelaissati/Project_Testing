using Testing_project.Models;

namespace Testing_Project.Testing
{
    [TestClass]
    public class ItemTests
    {
       [TestMethod]
        public void Constructor_ShouldAssignValues()
        {
            // Arrange
            Item item = new Item("111", "Staf");
            // Act

            // Asert
            Assert.AreEqual("111", item.Id);
            Assert.AreEqual("Staf", item.Weapon);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void Constructor_ShouldThrow_WhenIdsNull()
        {
            Item item = new Item(null,"Sword");
        }


        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void Constructor_ShouldThrow_WhenWeaponsNull()
        {
            Item item = new Item("001",null);
        }

        [TestMethod]
        public void ToString_ShouldReturnFormattedString()
        {
            Item item = new Item("001","Broom Stick");

            string result = item.ToString();

            Assert.AreEqual("001: Broom Stick", result);
        }
    }
}