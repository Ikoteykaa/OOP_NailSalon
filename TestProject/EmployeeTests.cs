using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NailSalon;

namespace TestProject
{
    [TestClass]
    public class EmployeeTests
    {
        [TestMethod]
        public void Constructor_NegativeBaseSalary_ThrowsArgumentException()
        {
            // Employee абстрактний, тому тестуємо через нащадка Administrator
            Assert.Throws<ArgumentException>(() => new Administrator("Катерина", "0661234567", -1000m, new DateTime(2024, 3, 1)));
        }

        [TestMethod]
        public void Constructor_FutureHireDate_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new Administrator("Катерина", "0661234567", 15000m, DateTime.Today.AddDays(10)));
        }

        [TestMethod]
        public void GetInfo_ContainsHireDate()
        {
            Employee employee = new Administrator("Катерина", "0661234567", 15000m, new DateTime(2024, 3, 1));

            StringAssert.Contains(employee.GetInfo(), "01.03.2024");
        }

        [TestMethod]
        public void CalculateSalary_ThroughEmployeeVariable_UsesDerivedVersion()
        {
            // Поліморфізм: виклик через тип Employee, виконується версія нащадка
            List<Employee> staff = new List<Employee>
            {
                new Administrator("Катерина", "0661234567", 15000m, new DateTime(2024, 3, 1)),
                new UniversalMaster("Ірина", "0501112233", 12000m, new DateTime(2024, 3, 1), Qualification.Senior)
            };

            decimal total = 0;
            foreach (Employee e in staff) total += e.CalculateSalary();

            Assert.AreEqual(27000m, total);
        }
    }
}
