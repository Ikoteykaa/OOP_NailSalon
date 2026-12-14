using System;

namespace NailSalon
{
    public class ProcedureOption
    {
        private string name;
        private decimal price;
        private int durationMinutes;
        private int quantity;

        public string Name
        {
            get { return name; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Назва опції не може бути порожньою.");
                name = value.Trim();
            }
        }

        public decimal Price
        {
            get { return price; }
            private set
            {
                if (value < 0)
                    throw new ArgumentException("Ціна опції не може бути від'ємною.");
                price = value;
            }
        }

        public int DurationMinutes
        {
            get { return durationMinutes; }
            private set
            {
                if (value < 0)
                    throw new ArgumentException("Тривалість опції не може бути від'ємною.");
                durationMinutes = value;
            }
        }

        public int Quantity
        {
            get { return quantity; }
            private set
            {
                if (value < 1)
                    throw new ArgumentException("Кількість має бути щонайменше 1.");
                quantity = value;
            }
        }

        public ProcedureOption(string name, decimal price, int durationMinutes, int quantity)
        {
            Name = name;
            Price = price;
            DurationMinutes = durationMinutes;
            Quantity = quantity;
        }

        public decimal GetTotalPrice()
        {
            return price * quantity;
        }

        public int GetTotalDuration()
        {
            return durationMinutes * quantity;
        }

        public override string ToString()
        {
            return quantity > 1
                ? $"{name} ×{quantity} (+{GetTotalPrice()} грн, +{GetTotalDuration()} хв)"
                : $"{name} (+{GetTotalPrice()} грн, +{GetTotalDuration()} хв)";
        }
    }
}
