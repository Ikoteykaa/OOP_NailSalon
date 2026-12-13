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
        public int VisitsCount
        {
            get { return visitsCount; }
        }
        public double DiscountPercent
        {
            get { return discountPercent; }
        }
        public override string Role
        {
            get { return "Клієнт"; }
        }
        public Client(string name, string phoneNumber) : base(name, phoneNumber)
        {
            visitsCount = 0;
            discountPercent = 0.0;
        }
        public void AddVisit()
        {
            visitsCount++;
            discountPercent = GetDiscount();
        }
        public double GetDiscount()
        {
            if (visitsCount >= 10) return 10;
            if(visitsCount>=5) return 5;
            return 0;
        }
        public override string GetInfo()
        {
            return $"{base.GetInfo()}, Візити: {visitsCount}, Знижка: {discountPercent}%";
        }
    }
}
