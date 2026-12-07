using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NailSalon;

namespace TestProject
{
    [TestClass]
    public class MasterTests
    {
        private readonly DateTime hireDate = new DateTime(2024, 3, 1);

        [TestMethod]
        public void GetPriceCoefficient_Junior_Returns0_8()
        {
            ManicureMaster master = new ManicureMaster("Olha", "+380671112233", 10000m, hireDate, Qualification.Junior);

            Assert.AreEqual(0.8, master.GetPriceCoefficient(), 0.0001);
        }

        [TestMethod]
        public void GetPriceCoefficient_Top_Returns1_5()
        {
            ManicureMaster master = new ManicureMaster("Olha", "+380671112233", 10000m, hireDate, Qualification.Top);

            Assert.AreEqual(1.5, master.GetPriceCoefficient(), 0.0001);
        }

        [TestMethod]
        public void CanPerform_ManicureMasterAndPedicure_ReturnsFalse()
        {
            ManicureMaster master = new ManicureMaster("Olha", "+380671112233", 10000m, hireDate, Qualification.Middle);
            Pedicure pedicure = new Pedicure("Pedicure", 450m, 60, false);

            Assert.IsFalse(master.CanPerform(pedicure));
        }

        [TestMethod]
        public void CanPerform_UniversalMasterAndPedicure_ReturnsTrue()
        {
            UniversalMaster master = new UniversalMaster("Iryna", "+380501112233", 12000m, hireDate, Qualification.Senior);
            Pedicure pedicure = new Pedicure("Pedicure", 450m, 60, false);

            Assert.IsTrue(master.CanPerform(pedicure));
        }

        [TestMethod]
        public void CalculateSalary_MasterWithRevenue_ReturnsBasePlusPercent()
        {
            ManicureMaster master = new ManicureMaster("Olha", "+380671112233", 10000m, hireDate, Qualification.Middle);
            master.AddRevenue(5000m);

            decimal salary = master.CalculateSalary();

            Assert.AreEqual(12000m, salary);
        }

        [TestMethod]
        public void CalculateSalary_Administrator_ReturnsBaseSalary()
        {
            Administrator admin = new Administrator("Kateryna", "+380661234567", 15000m, hireDate);

            decimal salary = admin.CalculateSalary();

            Assert.AreEqual(15000m, salary);
        }

        [TestMethod]
        public void IsWorking_WorkDayWithinHours_ReturnsTrue()
        {
            WorkSchedule schedule = new WorkSchedule();
            schedule.SetWorkDays(new List<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Thursday });
            schedule.SetHours(new TimeSpan(9, 0, 0), new TimeSpan(18, 0, 0));

            bool result = schedule.IsWorking(new DateTime(2026, 12, 10, 12, 0, 0));

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void IsWorking_DayOff_ReturnsFalse()
        {
            WorkSchedule schedule = new WorkSchedule();
            schedule.SetWorkDays(new List<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Thursday });
            schedule.SetHours(new TimeSpan(9, 0, 0), new TimeSpan(18, 0, 0));

            bool result = schedule.IsWorking(new DateTime(2026, 12, 12, 12, 0, 0));

            Assert.IsFalse(result);
        }
    }
}