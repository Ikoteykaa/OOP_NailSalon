using System;

namespace NailSalon
{
    public class Pedicure : Procedure
    {
        public const decimal FullSurcharge = 150m;

        private bool isFull;

        public bool IsFull
        {
            get { return isFull; }
        }

        public override string Category
        {
            get { return "Педикюр"; }
        }

        public Pedicure(string name, decimal basePrice, int durationMinutes, bool isFull)
            : base(name, basePrice, durationMinutes)
        {
            this.isFull = isFull;
        }

        public override decimal CalculatePrice(Master master)
        {
            decimal price = BasePrice;
            if (isFull)
                price += FullSurcharge;
            return ApplyMasterCoefficient(price, master);
        }
    }
}