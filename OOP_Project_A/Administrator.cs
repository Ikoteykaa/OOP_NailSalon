using System;
using System.Collections.Generic;
using System.Text;

namespace NailSalon
{
    public class Administrator : Employee
    {
        public Administrator(string name, string phoneNumber, decimal baseSalary, DateTime hireDate) : base(name, phoneNumber, baseSalary, hireDate)
        {
            throw new NotImplementedException();
        }

        public override decimal CalculateSalary()
        {
            throw new NotImplementedException();
        }
    }
}
