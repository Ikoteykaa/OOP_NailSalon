using System;
using System.Collections.Generic;
using System.Text;

namespace NailSalon
{
    public class ManicureMaster : Master, IManicurist
    {
        public ManicureMaster(string name, string phoneNumber, decimal baseSalary, DateTime hireDate, Qualification qualification)
            : base(name, phoneNumber, baseSalary, hireDate, qualification)
        {
            throw new NotImplementedException();
        }

        public override bool CanPerform(Procedure procedure)
        {
            throw new NotImplementedException();
        }
        public void PerformManicure(Manicure manicure)
        {
            throw new NotImplementedException();
        }
    }
}
