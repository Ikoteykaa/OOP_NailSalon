using System;

namespace NailSalon
{
    public class Manicure : Procedure
    {
        public const decimal HardwareSurcharge = 50m;

        private bool isHardware;

        public bool IsHardware
        {
            get { return isHardware; }
        }

        public override string Category
        {
            get { return "Манікюр"; }
        }

        public Manicure(string name, decimal basePrice, int durationMinutes, bool isHardware)
            : base(name, basePrice, durationMinutes)
        {
            this.isHardware = isHardware;
        }

        public override decimal CalculatePrice(Master master)
        {
            decimal price = BasePrice;
            if (isHardware)
                price += HardwareSurcharge;
            return ApplyMasterCoefficient(price, master);
        }
    }
}
