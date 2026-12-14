using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NailSalon;

namespace TestProject
{
    [TestClass]
    public class ClientTests
    {
        [TestMethod]
        public void Constructor_NewClient_HasZeroVisitsAndDiscount()
        {
            Client client = new Client("Анна", "0931234567");

            Assert.AreEqual(0, client.VisitsCount);
            Assert.AreEqual(0, client.DiscountPercent, 0.0001);
        }

        [TestMethod]
        public void Role_ReturnsClient()
        {
            Client client = new Client("Анна", "0931234567");

            Assert.AreEqual("Клієнт", client.Role);
        }

        [TestMethod]
        public void AddVisit_FourTimes_NoDiscount()
        {
            Client client = new Client("Анна", "0931234567");
            for (int i = 0; i < 4; i++) client.AddVisit();

            Assert.AreEqual(4, client.VisitsCount);
            Assert.AreEqual(0, client.DiscountPercent, 0.0001);
        }

        [TestMethod]
        public void AddVisit_FiveTimes_DiscountIs5()
        {
            Client client = new Client("Анна", "0931234567");
            for (int i = 0; i < 5; i++) client.AddVisit();

            Assert.AreEqual(5, client.DiscountPercent, 0.0001);
        }

        [TestMethod]
        public void AddVisit_TenTimes_DiscountIs10()
        {
            Client client = new Client("Анна", "0931234567");
            for (int i = 0; i < 10; i++) client.AddVisit();

            Assert.AreEqual(10, client.GetDiscount(), 0.0001);
        }
    }
}
