using System;
using System.Collections.Generic;
using System.Text;

namespace NailSalon
{
    public class Administrator : Employee
    {
        public override string Role
        {
            get { return "Адміністратор"; }
        }

        public Administrator(string name, string phoneNumber, decimal baseSalary, DateTime hireDate) : base(name, phoneNumber, baseSalary, hireDate)
        {
 
        }

        public override decimal CalculateSalary()
        {
            return BaseSalary;
        }
    }
}
