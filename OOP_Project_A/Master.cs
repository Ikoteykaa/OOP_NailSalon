using System;
using System.Collections.Generic;
using OOP_Project_A;

namespace NailSalon
{
    public abstract class Master : Employee
    {
        private Qualification qualification;
        private double salaryPercent;
        private decimal revenue;
        private WorkSchedule schedule;

        public Master(string name, string phoneNumber, decimal baseSalary, DateTime hireDate, Qualification qualification)
            : base(name, phoneNumber, baseSalary, hireDate)
        {
            throw new NotImplementedException();
        }

        public double GetPriceCoefficient()
        {
            throw new NotImplementedException();
        }

        public void AddRevenue(decimal amount)
        {
            throw new NotImplementedException();
        }

        public abstract bool CanPerform(Procedure procedure);

        public override decimal CalculateSalary()
        {
            throw new NotImplementedException();
        }
    }
}