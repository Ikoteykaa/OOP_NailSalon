using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NailSalon;

namespace TestProject
{
    [TestClass]
    public class ProcedureTests
    {
        [TestMethod]
        public void CalculatePrice_MiddleMaster_ReturnsBasePrice()
        {
            // Procedure абстрактний, тому тестуємо через нащадка Manicure
            Procedure procedure = new Manicure("Hygienic manicure", 350m, 45, false);
            Master master = new ManicureMaster("Ольга", "0671112233", 10000m, new DateTime(2024, 3, 1), Qualification.Middle);

            Assert.AreEqual(350m, procedure.CalculatePrice(master));
        }

        [TestMethod]
        public void CalculatePrice_TopMaster_ReturnsBasePriceTimes1_5()
        {
            Procedure procedure = new Manicure("Hygienic manicure", 350m, 45, false);
            Master master = new ManicureMaster("Ольга", "0671112233", 10000m, new DateTime(2024, 3, 1), Qualification.Top);

            Assert.AreEqual(525m, procedure.CalculatePrice(master));
        }

        [TestMethod]
        public void CalculatePrice_WithCoating_ReturnsBasePlusOption()
        {
            Procedure procedure = new Manicure("Hygienic manicure", 350m, 45, false);
            procedure.AddOption("Gel polish coating", 300m, 40, 1);
            Master master = new ManicureMaster("Ольга", "0671112233", 10000m, new DateTime(2024, 3, 1), Qualification.Middle);

            Assert.AreEqual(650m, procedure.CalculatePrice(master));
        }

        [TestMethod]
        public void CalculatePrice_CoatingAndDesignTopMaster_Returns1065()
        {
            Procedure procedure = new Manicure("Hygienic manicure", 350m, 45, false);
            procedure.AddOption("Gel polish coating", 300m, 40, 1);
            procedure.AddOption("Nail design", 30m, 5, 2);
            Master master = new ManicureMaster("Ольга", "0671112233", 10000m, new DateTime(2024, 3, 1), Qualification.Top);

            Assert.AreEqual(1065m, procedure.CalculatePrice(master));
        }

        [TestMethod]
        public void GetTotalDuration_WithOption_ReturnsBasePlusOptionTime()
        {
            Procedure procedure = new Manicure("Hygienic manicure", 350m, 45, false);
            procedure.AddOption("Gel polish coating", 300m, 40, 1);

            Assert.AreEqual(85, procedure.GetTotalDuration());
        }

        [TestMethod]
        public void Constructor_ZeroDuration_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new Manicure("Hygienic manicure", 350m, 0, false));
        }

        [TestMethod]
        public void Clone_AddOptionToCopy_OriginalUnchanged()
        {
            // ICloneable: копія має власний список опцій
            Procedure original = new Manicure("Hygienic manicure", 350m, 45, false);

            Procedure copy = (Procedure)original.Clone();
            copy.AddOption("Gel polish coating", 300m, 40, 1);

            Assert.AreEqual(0, original.Options.Count);
            Assert.AreEqual(1, copy.Options.Count);
            Assert.AreNotSame(original, copy);
        }
    }
}
