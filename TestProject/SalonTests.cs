using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NailSalon;

namespace TestProject
{
    [TestClass]
    public sealed class SalonTests
    {
        [TestMethod]
        public void CancelAppointment_NonExistingId_ReturnsFalse()
        {
            Salon salon = new Salon("Nail Studio", "Kharkiv, Sumska 10", "+380501234567", 1.0);
            bool result = salon.CancelAppointment(999);

            Assert.IsFalse(result);
        }
        [TestMethod]
        public void CreateAppointment_ValidData_ReturnsAppointment()
        {
            Salon salon = new Salon("Nail Studio", "Kharkiv, Sumska 10", "+380501234567", 1.0);
            Client client = new Client("Jane Doe", "+380501234567");
            ManicureMaster master = new ManicureMaster("John Smith", "+380501234467", 10000m,new DateTime(2026,12,8), Qualification.Middle);

            salon.AddClient(client);
            salon.AddMaster(master);
            Assert.IsNotNull(salon.CreateAppointment(client, master, new DateTime(2026, 12, 8, 10, 0, 0)));

        }
        [TestMethod]
        public void CreateAppointment_AddsAppointmentToMasterAppointments()
        {
            Salon salon = new Salon("Nail Studio", "Kharkiv, Sumska 10", "+380501234567", 1.0);
            Client client = new Client("Jane Doe", "+380501234567");
            ManicureMaster master = new ManicureMaster("John Smith", "+380501234467", 10000m, new DateTime(2026, 12, 8), Qualification.Middle);
            salon.AddClient(client);
            salon.AddMaster(master);
            
            salon.CreateAppointment(client,master,new DateTime(2026, 12, 8, 10, 0, 0));
            List<Appointment> appointments = salon.GetMasterAppointments(master);

            Assert.AreEqual(1,appointments.Count);
        }
        [TestMethod]
        public void GetMasterAppointments_NoAppointments_ReturnsEmptyList()
        {
            Salon salon = new Salon("Nail Studio", "Kharkiv, Sumska 10", "+380501234567", 1.0);
            ManicureMaster master = new ManicureMaster("John Smith", "+380501234467", 10000m, new DateTime(2026, 12, 8), Qualification.Middle);
            salon.AddMaster(master);

            List<Appointment> result = salon.GetMasterAppointments(master);

            Assert.AreEqual(0, result.Count);
        }
        [TestMethod]
        public void AddMaster_Null_ThrowsArgumentNullException()
        {
            Salon salon = new Salon("Nail Studio", "Kharkiv, Sumska 10", "+380501234567", 1.0);
            try
            {
                salon.AddMaster(null);
                Assert.Fail("Expected ArgumentNullException");
            }
                        catch (ArgumentNullException)
            {
                // Expected exception
            }
        }
        [TestMethod]
        public void AddClient_Null_ThrowsArgumentNullException()
        {
            Salon salon = new Salon("Nail Studio", "Kharkiv, Sumska 10", "+380501234567", 1.0);
            try
            {
                salon.AddClient(null);
                Assert.Fail("Expected ArgumentNullException");
            }
            catch (ArgumentNullException)
            {
                // Expected exception
            }
        }

        // ---- Допоміжні методи для тестів частини С ----
        private Salon CreateSalon(out Client client, out ManicureMaster master)
        {
            Salon salon = new Salon("Nail Studio", "Kharkiv, Sumska 10", "+380501234567", 1.0);
            client = new Client("Jane Doe", "+380501234567");
            master = new ManicureMaster("John Smith", "+380501234467", 10000m, new DateTime(2024, 3, 1), Qualification.Middle);
            salon.AddClient(client);
            salon.AddMaster(master);
            return salon;
        }

        private List<Procedure> OneManicure()
        {
            return new List<Procedure> { new Manicure("Hygienic manicure", 350m, 45, false) };
        }

        [TestMethod]
        public void CreateAppointment_RaisesAppointmentCreatedEvent()
        {
            Salon salon = CreateSalon(out Client client, out ManicureMaster master);
            Appointment? received = null;
            salon.AppointmentCreated += a => received = a;   // підписка на подію

            Appointment created = salon.CreateAppointment(client, master, new DateTime(2026, 12, 8, 10, 0, 0));

            Assert.AreSame(created, received);
        }

        [TestMethod]
        public void CancelAppointment_RaisesAppointmentCancelledEvent()
        {
            Salon salon = CreateSalon(out Client client, out ManicureMaster master);
            Appointment created = salon.CreateAppointment(client, master, new DateTime(2026, 12, 8, 10, 0, 0));
            int calls = 0;
            salon.AppointmentCancelled += a => calls++;

            bool result = salon.CancelAppointment(created.Id);

            Assert.IsTrue(result);
            Assert.AreEqual(1, calls);
            Assert.AreEqual(AppointmentStatus.Cancelled, created.Status);
        }

