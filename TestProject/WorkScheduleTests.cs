using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NailSalon;

namespace TestProject
{
    [TestClass]
    public class WorkScheduleTests
    {
        [TestMethod]
        public void DefaultSchedule_MondayMorning_IsWorking()
        {
            WorkSchedule schedule = new WorkSchedule();

            // 07.12.2026 — понеділок
            Assert.IsTrue(schedule.IsWorking(new DateTime(2026, 12, 7, 10, 0, 0)));
        }

        [TestMethod]
        public void DefaultSchedule_Sunday_IsNotWorking()
        {
            WorkSchedule schedule = new WorkSchedule();

            // 13.12.2026 — неділя
            Assert.IsFalse(schedule.IsWorking(new DateTime(2026, 12, 13, 10, 0, 0)));
        }

        [TestMethod]
        public void IsWorking_WorkDayWithinHours_ReturnsTrue()
        {
            WorkSchedule schedule = new WorkSchedule();
            schedule.SetWorkDays(new List<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Thursday });
            schedule.SetHours(new TimeSpan(9, 0, 0), new TimeSpan(18, 0, 0));

            // 10.12.2026 — четвер
            Assert.IsTrue(schedule.IsWorking(new DateTime(2026, 12, 10, 12, 0, 0)));
        }

        [TestMethod]
        public void IsWorking_DayOff_ReturnsFalse()
        {
            WorkSchedule schedule = new WorkSchedule();
            schedule.SetWorkDays(new List<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Thursday });
            schedule.SetHours(new TimeSpan(9, 0, 0), new TimeSpan(18, 0, 0));

            // 12.12.2026 — субота
            Assert.IsFalse(schedule.IsWorking(new DateTime(2026, 12, 12, 12, 0, 0)));
        }

        [TestMethod]
        public void IsWorking_IntervalEndsAfterWorkHours_ReturnsFalse()
        {
            WorkSchedule schedule = new WorkSchedule();

            // перевантажений IsWorking(start, end): 17:30–18:30 виходить за 18:00
            Assert.IsFalse(schedule.IsWorking(new DateTime(2026, 12, 7, 17, 30, 0), new DateTime(2026, 12, 7, 18, 30, 0)));
        }

        [TestMethod]
        public void SetHours_StartAfterEnd_ThrowsArgumentException()
        {
            WorkSchedule schedule = new WorkSchedule();

            Assert.Throws<ArgumentException>(() => schedule.SetHours(new TimeSpan(18, 0, 0), new TimeSpan(9, 0, 0)));
        }

        [TestMethod]
        public void SetWorkDays_Empty_ThrowsArgumentException()
        {
            WorkSchedule schedule = new WorkSchedule();

            Assert.Throws<ArgumentException>(() => schedule.SetWorkDays(new List<DayOfWeek>()));
        }
    }
}
