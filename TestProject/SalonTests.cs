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

    }
}
