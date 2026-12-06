using System;
using System.Collections.Generic;
using System.Text;

namespace NailSalon
{
    public class Salon
    {
        private string name;
        private string address;
        private string phoneNumber;
        private double regionCoefficient;
        private List<Master> masters;
        private List<Administrator> administrators;
        private List<Client> clients;
        private List<Procedure> priceList;
        private List<Appointment> appointments;

        public Salon(string name, string address, string phoneNumber, double ratingCoefficient)
        {
            throw new NotImplementedException();
        }
        public void AddMaster(Master master)
        {
            throw new NotImplementedException();
        }
        public void AddAdministrator(Administrator administrator)
        {
            throw new NotImplementedException();
        }
        public void AddClient(Client client)
        {
            throw new NotImplementedException();
        }
        public void AddProcedure(Procedure procedure)
        {
            throw new NotImplementedException();
        }
        public Appointment CreateAppointment(Client client, Master master, DateTime startTime)
        {
            throw new NotImplementedException();
        }
        public bool CancelAppointment(int id)
        {
            throw new NotImplementedException();
        }
        public List<Appointment> GetMasterAppointments(Master master)
        {
            throw new NotImplementedException();
        }

    }
}
