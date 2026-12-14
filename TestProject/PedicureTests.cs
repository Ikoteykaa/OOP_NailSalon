using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NailSalon;

namespace TestProject
{
    [TestClass]
    public class PedicureTests
    {
        [TestMethod]
        public void Category_ReturnsPedicure()
        {
            Pedicure pedicure = new Pedicure("Pedicure", 450m, 60, false);

            Assert.AreEqual("Педикюр", pedicure.Category);
        }

        [TestMethod]
        public void CalculatePrice_Full_AddsSurcharge()
        {
            Pedicure pedicure = new Pedicure("Full pedicure", 450m, 90, true);
            Master master = new PedicureMaster("Марія", "0672223344", 9000m, new DateTime(2024, 3, 1), Qualification.Middle);

            Assert.AreEqual(600m, pedicure.CalculatePrice(master));
        }

        [TestMethod]
        public void Constructor_NegativeBasePrice_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new Pedicure("Pedicure", -100m, 60, false));
        }
    }
}
