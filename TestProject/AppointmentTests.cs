using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NailSalon;

namespace TestProject
{
    [TestClass]
    public class AppointmentTests
    {
        private Appointment CreateAppointment(DateTime start)
        {
            Client client = new Client("Anna", "+380931234567");
            ManicureMaster master = new ManicureMaster("Olha", "+380671112233", 10000m, new DateTime(2024, 3, 1), Qualification.Middle);
            return new Appointment(1, client, master, start);
        }

        [TestMethod]
        public void GetTotalPrice_OneManicureMiddleMaster_Returns350()
        {
            Appointment appointment = CreateAppointment(new DateTime(2026, 12, 10, 10, 0, 0));
            appointment.AddProcedure(new Manicure("Hygienic manicure", 350m, 45, false));

            decimal price = appointment.GetTotalPrice();

            Assert.AreEqual(350m, price);
        }

        [TestMethod]
        public void GetTotalPrice_NoProcedures_ReturnsZero()
        {
            Appointment appointment = CreateAppointment(new DateTime(2026, 12, 10, 10, 0, 0));

            decimal price = appointment.GetTotalPrice();

            Assert.AreEqual(0m, price);
        }

        [TestMethod]
        public void GetEndTime_Manicure45Minutes_ReturnsStartPlus45()
        {
            DateTime start = new DateTime(2026, 12, 10, 10, 0, 0);
            Appointment appointment = CreateAppointment(start);
            appointment.AddProcedure(new Manicure("Hygienic manicure", 350m, 45, false));

            DateTime end = appointment.GetEndTime();

            Assert.AreEqual(new DateTime(2026, 12, 10, 10, 45, 0), end);
        }

        [TestMethod]
        public void OverlapsWith_IntersectingTime_ReturnsTrue()
        {
            Appointment first = CreateAppointment(new DateTime(2026, 12, 10, 10, 0, 0));
            first.AddProcedure(new Manicure("Hygienic manicure", 350m, 45, false));
            Appointment second = CreateAppointment(new DateTime(2026, 12, 10, 10, 30, 0));
            second.AddProcedure(new Manicure("Hygienic manicure", 350m, 45, false));

            bool result = first.OverlapsWith(second);

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void OverlapsWith_SequentialTime_ReturnsFalse()
        {
            Appointment first = CreateAppointment(new DateTime(2026, 12, 10, 10, 0, 0));
            first.AddProcedure(new Manicure("Hygienic manicure", 350m, 45, false));
            Appointment second = CreateAppointment(new DateTime(2026, 12, 10, 11, 0, 0));
            second.AddProcedure(new Manicure("Hygienic manicure", 350m, 45, false));

            bool result = first.OverlapsWith(second);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void AddProcedure_Null_ThrowsArgumentNullException()
        {
            Appointment appointment = CreateAppointment(new DateTime(2026, 12, 10, 10, 0, 0));

            try
            {
                appointment.AddProcedure(null);
                Assert.Fail("Expected ArgumentNullException");
            }
            catch (ArgumentNullException)
            {
            }
        }
    }
}