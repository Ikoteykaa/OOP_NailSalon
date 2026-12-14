using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NailSalon;

namespace TestProject
{
    [TestClass]
    public class MasterTests
    {
        [TestMethod]
        public void GetPriceCoefficient_Junior_Returns0_8()
        {
            // Master абстрактний, тому тестуємо через нащадка ManicureMaster
            Master master = new ManicureMaster("Ольга", "0671112233", 10000m, new DateTime(2024, 3, 1), Qualification.Junior);

            Assert.AreEqual(0.8, master.GetPriceCoefficient(), 0.0001);
        }

        [TestMethod]
        public void GetPriceCoefficient_Top_Returns1_5()
        {
            Master master = new ManicureMaster("Ольга", "0671112233", 10000m, new DateTime(2024, 3, 1), Qualification.Top);

            Assert.AreEqual(1.5, master.GetPriceCoefficient(), 0.0001);
        }

        [TestMethod]
        public void CalculateSalary_WithRevenue_ReturnsBasePlusPercent()
        {
            Master master = new ManicureMaster("Ольга", "0671112233", 10000m, new DateTime(2024, 3, 1), Qualification.Middle);
            master.AddRevenue(5000m);

            Assert.AreEqual(12000m, master.CalculateSalary());
        }

        [TestMethod]
        public void AddRevenue_Negative_ThrowsArgumentException()
        {
            Master master = new ManicureMaster("Ольга", "0671112233", 10000m, new DateTime(2024, 3, 1), Qualification.Middle);

            Assert.Throws<ArgumentException>(() => master.AddRevenue(-100m));
        }

        [TestMethod]
        public void CompareTo_TopWithJunior_ReturnsPositive()
        {
            // IComparable<Master>
            Master top = new ManicureMaster("Ольга", "0671112233", 10000m, new DateTime(2024, 3, 1), Qualification.Top);
            Master junior = new PedicureMaster("Марія", "0672223344", 9000m, new DateTime(2024, 3, 1), Qualification.Junior);

            Assert.IsTrue(top.CompareTo(junior) > 0);
        }

        [TestMethod]
        public void Sort_ListOfMasters_SortsByQualification()
        {
            List<Master> masters = new List<Master>
            {
                new ManicureMaster("Ольга", "0671112233", 10000m, new DateTime(2024, 3, 1), Qualification.Top),
                new PedicureMaster("Марія", "0672223344", 9000m, new DateTime(2024, 3, 1), Qualification.Junior),
                new UniversalMaster("Ірина", "0501112233", 12000m, new DateTime(2024, 3, 1), Qualification.Senior)
            };

            masters.Sort();

            Assert.AreEqual(Qualification.Junior, masters[0].Qualification);
            Assert.AreEqual(Qualification.Top, masters[2].Qualification);
        }

        [TestMethod]
        public void Schedule_IsCreatedInsideMaster()
        {
            // Композиція: графік створюється в конструкторі майстра
            Master master = new ManicureMaster("Ольга", "0671112233", 10000m, new DateTime(2024, 3, 1), Qualification.Middle);

            Assert.IsNotNull(master.Schedule);
        }
    }
}
