using System;
using System.Collections.Generic;
using System.Text;

namespace NailSalon
{
    public class PedicureMaster : Master, IPedicurist
    {
        public PedicureMaster(string name, string phoneNumber, decimal baseSalary, DateTime hireDate, Qualification qualification)
            : base(name, phoneNumber, baseSalary, hireDate, qualification)
        {
            throw new NotImplementedException();
        }
        public override bool CanPerform(Procedure procedure)
        {
            throw new NotImplementedException();
        }
        public void PerformPedicure(Pedicure pedicure)
        {
            throw new NotImplementedException();
        }
    }
}
