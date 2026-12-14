using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NailSalon;

namespace TestProject
{
    [TestClass]
    public class UniversalMasterTests
    {
        [TestMethod]
        public void CanPerform_Pedicure_ReturnsTrue()
        {
            UniversalMaster master = new UniversalMaster("Ірина", "0501112233", 12000m, new DateTime(2024, 3, 1), Qualification.Senior);

            Assert.IsTrue(master.CanPerform(new Pedicure("Pedicure", 450m, 60, false)));
        }

        [TestMethod]
        public void CanPerform_Manicure_ReturnsTrue()
        {
            UniversalMaster master = new UniversalMaster("Ірина", "0501112233", 12000m, new DateTime(2024, 3, 1), Qualification.Senior);

            Assert.IsTrue(master.CanPerform(new Manicure("Hygienic manicure", 350m, 45, false)));
        }

        [TestMethod]
        public void Implements_AllInterfaces()
        {
            // Множинна реалізація інтерфейсів
            UniversalMaster master = new UniversalMaster("Ірина", "0501112233", 12000m, new DateTime(2024, 3, 1), Qualification.Senior);

            Assert.IsTrue(master is IManicurist);
            Assert.IsTrue(master is IPedicurist);
            Assert.IsTrue(master is IComparable<Master>);
        }

        [TestMethod]
        public void PerformPedicure_TopMaster_AddsRevenueWithCoefficient()
        {
            UniversalMaster master = new UniversalMaster("Ірина", "0501112233", 12000m, new DateTime(2024, 3, 1), Qualification.Top);
            IPedicurist pedicurist = master;

            pedicurist.PerformPedicure(new Pedicure("Pedicure", 450m, 60, false));

            Assert.AreEqual(675m, master.Revenue);
        }
    }
}
