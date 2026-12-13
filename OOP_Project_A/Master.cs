using System;
using System.Collections.Generic;
using NailSalon;

namespace NailSalon
{
    public abstract class Master : Employee, IComparable<Master>
    {
        private Qualification qualification;
        private double salaryPercent;
        private decimal revenue;
        private WorkSchedule schedule;

        public Qualification Qualification
        {
            get { return qualification; }
            set
            {
                if(!Enum.IsDefined(typeof(Qualification), value))
                    throw new ArgumentException("Невірна кваліфікація.");
                qualification = value;
            }
        }
        public double SalaryPercent
        {
            get { return salaryPercent; }
            set
            {
                if (value < 0 || value > 1)
                    throw new ArgumentOutOfRangeException(nameof(value), "Відсоток має бути від 0 до 1.");
                salaryPercent = value;
            }
        }
        public decimal Revenue
        {
            get { return revenue; }
        }
        public WorkSchedule Schedule
        {
            get { return schedule; }
        }
        public Master(string name, string phoneNumber, decimal baseSalary, DateTime hireDate, Qualification qualification)
            : base(name, phoneNumber, baseSalary, hireDate)
        {
            Qualification = qualification;
            salaryPercent = 0.4;
            revenue = 0;
            schedule = new WorkSchedule();
        }

        public double GetPriceCoefficient()
        {
            switch (qualification)
            {
                case Qualification.Junior: return 0.8;
                case Qualification.Middle: return 1.0;
                case Qualification.Senior: return 1.2;
                case Qualification.Top: return 1.5;
                default: return 1.0;
            }
        }

        public void AddRevenue(decimal amount)
        {
            if (amount < 0)
                throw new ArgumentException("Сума виручки не може бути від'ємною.");
            revenue += amount;
        }

        public abstract bool CanPerform(Procedure procedure);

        public override decimal CalculateSalary()
        {
            return BaseSalary + revenue * (decimal)salaryPercent;
        }
        public int CompareTo(Master? other)
        {
            if (other == null) return 1;
            return qualification.CompareTo(other.qualification);
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $", кваліфікація: {qualification}";
        }
    }
}