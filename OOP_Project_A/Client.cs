using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace NailSalon
{
    public class Client : Person
    {
        private int visitsCount;
        private double discountPercent;
        public Client(string name, string phoneNumber) : base(name, phoneNumber)
        {
            throw new NotImplementedException();
        }
        public void AddVisit()
        {
            throw new NotImplementedException();
        }
        public double GetDiscount()
        {
            throw new NotImplementedException();
        }
    }
}
