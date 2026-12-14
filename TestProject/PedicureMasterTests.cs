using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NailSalon;

namespace TestProject
{
    [TestClass]
    public class PedicureMasterTests
    {
        [TestMethod]
        public void Role_ReturnsPedicureMaster()
        {
            PedicureMaster master = new PedicureMaster("Марія", "0672223344", 9000m, new DateTime(2024, 3, 1), Qualification.Middle);

            Assert.AreEqual("Майстер педикюру", master.Role);
        }

        [TestMethod]
        public void CanPerform_Pedicure_ReturnsTrue()
        {
            PedicureMaster master = new PedicureMaster("Марія", "0672223344", 9000m, new DateTime(2024, 3, 1), Qualification.Middle);

            Assert.IsTrue(master.CanPerform(new Pedicure("Pedicure", 450m, 60, false)));
        }

        [TestMethod]
        public void CanPerform_Manicure_ReturnsFalse()
        {
            PedicureMaster master = new PedicureMaster("Марія", "0672223344", 9000m, new DateTime(2024, 3, 1), Qualification.Middle);

            Assert.IsFalse(master.CanPerform(new Manicure("Hygienic manicure", 350m, 45, false)));
        }

        [TestMethod]
        public void PerformPedicure_AddsRevenue()
        {
            PedicureMaster master = new PedicureMaster("Марія", "0672223344", 9000m, new DateTime(2024, 3, 1), Qualification.Middle);

            master.PerformPedicure(new Pedicure("Pedicure", 450m, 60, false));

            Assert.AreEqual(450m, master.Revenue);
        }

        [TestMethod]
        public void Implements_OnlyPedicuristInterface()
        {
            Master master = new PedicureMaster("Марія", "0672223344", 9000m, new DateTime(2024, 3, 1), Qualification.Middle);

            Assert.IsTrue(master is IPedicurist);
            Assert.IsFalse(master is IManicurist);
        }
    }
}
