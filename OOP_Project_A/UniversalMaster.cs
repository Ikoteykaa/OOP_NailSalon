using System;
using OOP_Project_A;

namespace NailSalon
{
    public class UniversalMaster : Master, IManicurist, IPedicurist
    {
        public UniversalMaster(string name, string phoneNumber, decimal baseSalary, DateTime hireDate, Qualification qualification)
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

        public void PerformPedicure(Pedicure pedicure)
        {
            throw new NotImplementedException();
        }
    }
}