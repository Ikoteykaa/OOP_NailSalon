using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NailSalon;

namespace TestProject
{
    [TestClass]
    public class NailExtensionTests
    {
        [TestMethod]
        public void Category_ReturnsExtension()
        {
            NailExtension extension = new NailExtension("Extension", 900m, 150, 2, false);

            Assert.AreEqual("Нарощення", extension.Category);
        }

        [TestMethod]
        public void CalculatePrice_Length4_AddsTwoSurcharges()
        {
            NailExtension extension = new NailExtension("Extension", 900m, 150, 4, false);
            Master master = new ManicureMaster("Ольга", "0671112233", 10000m, new DateTime(2024, 3, 1), Qualification.Middle);

            Assert.AreEqual(1100m, extension.CalculatePrice(master));
        }

        [TestMethod]
        public void CalculatePrice_Correction_Returns80Percent()
        {
            NailExtension extension = new NailExtension("Correction", 900m, 120, 2, true);
            Master master = new ManicureMaster("Ольга", "0671112233", 10000m, new DateTime(2024, 3, 1), Qualification.Middle);

            Assert.AreEqual(720m, extension.CalculatePrice(master));
        }

        [TestMethod]
        public void Constructor_LengthOutOfRange_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new NailExtension("Extension", 900m, 150, 6, false));
        }
    }
}
