using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NailSalon;

namespace TestProject
{
    [TestClass]
    public class ManicureMasterTests
    {
        [TestMethod]
        public void CanPerform_Manicure_ReturnsTrue()
        {
            ManicureMaster master = new ManicureMaster("Ольга", "0671112233", 10000m, new DateTime(2024, 3, 1), Qualification.Middle);

            Assert.IsTrue(master.CanPerform(new Manicure("Hygienic manicure", 350m, 45, false)));
        }

        [TestMethod]
        public void CanPerform_NailExtension_ReturnsTrue()
        {
            ManicureMaster master = new ManicureMaster("Ольга", "0671112233", 10000m, new DateTime(2024, 3, 1), Qualification.Middle);

            Assert.IsTrue(master.CanPerform(new NailExtension("Extension", 900m, 150, 2, false)));
        }

        [TestMethod]
        public void CanPerform_Pedicure_ReturnsFalse()
        {
            ManicureMaster master = new ManicureMaster("Ольга", "0671112233", 10000m, new DateTime(2024, 3, 1), Qualification.Middle);

            Assert.IsFalse(master.CanPerform(new Pedicure("Pedicure", 450m, 60, false)));
        }

        [TestMethod]
        public void PerformManicure_AddsRevenue()
        {
            ManicureMaster master = new ManicureMaster("Ольга", "0671112233", 10000m, new DateTime(2024, 3, 1), Qualification.Middle);

            master.PerformManicure(new Manicure("Hygienic manicure", 350m, 45, false));

            Assert.AreEqual(350m, master.Revenue);
        }

        [TestMethod]
        public void PerformManicure_ThroughInterfaceVariable_AddsRevenue()
        {
            // Змінна типу інтерфейсу
            ManicureMaster master = new ManicureMaster("Ольга", "0671112233", 10000m, new DateTime(2024, 3, 1), Qualification.Top);
            IManicurist manicurist = master;

            manicurist.PerformManicure(new Manicure("Hygienic manicure", 350m, 45, false));

            Assert.AreEqual(525m, master.Revenue);
        }

        [TestMethod]
        public void PerformManicure_Null_ThrowsArgumentNullException()
        {
            ManicureMaster master = new ManicureMaster("Ольга", "0671112233", 10000m, new DateTime(2024, 3, 1), Qualification.Middle);

            Assert.Throws<ArgumentNullException>(() => master.PerformManicure(null!));
        }
    }
}
