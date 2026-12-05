using System;
using System.Collections.Generic;
using System.Text;

namespace NailSalon
{
    public class Pedicure:Procedure
    {
        private bool isFull;
        public Pedicure(string name, decimal basePrice, int durationMinutes, bool isFull) : base(name, basePrice, durationMinutes)
        {
           throw new NotImplementedException();
        }
        public override decimal CalculatePrice(Master master)
        {
            throw new NotImplementedException();
        }
    }
}
