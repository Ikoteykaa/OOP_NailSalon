using System;
using System.Collections.Generic;

namespace NailSalon
{
    public class Appointment
    {
        private int id;
        private Client client;
        private Master master;
        private DateTime startTime;
        private AppointmentStatus status;
        private List<Procedure> procedures;

        public int Id
        {
            get { return id; }
        }

        public Client Client
        {
            get { return client; }
        }

        public Master Master
        {
            get { return master; }
        }

        public DateTime StartTime
        {
            get { return startTime; }
        }

        public AppointmentStatus Status
        {
            get { return status; }
        }

        public IReadOnlyList<Procedure> Procedures
        {
            get { return procedures; }
        }

        public Appointment(int id, Client client, Master master, DateTime startTime)
        {
            if (id <= 0)
                throw new ArgumentException("Номер запису має бути додатним.");
            if (client == null)
                throw new ArgumentNullException(nameof(client));
            if (master == null)
                throw new ArgumentNullException(nameof(master));

            this.id = id;
            this.client = client;
            this.master = master;
            this.startTime = startTime;
            status = AppointmentStatus.Scheduled;
            procedures = new List<Procedure>();
        }

        public Procedure AddProcedure(Procedure procedure)
        {
            if (procedure == null)
                throw new ArgumentNullException(nameof(procedure));
            if (status != AppointmentStatus.Scheduled)
                throw new InvalidOperationException("Змінювати можна лише запланований запис.");
            if (!master.CanPerform(procedure))
                throw new InvalidOperationException($"{master.Name} не виконує процедуру «{procedure.Category}».");

            Procedure copy = (Procedure)procedure.Clone();
            procedures.Add(copy);
            return copy;
        }

        public int GetTotalDuration()
        {
            int total = 0;
            foreach (Procedure procedure in procedures)
                total += procedure.GetTotalDuration();
            return total;
        }

        public DateTime GetEndTime()
        {
            return startTime.AddMinutes(GetTotalDuration());
        }

        public decimal GetTotalPrice()
        {
            decimal sum = 0;
            foreach (Procedure procedure in procedures)
                sum += procedure.CalculatePrice(master);
            decimal discount = (decimal)client.DiscountPercent / 100m;
            return Math.Round(sum * (1 - discount), 2);
        }

        public bool OverlapsWith(Appointment other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));
            return startTime < other.GetEndTime() && other.StartTime < GetEndTime();
        }

        public void Complete()
        {
            if (status != AppointmentStatus.Scheduled)
                throw new InvalidOperationException("Завершити можна лише запланований запис.");
            if (procedures.Count == 0)
                throw new InvalidOperationException("У записі немає жодної процедури.");

            foreach (Procedure procedure in procedures)
            {
                if (procedure is Manicure manicure && master is IManicurist manicurist)
                    manicurist.PerformManicure(manicure);
                else if (procedure is Pedicure pedicure && master is IPedicurist pedicurist)
                    pedicurist.PerformPedicure(pedicure);
                else
                    master.AddRevenue(procedure.CalculatePrice(master));
            }

            client.AddVisit();
            status = AppointmentStatus.Completed;
        }

        public void Cancel()
        {
            if (status == AppointmentStatus.Completed)
                throw new InvalidOperationException("Не можна скасувати вже виконаний запис.");
            status = AppointmentStatus.Cancelled;
        }

        public override string ToString()
        {
            string list = procedures.Count > 0 ? string.Join("; ", procedures) : "процедури не обрано";
            return $"#{id} {startTime:dd.MM.yyyy HH:mm}–{GetEndTime():HH:mm} | {client.Name} → {master.Name} " +
                   $"| {list} | {GetTotalPrice()} грн | {status}";
        }
    }
}