using System;
using System.Collections.Generic;
using System.Text;

namespace NailSalon
{
    public abstract class Employee : Person
    {
        private decimal baseSalary;
        private DateTime hireDate;
        public decimal BaseSalary
        {
            get { return baseSalary; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Базова зарплата не може бути від'ємною.");
                baseSalary = value;
            }
        }
        public DateTime HireDate
        {
            get { return hireDate; }
            set
            {
                if (value > DateTime.Now)
                    throw new ArgumentException("Дата прийому на роботу не може бути в майбутньому.");
                hireDate = value;
            }
        }
        public Employee(string name, string phoneNumber, decimal baseSalary, DateTime hireDate) : base(name, phoneNumber)
        {
            BaseSalary = baseSalary;
            HireDate = hireDate;
        }
        public abstract decimal CalculateSalary();
        public override string GetInfo()
        {
            return base.GetInfo() + $", працює з {HireDate:dd.MM.yyyy}";
        }
    }
}
