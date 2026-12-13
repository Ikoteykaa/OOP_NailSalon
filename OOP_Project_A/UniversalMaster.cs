using System;


namespace NailSalon
{
    public class UniversalMaster : Master, IManicurist, IPedicurist
    {
        public override string Role
        {
            get { return "Універсальний майстер"; }
        }
        public UniversalMaster(string name, string phoneNumber, decimal baseSalary, DateTime hireDate, Qualification qualification)
            : base(name, phoneNumber, baseSalary, hireDate, qualification)
        {
        }

        public override bool CanPerform(Procedure procedure)
        {
            return procedure is Manicure || procedure is NailExtension || procedure is Pedicure;
        }

        public void PerformManicure(Manicure manicure)
        {
            if (manicure == null)
                throw new ArgumentNullException(nameof(manicure));
            AddRevenue(manicure.CalculatePrice(this));
        }

        public void PerformPedicure(Pedicure pedicure)
        {
            if (pedicure == null)
                throw new ArgumentNullException(nameof(pedicure));
            AddRevenue(pedicure.CalculatePrice(this));
        }
    }
}