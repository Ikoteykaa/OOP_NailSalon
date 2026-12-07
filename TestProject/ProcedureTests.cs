using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NailSalon;

namespace TestProject
{
    [TestClass]
    public class ProcedureTests
    {
        private ManicureMaster CreateMaster(Qualification qualification)
        {
            return new ManicureMaster("Olha", "+380671112233", 10000m, new DateTime(2024, 3, 1), qualification);
        }

        [TestMethod]
        public void CalculatePrice_ManicureMiddleMaster_ReturnsBasePrice()
        {
            Manicure manicure = new Manicure("Hygienic manicure", 350m, 45, false);

            decimal price = manicure.CalculatePrice(CreateMaster(Qualification.Middle));

            Assert.AreEqual(350m, price);
        }

        [TestMethod]
        public void CalculatePrice_ManicureTopMaster_ReturnsBasePriceTimes1_5()
        {
            Manicure manicure = new Manicure("Hygienic manicure", 350m, 45, false);

            decimal price = manicure.CalculatePrice(CreateMaster(Qualification.Top));

            Assert.AreEqual(525m, price);
        }

        [TestMethod]
        public void CalculatePrice_ManicureWithCoating_ReturnsBasePlusOption()
        {
            Manicure manicure = new Manicure("Hygienic manicure", 350m, 45, false);
            manicure.AddOption("Gel polish coating", 300m, 40, 1);

            decimal price = manicure.CalculatePrice(CreateMaster(Qualification.Middle));

            Assert.AreEqual(650m, price);
        }

        [TestMethod]
        public void CalculatePrice_CoatingAndDesignTopMaster_Returns1065()
        {
            Manicure manicure = new Manicure("Hygienic manicure", 350m, 45, false);
            manicure.AddOption("Gel polish coating", 300m, 40, 1);
            manicure.AddOption("Nail design", 30m, 5, 2);

            decimal price = manicure.CalculatePrice(CreateMaster(Qualification.Top));

            Assert.AreEqual(1065m, price);
        }

        [TestMethod]
        public void GetTotalDuration_WithOption_ReturnsBasePlusOptionTime()
        {
            Manicure manicure = new Manicure("Hygienic manicure", 350m, 45, false);
            manicure.AddOption("Gel polish coating", 300m, 40, 1);

            int duration = manicure.GetTotalDuration();

            Assert.AreEqual(85, duration);
        }

        [TestMethod]
        public void GetTotalPrice_DesignForTwoNails_ReturnsPriceTimesQuantity()
        {
            ProcedureOption option = new ProcedureOption("Nail design", 30m, 5, 2);

            decimal price = option.GetTotalPrice();

            Assert.AreEqual(60m, price);
        }

        [TestMethod]
        public void Constructor_NegativeBasePrice_ThrowsArgumentException()
        {
            try
            {
                new Pedicure("Pedicure", -100m, 60, false);
                Assert.Fail("Expected ArgumentException");
            }
            catch (ArgumentException)
            {
            }
        }
    }
}