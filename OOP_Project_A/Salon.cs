using System;
using System.Collections.Generic;

namespace NailSalon
{
    // Салон: зберігає співробітників, клієнтів, прайс і записи
    public class Salon
    {
        private string name;
        private string address;
        private string phoneNumber;
        private double regionCoefficient;
        private List<Master> masters;
        private List<Administrator> administrators;
        private List<Client> clients;
        private List<Procedure> priceList;
        private List<Appointment> appointments;
        private int nextAppointmentId;

        public event AppointmentHandler? AppointmentCreated;
        public event AppointmentHandler? AppointmentCancelled;
        public event AppointmentHandler? AppointmentCompleted;

        public Action<string>? Logger { get; set; }

        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Назва салону не може бути порожньою.");
                name = value.Trim();
            }
        }

        public string Address
        {
            get { return address; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Адреса не може бути порожньою.");
                address = value.Trim();
            }
        }

        public string PhoneNumber
        {
            get { return phoneNumber; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Телефон салону не може бути порожнім.");
                phoneNumber = value.Trim();
            }
        }

        public double RegionCoefficient
        {
            get { return regionCoefficient; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Коефіцієнт регіону має бути більшим за 0.");
                regionCoefficient = value;
            }
        }

        public IReadOnlyList<Master> Masters { get { return masters; } }
        public IReadOnlyList<Administrator> Administrators { get { return administrators; } }
        public IReadOnlyList<Client> Clients { get { return clients; } }
        public IReadOnlyList<Procedure> PriceList { get { return priceList; } }
        public IReadOnlyList<Appointment> Appointments { get { return appointments; } }

        public Salon(string name, string address, string phoneNumber, double regionCoefficient)
        {
            Name = name;
            Address = address;
            PhoneNumber = phoneNumber;
            RegionCoefficient = regionCoefficient;
            masters = new List<Master>();
            administrators = new List<Administrator>();
            clients = new List<Client>();
            priceList = new List<Procedure>();
            appointments = new List<Appointment>();
            nextAppointmentId = 1;
        }

        public void AddMaster(Master master)
        {
            if (master == null)
                throw new ArgumentNullException(nameof(master));
            if (!masters.Contains(master))
                masters.Add(master);
        }

        public void AddAdministrator(Administrator administrator)
        {
            if (administrator == null)
                throw new ArgumentNullException(nameof(administrator));
            if (!administrators.Contains(administrator))
                administrators.Add(administrator);
        }

        public void AddClient(Client client)
        {
            if (client == null)
                throw new ArgumentNullException(nameof(client));
            if (!clients.Contains(client))
                clients.Add(client);
        }

        public void AddProcedure(Procedure procedure)
        {
            if (procedure == null)
                throw new ArgumentNullException(nameof(procedure));
            priceList.Add(procedure);
        }

        public Appointment CreateAppointment(Client client, Master master, DateTime startTime)
        {
            return CreateAppointment(client, master, startTime, new List<Procedure>());
        }

        public Appointment CreateAppointment(Client client, Master master, DateTime startTime, List<Procedure> procedures)
        {
            if (client == null)
                throw new ArgumentNullException(nameof(client));
            if (master == null)
                throw new ArgumentNullException(nameof(master));
            if (procedures == null)
                throw new ArgumentNullException(nameof(procedures));
            if (!clients.Contains(client))
                throw new InvalidOperationException("Клієнтку не зареєстровано в салоні.");
            if (!masters.Contains(master))
                throw new InvalidOperationException("Майстер не працює в цьому салоні.");

            Appointment appointment = new Appointment(nextAppointmentId, client, master, startTime);
            foreach (Procedure procedure in procedures)
                appointment.AddProcedure(procedure);

            DateTime end = procedures.Count > 0 ? appointment.GetEndTime() : startTime.AddMinutes(1);
            if (!master.Schedule.IsWorking(startTime, end))
                throw new InvalidOperationException($"{master.Name} не працює в цей час.");

            Appointment? conflict = appointments.Find(a =>
                a.Master == master && a.Status == AppointmentStatus.Scheduled && a.OverlapsWith(appointment));
            if (conflict != null)
                throw new InvalidOperationException($"Час зайнятий: перетинається із записом #{conflict.Id}.");

            appointments.Add(appointment);
            nextAppointmentId++;

            AppointmentCreated?.Invoke(appointment);
            Log($"Створено запис #{appointment.Id} для {client.Name} до {master.Name}.");
            return appointment;
        }

        public bool CancelAppointment(int id)
        {
            Appointment? appointment = FindAppointment(id);
            if (appointment == null || appointment.Status != AppointmentStatus.Scheduled)
                return false;

            appointment.Cancel();
            AppointmentCancelled?.Invoke(appointment);
            Log($"Запис #{id} скасовано.");
            return true;
        }

        public bool CompleteAppointment(int id)
        {
            Appointment? appointment = FindAppointment(id);
            if (appointment == null || appointment.Status != AppointmentStatus.Scheduled)
                return false;

            appointment.Complete();
            AppointmentCompleted?.Invoke(appointment);
            Log($"Запис #{id} виконано, сума {GetFinalPrice(appointment)} грн.");
            return true;
        }

        public Appointment? FindAppointment(int id)
        {
            return appointments.Find(a => a.Id == id);
        }

        public List<Appointment> FindAppointments(Predicate<Appointment> condition)
        {
            if (condition == null)
                throw new ArgumentNullException(nameof(condition));
            return appointments.FindAll(condition);
        }

        public List<Master> FindMasters(Func<Master, bool> condition)
        {
            if (condition == null)
                throw new ArgumentNullException(nameof(condition));
            List<Master> result = new List<Master>();
            foreach (Master master in masters)
                if (condition(master))
                    result.Add(master);
            return result;
        }

        public List<Appointment> GetMasterAppointments(Master master)
        {
            return FindAppointments(a => a.Master == master);
        }

        public List<Master> GetMastersByQualification()
        {
            List<Master> sorted = new List<Master>(masters);
            sorted.Sort();
            sorted.Reverse();
            return sorted;
        }

        public List<Employee> GetAllEmployees()
        {
            List<Employee> all = new List<Employee>();
            all.AddRange(administrators);
            all.AddRange(masters);
            return all;
        }

        public decimal GetTotalSalaries()
        {
            decimal total = 0;
            foreach (Employee employee in GetAllEmployees())
                total += employee.CalculateSalary();
            return total;
        }

        public decimal GetFinalPrice(Appointment appointment)
        {
            if (appointment == null)
                throw new ArgumentNullException(nameof(appointment));
            return Math.Round(appointment.GetTotalPrice() * (decimal)regionCoefficient, 2);
        }

        private void Log(string message)
        {
            Logger?.Invoke(message);
        }

        public override string ToString()
        {
            return $"{name}, {address}, тел. {phoneNumber}";
        }
    }
}