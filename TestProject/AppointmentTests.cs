using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NailSalon;

namespace TestProject
{
    [TestClass]
    public class AppointmentTests
    {
        private Appointment CreateAppointment(DateTime start)
        {
            Client client = new Client("Анна", "0931234567");
            ManicureMaster master = new ManicureMaster("Ольга", "0671112233", 10000m, new DateTime(2024, 3, 1), Qualification.Middle);
            return new Appointment(1, client, master, start);
        }

        [TestMethod]
        public void GetTotalPrice_OneManicureMiddleMaster_Returns350()
        {
            Appointment appointment = CreateAppointment(new DateTime(2026, 12, 10, 10, 0, 0));
            appointment.AddProcedure(new Manicure("Hygienic manicure", 350m, 45, false));

            Assert.AreEqual(350m, appointment.GetTotalPrice());
        }

        [TestMethod]
        public void GetTotalPrice_NoProcedures_ReturnsZero()
        {
            Appointment appointment = CreateAppointment(new DateTime(2026, 12, 10, 10, 0, 0));

            Assert.AreEqual(0m, appointment.GetTotalPrice());
        }

        [TestMethod]
        public void GetEndTime_Manicure45Minutes_ReturnsStartPlus45()
        {
            Appointment appointment = CreateAppointment(new DateTime(2026, 12, 10, 10, 0, 0));
            appointment.AddProcedure(new Manicure("Hygienic manicure", 350m, 45, false));

            Assert.AreEqual(new DateTime(2026, 12, 10, 10, 45, 0), appointment.GetEndTime());
        }

        [TestMethod]
        public void OverlapsWith_IntersectingTime_ReturnsTrue()
        {
            Appointment first = CreateAppointment(new DateTime(2026, 12, 10, 10, 0, 0));
            first.AddProcedure(new Manicure("Hygienic manicure", 350m, 45, false));
            Appointment second = CreateAppointment(new DateTime(2026, 12, 10, 10, 30, 0));
            second.AddProcedure(new Manicure("Hygienic manicure", 350m, 45, false));

            Assert.IsTrue(first.OverlapsWith(second));
        }

        [TestMethod]
        public void OverlapsWith_SequentialTime_ReturnsFalse()
        {
            Appointment first = CreateAppointment(new DateTime(2026, 12, 10, 10, 0, 0));
            first.AddProcedure(new Manicure("Hygienic manicure", 350m, 45, false));
            Appointment second = CreateAppointment(new DateTime(2026, 12, 10, 11, 0, 0));
            second.AddProcedure(new Manicure("Hygienic manicure", 350m, 45, false));

            Assert.IsFalse(first.OverlapsWith(second));
        }

        [TestMethod]
        public void AddProcedure_Null_ThrowsArgumentNullException()
        {
            Appointment appointment = CreateAppointment(new DateTime(2026, 12, 10, 10, 0, 0));

            Assert.Throws<ArgumentNullException>(() => appointment.AddProcedure(null!));
        }

        [TestMethod]
        public void AddProcedure_MasterCannotPerform_ThrowsInvalidOperationException()
        {
            Appointment appointment = CreateAppointment(new DateTime(2026, 12, 10, 10, 0, 0));

            Assert.Throws<InvalidOperationException>(() => appointment.AddProcedure(new Pedicure("Pedicure", 450m, 60, false)));
        }

        [TestMethod]
        public void AddProcedure_AddsCopyNotOriginal()
        {
            Appointment appointment = CreateAppointment(new DateTime(2026, 12, 10, 10, 0, 0));
            Manicure fromPriceList = new Manicure("Hygienic manicure", 350m, 45, false);

            Procedure added = appointment.AddProcedure(fromPriceList);
            added.AddOption("Gel polish coating", 300m, 40, 1);

            Assert.AreNotSame(fromPriceList, added);
            Assert.AreEqual(0, fromPriceList.Options.Count);
            Assert.AreEqual(650m, appointment.GetTotalPrice());
        }

        [TestMethod]
        public void Complete_AddsVisitToClientAndRevenueToMaster()
        {
            Appointment appointment = CreateAppointment(new DateTime(2026, 12, 10, 10, 0, 0));
            appointment.AddProcedure(new Manicure("Hygienic manicure", 350m, 45, false));

            appointment.Complete();

            Assert.AreEqual(AppointmentStatus.Completed, appointment.Status);
            Assert.AreEqual(1, appointment.Client.VisitsCount);
            Assert.AreEqual(350m, appointment.Master.Revenue);
        }

        [TestMethod]
        public void Cancel_CompletedAppointment_ThrowsInvalidOperationException()
        {
            Appointment appointment = CreateAppointment(new DateTime(2026, 12, 10, 10, 0, 0));
            appointment.AddProcedure(new Manicure("Hygienic manicure", 350m, 45, false));
            appointment.Complete();

            Assert.Throws<InvalidOperationException>(() => appointment.Cancel());
        }
    }
}
