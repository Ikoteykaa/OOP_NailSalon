using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NailSalon;

namespace TestProject
{
    [TestClass]
    public class AdministratorTests
    {
        [TestMethod]
        public void CalculateSalary_ReturnsBaseSalary()
        {
            Administrator admin = new Administrator("Катерина", "0661234567", 15000m, new DateTime(2024, 3, 1));

            Assert.AreEqual(15000m, admin.CalculateSalary());
        }

        [TestMethod]
        public void Role_ReturnsAdministrator()
        {
            Administrator admin = new Administrator("Катерина", "0661234567", 15000m, new DateTime(2024, 3, 1));

            Assert.AreEqual("Адміністратор", admin.Role);
        }

        [TestMethod]
        public void BaseSalary_Changed_SalaryChanges()
        {
            Administrator admin = new Administrator("Катерина", "0661234567", 15000m, new DateTime(2024, 3, 1));

            admin.BaseSalary = 17000m;

            Assert.AreEqual(17000m, admin.CalculateSalary());
        }
    }
}
