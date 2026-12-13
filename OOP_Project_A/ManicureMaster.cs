using System;
using System.Collections.Generic;
using System.Text;

namespace NailSalon
{
    public class ManicureMaster : Master, IManicurist
    {
        public override string Role
        {
            get { return "Майстер манікюру"; }
        }

        public ManicureMaster(string name, string phoneNumber, decimal baseSalary, DateTime hireDate, Qualification qualification)
            : base(name, phoneNumber, baseSalary, hireDate, qualification)
        {

        }

        public override bool CanPerform(Procedure procedure)
        {
            return procedure is Manicure || procedure is NailExtension;
        }
        public void PerformManicure(Manicure manicure)
        {
            if (manicure == null)
                throw new ArgumentNullException(nameof(manicure));
            AddRevenue(manicure.CalculatePrice(this));
        }
    }
}
