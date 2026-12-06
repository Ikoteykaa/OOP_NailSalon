using System;
using System.Collections.Generic;
using System.Text;

namespace NailSalon
{
    public class Appointment
    {
        private int id;
        private Client client;
        private Master master;
        private DateTime startTime;
        private AppointmentStatus status;
        private List<Procedure> procedures;

        public Appointment(int id, Client client, Master master, DateTime startTime)
        {
            throw new NotImplementedException();
        }
        public void AddProcedure(Procedure procedure)
        {
            throw new NotImplementedException();
        }
        public DateTime GetEndTime()
        {
            throw new NotImplementedException();
        }
        public decimal GetTotalPrice()
        {
            throw new NotImplementedException();
        }
        public bool OverlapsWith(Appointment other)
        {
            throw new NotImplementedException();
        }
        public void Cancel()
        {
            throw new NotImplementedException();
        }
        public void Complete()
        {
            throw new NotImplementedException();
        }

    }
}
