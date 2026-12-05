using System;
using System.Collections.Generic;
using System.Text;

namespace NailSalon
{
    public abstract class Employee : Person
    {
        private decimal baseSalary;
        private DateTime hireDate;
        public Employee(string name, string phoneNumber, decimal baseSalary, DateTime hireDate) : base(name, phoneNumber)
        {
            throw new NotImplementedException();
        }
        public abstract decimal CalculateSalary();
    }
}
