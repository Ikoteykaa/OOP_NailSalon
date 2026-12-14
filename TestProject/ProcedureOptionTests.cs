using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NailSalon;

namespace TestProject
{
    [TestClass]
    public class ProcedureOptionTests
    {
        [TestMethod]
        public void GetTotalPrice_DesignForTwoNails_ReturnsPriceTimesQuantity()
        {
            ProcedureOption option = new ProcedureOption("Nail design", 30m, 5, 2);

            Assert.AreEqual(60m, option.GetTotalPrice());
        }

        [TestMethod]
        public void GetTotalDuration_DesignForTwoNails_ReturnsMinutesTimesQuantity()
        {
            ProcedureOption option = new ProcedureOption("Nail design", 30m, 5, 2);

            Assert.AreEqual(10, option.GetTotalDuration());
        }

        [TestMethod]
        public void Constructor_ZeroQuantity_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new ProcedureOption("Nail design", 30m, 5, 0));
        }

        [TestMethod]
        public void Constructor_EmptyName_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new ProcedureOption("", 30m, 5, 1));
        }
    }
}
