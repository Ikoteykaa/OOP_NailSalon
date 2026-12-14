using System;

namespace NailSalon
{
    public class NailExtension : Procedure
    {
        public const decimal LengthSurcharge = 100m;
        public const decimal CorrectionFactor = 0.8m;

        private int nailLength;
        private bool isCorrection;

        public int NailLength
        {
            get { return nailLength; }
            set
            {
                if (value < 1 || value > 5)
                    throw new ArgumentOutOfRangeException(nameof(value), "Довжина має бути від 1 до 5.");
                nailLength = value;
            }
        }

        public bool IsCorrection
        {
            get { return isCorrection; }
        }

        public override string Category
        {
            get { return "Нарощення"; }
        }

        public NailExtension(string name, decimal basePrice, int durationMinutes, int nailLength, bool isCorrection)
            : base(name, basePrice, durationMinutes)
        {
            NailLength = nailLength;
            this.isCorrection = isCorrection;
        }

        public override decimal CalculatePrice(Master master)
        {
            decimal price = BasePrice;
            if (nailLength > 2)
                price += (nailLength - 2) * LengthSurcharge;
            if (isCorrection)
                price *= CorrectionFactor;
            return ApplyMasterCoefficient(price, master);
        }
    }
}