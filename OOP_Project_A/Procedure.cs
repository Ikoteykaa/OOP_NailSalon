using System;
using System.Collections.Generic;

namespace NailSalon
{
    public abstract class Procedure : ICloneable
    {
        private string name;
        private decimal basePrice;
        private int durationMinutes;
        private List<ProcedureOption> options;
        public string Name
        {
            get { return name; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Назва процедури не може бути порожньою.");
                name = value.Trim();
            }
        }
        public decimal BasePrice
        {
            get { return basePrice; }
            set
            {
                if(value<0)
                    throw new ArgumentException("Ціна процедури не може бути від'ємною.");
                    basePrice = value;
            }
        }
        public int DurationMinutes
        {
            get { return durationMinutes; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Тривалість процедури має бути більшою за 0.");     
                    durationMinutes = value;
            }
        }
        public IReadOnlyList<ProcedureOption> Options
        {
            get { return options; }
        }
        public abstract string Category { get; }

        public Procedure(string name, decimal basePrice, int durationMinutes)
        {
            Name = name;
            BasePrice = basePrice;
            DurationMinutes = durationMinutes;
            options = new List<ProcedureOption>();

        }
        public void AddOption(string name,decimal price,int durationMinutes,int quantity)
        {
            options.Add(new ProcedureOption(name, price, durationMinutes, quantity));
        }
        protected decimal GetOptionsPrice()
        {
            decimal sum = 0;
            foreach (ProcedureOption option in options)
                sum += option.GetTotalPrice();
            return sum;
        }

        protected decimal ApplyMasterCoefficient(decimal price, Master master)
        {
            if (master == null)
                throw new ArgumentNullException(nameof(master));
            decimal total = (price + GetOptionsPrice()) * (decimal)master.GetPriceCoefficient();
            return Math.Round(total, 2);
        }
        public int GetTotalDuration()
        {
            int total = durationMinutes;
            foreach (ProcedureOption option in options)
                total += option.GetTotalDuration();
            return total;
        }
        public abstract decimal CalculatePrice(Master master);

        public object Clone()
        {
            Procedure copy = (Procedure)MemberwiseClone();
            copy.options = new List<ProcedureOption>();
            foreach (ProcedureOption option in options)
                copy.options.Add(new ProcedureOption(option.Name, option.Price, option.DurationMinutes, option.Quantity));
            return copy;
        }
        public override string ToString()
        {
            string result = $"{Category}: {name}, {basePrice} грн, {GetTotalDuration()} хв";
            if (options.Count > 0)
                result += " + " + string.Join(", ", options);
            return result;
        }
    }
}
