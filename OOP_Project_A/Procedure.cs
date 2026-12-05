using System;
using System.Collections.Generic;
using System.Text;

namespace NailSalon
{
    public abstract class Procedure
    {
        private string name;
        private decimal basePrice;
        private int durationMinutes;
        private List<ProcedureOption> options;
        public Procedure(string name, decimal basePrice, int durationMinutes)
        {
            throw new NotImplementedException();

        }
        public void AddOption(string name,decimal price,int durationMinutes,int quantity)
        {
            throw new NotImplementedException();
        }
        public int GetTotalDuration()
        {
            throw new NotImplementedException();
        }
        public abstract decimal CalculatePrice(Master master);

    }
}
