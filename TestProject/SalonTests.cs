using NailSalon;

namespace TestProject
{
    [TestClass]
    public sealed class SalonTests
    {
        [TestMethod]
        public void CancelAppointment_NonExistingId_ReturnsFalse()
        {
            // Arrange — створюємо салон
            Salon salon = new Salon("Nail Studio", "Kharkiv, Sumska 10", "+380501234567", 1.0);

            // Act — пробуємо скасувати запис, якого не існує
            bool result = salon.CancelAppointment(999);

            // Assert — очікуємо false, бо скасовувати нічого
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


    }
}