        [TestMethod]
        public void CompleteAppointment_RaisesAppointmentCompletedEvent()
        {
            Salon salon = CreateSalon(out Client client, out ManicureMaster master);
            Appointment created = salon.CreateAppointment(client, master, new DateTime(2026, 12, 8, 10, 0, 0), OneManicure());
            bool eventRaised = false;
            salon.AppointmentCompleted += a => eventRaised = true;

            bool result = salon.CompleteAppointment(created.Id);

            Assert.IsTrue(result);
            Assert.IsTrue(eventRaised);
            Assert.AreEqual(350m, master.Revenue);
        }

        [TestMethod]
        public void Logger_ActionDelegate_ReceivesMessage()
        {
            Salon salon = CreateSalon(out Client client, out ManicureMaster master);
            List<string> messages = new List<string>();
            salon.Logger = message => messages.Add(message);   // делегат Action<string>

            salon.CreateAppointment(client, master, new DateTime(2026, 12, 8, 10, 0, 0));

            Assert.AreEqual(1, messages.Count);
        }

        [TestMethod]
        public void FindMasters_FuncDelegate_ReturnsOnlyTopMasters()
        {
            Salon salon = new Salon("Nail Studio", "Kharkiv, Sumska 10", "+380501234567", 1.0);
            salon.AddMaster(new ManicureMaster("Ольга", "0671112233", 10000m, new DateTime(2024, 3, 1), Qualification.Top));
            salon.AddMaster(new PedicureMaster("Марія", "0672223344", 9000m, new DateTime(2024, 3, 1), Qualification.Junior));

            List<Master> result = salon.FindMasters(m => m.Qualification == Qualification.Top);   // Func<Master, bool>

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Ольга", result[0].Name);
        }

        [TestMethod]
        public void FindAppointments_PredicateDelegate_ReturnsCancelled()
        {
            Salon salon = CreateSalon(out Client client, out ManicureMaster master);
            Appointment first = salon.CreateAppointment(client, master, new DateTime(2026, 12, 8, 10, 0, 0), OneManicure());
            salon.CreateAppointment(client, master, new DateTime(2026, 12, 8, 12, 0, 0), OneManicure());
            salon.CancelAppointment(first.Id);

            List<Appointment> cancelled = salon.FindAppointments(a => a.Status == AppointmentStatus.Cancelled);   // Predicate<Appointment>

            Assert.AreEqual(1, cancelled.Count);
            Assert.AreEqual(first.Id, cancelled[0].Id);
        }

        [TestMethod]
        public void CreateAppointment_OverlappingTime_ThrowsInvalidOperationException()
        {
            Salon salon = CreateSalon(out Client client, out ManicureMaster master);
            salon.CreateAppointment(client, master, new DateTime(2026, 12, 8, 10, 0, 0), OneManicure());

            Assert.Throws<InvalidOperationException>(() =>
                salon.CreateAppointment(client, master, new DateTime(2026, 12, 8, 10, 30, 0), OneManicure()));
        }

        [TestMethod]
        public void CreateAppointment_MasterDayOff_ThrowsInvalidOperationException()
        {
            Salon salon = CreateSalon(out Client client, out ManicureMaster master);

            // 13.12.2026 — неділя, за графіком за замовчуванням вихідний
            Assert.Throws<InvalidOperationException>(() =>
                salon.CreateAppointment(client, master, new DateTime(2026, 12, 13, 10, 0, 0), OneManicure()));
        }

        [TestMethod]
        public void CreateAppointment_ClientNotInSalon_ThrowsInvalidOperationException()
        {
            Salon salon = CreateSalon(out Client client, out ManicureMaster master);
            Client stranger = new Client("Олена", "0991234567");

            Assert.Throws<InvalidOperationException>(() =>
                salon.CreateAppointment(stranger, master, new DateTime(2026, 12, 8, 10, 0, 0)));
        }

        [TestMethod]
        public void GetMastersByQualification_ReturnsTopFirst()
        {
            Salon salon = new Salon("Nail Studio", "Kharkiv, Sumska 10", "+380501234567", 1.0);
            salon.AddMaster(new PedicureMaster("Марія", "0672223344", 9000m, new DateTime(2024, 3, 1), Qualification.Junior));
            salon.AddMaster(new ManicureMaster("Ольга", "0671112233", 10000m, new DateTime(2024, 3, 1), Qualification.Top));

            List<Master> sorted = salon.GetMastersByQualification();

            Assert.AreEqual(Qualification.Top, sorted[0].Qualification);
        }

        [TestMethod]
        public void GetFinalPrice_RegionCoefficient_IsApplied()
        {
            Salon salon = new Salon("Nail Studio", "Kyiv, Khreshchatyk 1", "+380501234567", 1.2);
            Client client = new Client("Jane Doe", "+380501234567");
            ManicureMaster master = new ManicureMaster("John Smith", "+380501234467", 10000m, new DateTime(2024, 3, 1), Qualification.Middle);
            salon.AddClient(client);
            salon.AddMaster(master);
            Appointment appointment = salon.CreateAppointment(client, master, new DateTime(2026, 12, 8, 10, 0, 0), OneManicure());

            Assert.AreEqual(420m, salon.GetFinalPrice(appointment));
        }
    }
}
