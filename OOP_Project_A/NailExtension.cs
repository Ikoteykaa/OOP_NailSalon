using System;
using System.Collections.Generic;
using System.Text;

namespace NailSalon
{
    public class NailExtension:Procedure
    {
        private int nailLength;
        private bool isCorrection;

        public NailExtension(string name, decimal basePrice,int durationMinutes,int nailLength,bool isCorrection):base(name, basePrice, durationMinutes)
        {
            throw new NotImplementedException();
        } 
    public override decimal CalculatePrice(Master master)
        {
            throw new NotImplementedException();
        }
    }
}
