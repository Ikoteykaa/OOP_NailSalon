using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NailSalon;

namespace TestProject
{
    [TestClass]
    public class ManicureTests
    {
        [TestMethod]
        public void Category_ReturnsManicure()
        {
            Manicure manicure = new Manicure("Hygienic manicure", 350m, 45, false);

            Assert.AreEqual("Манікюр", manicure.Category);
        }

        [TestMethod]
        public void CalculatePrice_Hardware_AddsSurcharge()
        {
            Manicure manicure = new Manicure("Hardware manicure", 350m, 45, true);
            Master master = new ManicureMaster("Ольга", "0671112233", 10000m, new DateTime(2024, 3, 1), Qualification.Middle);

            Assert.AreEqual(400m, manicure.CalculatePrice(master));
        }

        [TestMethod]
        public void CalculatePrice_JuniorMaster_Returns280()
        {
            Manicure manicure = new Manicure("Hygienic manicure", 350m, 45, false);
            Master master = new ManicureMaster("Ольга", "0671112233", 10000m, new DateTime(2024, 3, 1), Qualification.Junior);

            Assert.AreEqual(280m, manicure.CalculatePrice(master));
        }

        [TestMethod]
        public void CalculatePrice_NullMaster_ThrowsArgumentNullException()
        {
            Manicure manicure = new Manicure("Hygienic manicure", 350m, 45, false);

            Assert.Throws<ArgumentNullException>(() => manicure.CalculatePrice(null!));
        }
    }
}
