using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NailSalon;

namespace TestProject
{
    [TestClass]
    public class PersonTests
    {
        [TestMethod]
        public void Constructor_EmptyName_ThrowsArgumentException()
        {
            // Person абстрактний, тому тестуємо через нащадка Client
            Assert.Throws<ArgumentException>(() => new Client("   ", "0931234567"));
        }

        [TestMethod]
        public void Constructor_ShortPhone_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new Client("Анна", "12345"));
        }

        [TestMethod]
        public void Constructor_FormattedPhone_IsAccepted()
        {
            Client client = new Client("Анна", "+38 (093) 123-45-67");

            Assert.AreEqual("+38 (093) 123-45-67", client.PhoneNumber);
        }

        [TestMethod]
        public void Name_WithSpaces_IsTrimmed()
        {
            Client client = new Client("  Анна  ", "0931234567");

            Assert.AreEqual("Анна", client.Name);
        }

        [TestMethod]
        public void GetInfo_ContainsRoleNameAndPhone()
        {
            Person person = new Client("Анна", "0931234567");

            string info = person.GetInfo();

            StringAssert.Contains(info, "Клієнт");
            StringAssert.Contains(info, "Анна");
            StringAssert.Contains(info, "0931234567");
        }

        [TestMethod]
        public void ToString_ReturnsGetInfo()
        {
            Person person = new Client("Анна", "0931234567");

            Assert.AreEqual(person.GetInfo(), person.ToString());
        }
    }
}
