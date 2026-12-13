using System;
using System.Collections.Generic;
using System.Text;

namespace NailSalon
{
    public class PedicureMaster : Master, IPedicurist
    {
        public override string Role
        {
            get { return "Майстер педикюру"; }
        }
        public PedicureMaster(string name, string phoneNumber, decimal baseSalary, DateTime hireDate, Qualification qualification)
            : base(name, phoneNumber, baseSalary, hireDate, qualification)
        {

        }
        public override bool CanPerform(Procedure procedure)
        {
            return procedure is Pedicure;
        }
        public void PerformPedicure(Pedicure pedicure)
        {
            if (pedicure == null)
                throw new ArgumentNullException(nameof(pedicure));
            AddRevenue(pedicure.CalculatePrice(this));
        }
    }
}
