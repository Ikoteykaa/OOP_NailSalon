using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace NailSalon
{
    public class Program
    {
        private static Salon salon = null!;

        // Каталог опцій, які можна додати до процедури
        private static readonly List<ProcedureOption> optionCatalog = new List<ProcedureOption>
        {
            new ProcedureOption("Зняття покриття", 80m, 15, 1),
            new ProcedureOption("Покриття гель-лаком", 300m, 40, 1),
            new ProcedureOption("Укріплення", 150m, 20, 1),
            new ProcedureOption("Френч", 150m, 20, 1),
            new ProcedureOption("Дизайн (за 1 ніготь)", 30m, 5, 1),
            new ProcedureOption("Ремонт 1 нігтя", 50m, 10, 1),
            new ProcedureOption("SPA-догляд", 150m, 15, 1)
        };

        public static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            try { Console.InputEncoding = Encoding.UTF8; } catch (System.IO.IOException) { }

            salon = CreateDemoSalon();

            // Підписка на події салону (частина С) 
            salon.AppointmentCreated += OnAppointmentCreated;                 // метод з сигнатурою AppointmentHandler
            salon.AppointmentCancelled += a =>                                 // лямбда-вираз
                PrintColored($"  [SMS {a.Client.PhoneNumber}] Ваш запис #{a.Id} скасовано.", ConsoleColor.Yellow);
            salon.AppointmentCompleted += a =>
                PrintColored($"  [SMS {a.Client.PhoneNumber}] Дякуємо за візит! Ваша знижка зараз: {a.Client.DiscountPercent}%.", ConsoleColor.Green);

            // Делегат Action<string>: повідомлення салону виводяться на консоль
            salon.Logger = message => PrintColored("  [Салон] " + message, ConsoleColor.DarkGray);

            bool exit = false;
            while (!exit)
            {
                PrintMenu();
                int choice = ReadInt("Ваш вибір: ", 0, 11);
                Console.WriteLine();
                try
                {
                    switch (choice)
                    {
                        case 1: ShowSalonAndPriceList(); break;
                        case 2: ShowEmployees(); break;
                        case 3: ShowClients(); break;
                        case 4: AddClient(); break;
                        case 5: CreateAppointment(); break;
                        case 6: ShowAppointments(salon.Appointments); break;
                        case 7: CompleteAppointment(); break;
                        case 8: CancelAppointment(); break;
                        case 9: SearchAppointments(); break;
                        case 10: SearchMasters(); break;
                        case 11: ShowSalaries(); break;
                        case 0: exit = true; break;
                    }
                }
                catch (Exception ex)
                {
                    PrintColored("Помилка: " + ex.Message, ConsoleColor.Red);
                }
                if (!exit)
                {
                    Console.WriteLine();
                    Console.Write("Натисніть Enter, щоб продовжити...");
                    Console.ReadLine();
                }
            }
            Console.WriteLine("До побачення!");
        }

        private static void PrintMenu()
        {
            Console.Clear();
            Console.WriteLine($"===== {salon.Name} =====");
            Console.WriteLine(" 1. Інформація про салон і прайс");
            Console.WriteLine(" 2. Співробітники (за кваліфікацією)");
            Console.WriteLine(" 3. Клієнти");
            Console.WriteLine(" 4. Додати клієнта");
            Console.WriteLine(" 5. Записати клієнта на процедуру");
            Console.WriteLine(" 6. Усі записи");
            Console.WriteLine(" 7. Завершити візит");
            Console.WriteLine(" 8. Скасувати запис");
            Console.WriteLine(" 9. Пошук записів");
            Console.WriteLine("10. Пошук майстрів");
            Console.WriteLine("11. Зарплати співробітників");
            Console.WriteLine(" 0. Вихід");
        }

        //  Пункти меню

        private static void ShowSalonAndPriceList()
        {
            Console.WriteLine(salon);
            Console.WriteLine($"Коефіцієнт регіону: {salon.RegionCoefficient}");
            Console.WriteLine();
            Console.WriteLine("Прайс (ціни для майстра категорії Middle):");
            for (int i = 0; i < salon.PriceList.Count; i++)
                Console.WriteLine($"  {i + 1}. {salon.PriceList[i]}");
            Console.WriteLine();
            Console.WriteLine("Додаткові опції:");
            foreach (ProcedureOption option in optionCatalog)
                Console.WriteLine($"  - {option}");
            Console.WriteLine();
            Console.WriteLine("Коефіцієнти майстрів: Junior ×0.8, Middle ×1.0, Senior ×1.2, Top ×1.5");
        }

        private static void ShowEmployees()
        {
            Console.WriteLine("Майстри (від найвищої кваліфікації, сортування через IComparable<Master>):");
            foreach (Master master in salon.GetMastersByQualification())
            {
                Console.WriteLine("  " + master.GetInfo());   // віртуальний метод: версія Master
                Console.WriteLine("     графік: " + master.Schedule);
            }
            Console.WriteLine();
            Console.WriteLine("Адміністратори:");
            foreach (Administrator admin in salon.Administrators)
                Console.WriteLine("  " + admin.GetInfo());
        }

        private static void ShowClients()
        {
            if (salon.Clients.Count == 0)
            {
                Console.WriteLine("Клієнтів поки немає.");
                return;
            }
            for (int i = 0; i < salon.Clients.Count; i++)
                Console.WriteLine($"  {i + 1}. {salon.Clients[i].GetInfo()}");   // віртуальний метод: версія Client
        }

        private static void AddClient()
        {
            string name = ReadString("Ім'я клієнтки: ");
            string phone = ReadString("Телефон: ");
            Client client = new Client(name, phone);
            salon.AddClient(client);
            PrintColored("Клієнтку додано: " + client.GetInfo(), ConsoleColor.Green);
        }

        private static void CreateAppointment()
        {
            if (salon.Clients.Count == 0 || salon.Masters.Count == 0)
            {
                Console.WriteLine("Спершу додайте клієнтку та майстра.");
                return;
            }

            // 1. Клієнтка
            Console.WriteLine("Клієнтки:");
            ShowClients();
            int clientIndex = ReadInt("Номер клієнтки: ", 1, salon.Clients.Count) - 1;
            Client client = salon.Clients[clientIndex];

            // 2. Майстер
            Console.WriteLine();
            Console.WriteLine("Майстри:");
            for (int i = 0; i < salon.Masters.Count; i++)
                Console.WriteLine($"  {i + 1}. {salon.Masters[i].Role}: {salon.Masters[i].Name} ({salon.Masters[i].Qualification}), {salon.Masters[i].Schedule}");
            int masterIndex = ReadInt("Номер майстра: ", 1, salon.Masters.Count) - 1;
            Master master = salon.Masters[masterIndex];

            // 3. Дата й час
            DateTime start = ReadDateTime("Дата й час (дд.мм.рррр гг:хх): ");

            // 4. Процедури (лише ті, які виконує майстер) + опції
            List<Procedure> available = new List<Procedure>();
            foreach (Procedure procedure in salon.PriceList)
                if (master.CanPerform(procedure))
                    available.Add(procedure);

            if (available.Count == 0)
            {
                Console.WriteLine("Цей майстер не виконує жодної процедури з прайсу.");
                return;
            }

            List<Procedure> chosen = new List<Procedure>();
            bool more = true;
            while (more)
            {
                Console.WriteLine();
                Console.WriteLine($"Процедури, які виконує {master.Name}:");
                for (int i = 0; i < available.Count; i++)
                    Console.WriteLine($"  {i + 1}. {available[i].Name} — {available[i].CalculatePrice(master)} грн");
                int procIndex = ReadInt("Номер процедури: ", 1, available.Count) - 1;

                // ICloneable: беремо копію з прайсу, щоб опції не змінили сам прайс
                Procedure copy = (Procedure)available[procIndex].Clone();
                AddOptions(copy);
                chosen.Add(copy);

                more = ReadYesNo("Додати ще процедуру? (т/н): ");
            }

            Appointment appointment = salon.CreateAppointment(client, master, start, chosen);
            Console.WriteLine();
            Console.WriteLine(appointment);
            Console.WriteLine($"До сплати з урахуванням регіону: {salon.GetFinalPrice(appointment)} грн");
        }

        private static void AddOptions(Procedure procedure)
        {
            while (ReadYesNo("Додати опцію до процедури? (т/н): "))
            {
                for (int i = 0; i < optionCatalog.Count; i++)
                    Console.WriteLine($"  {i + 1}. {optionCatalog[i]}");
                ProcedureOption option = optionCatalog[ReadInt("Номер опції: ", 1, optionCatalog.Count) - 1];
                int quantity = 1;
                if (option.Name.StartsWith("Дизайн") || option.Name.StartsWith("Ремонт"))
                    quantity = ReadInt("Кількість нігтів: ", 1, 20);
                procedure.AddOption(option.Name, option.Price, option.DurationMinutes, quantity);
            }
        }

        private static void ShowAppointments(IReadOnlyList<Appointment> list)
        {
            if (list.Count == 0)
            {
                Console.WriteLine("Записів не знайдено.");
                return;
            }
            foreach (Appointment appointment in list)
                Console.WriteLine("  " + appointment);
        }

        private static void CompleteAppointment()
        {
            ShowAppointments(salon.FindAppointments(a => a.Status == AppointmentStatus.Scheduled));
            int id = ReadInt("Номер запису (#): ", 1, int.MaxValue);
            if (!salon.CompleteAppointment(id))
                PrintColored("Запис не знайдено або його вже завершено / скасовано.", ConsoleColor.Red);
        }

        private static void CancelAppointment()
        {
            ShowAppointments(salon.FindAppointments(a => a.Status == AppointmentStatus.Scheduled));
            int id = ReadInt("Номер запису (#): ", 1, int.MaxValue);
            if (!salon.CancelAppointment(id))
                PrintColored("Запис не знайдено або його вже завершено / скасовано.", ConsoleColor.Red);
        }

        // Predicate<Appointment>: умова пошуку задається лямбда-виразом
        private static void SearchAppointments()
        {
            Console.WriteLine("1. За датою");
            Console.WriteLine("2. За клієнткою");
            Console.WriteLine("3. За статусом");
            int choice = ReadInt("Ваш вибір: ", 1, 3);

            Predicate<Appointment> condition;
            if (choice == 1)
            {
                DateTime date = ReadDate("Дата (дд.мм.рррр): ");
                condition = a => a.StartTime.Date == date;
            }
            else if (choice == 2)
            {
                string name = ReadString("Ім'я (або частина): ");
                condition = a => a.Client.Name.Contains(name, StringComparison.OrdinalIgnoreCase);
            }
            else
            {
                Console.WriteLine("1. Заплановані  2. Виконані  3. Скасовані");
                AppointmentStatus status = (AppointmentStatus)(ReadInt("Статус: ", 1, 3) - 1);
                condition = a => a.Status == status;
            }
            ShowAppointments(salon.FindAppointments(condition));
        }

        // Func<Master, bool>: умова пошуку майстрів
        private static void SearchMasters()
        {
            Console.WriteLine("1. Хто робить манікюр");
            Console.WriteLine("2. Хто робить педикюр");
            Console.WriteLine("3. За кваліфікацією");
            Console.WriteLine("4. Хто працює в певний час");
            int choice = ReadInt("Ваш вибір: ", 1, 4);

            Func<Master, bool> condition;
            switch (choice)
            {
                case 1:
                    condition = m => m is IManicurist;   // перевірка через інтерфейс
                    break;
                case 2:
                    condition = m => m is IPedicurist;
                    break;
                case 3:
                    Console.WriteLine("1. Junior  2. Middle  3. Senior  4. Top");
                    Qualification q = (Qualification)(ReadInt("Кваліфікація: ", 1, 4) - 1);
                    condition = m => m.Qualification == q;
                    break;
                default:
                    DateTime moment = ReadDateTime("Дата й час (дд.мм.рррр гг:хх): ");
                    condition = m => m.Schedule.IsWorking(moment);
                    break;
            }

            List<Master> found = salon.FindMasters(condition);
            if (found.Count == 0)
                Console.WriteLine("Майстрів не знайдено.");
            foreach (Master master in found)
                Console.WriteLine("  " + master.GetInfo());
        }

        // Поліморфізм: CalculateSalary() через тип Employee
        private static void ShowSalaries()
        {
            foreach (Employee employee in salon.GetAllEmployees())
            {
                string details = employee is Master master
                    ? $" (ставка {master.BaseSalary} + {master.SalaryPercent * 100}% від виручки {master.Revenue})"
                    : $" (ставка {employee.BaseSalary})";
                Console.WriteLine($"  {employee.Role} {employee.Name}: {employee.CalculateSalary()} грн{details}");
            }
            Console.WriteLine($"Разом: {salon.GetTotalSalaries()} грн");
        }

        // Обробник події (сигнатура збігається з делегатом AppointmentHandler)

        private static void OnAppointmentCreated(Appointment appointment)
        {
            PrintColored($"  [SMS {appointment.Client.PhoneNumber}] {appointment.Client.Name}, ви записані на " +
                         $"{appointment.StartTime:dd.MM.yyyy HH:mm} до {appointment.Master.Name}.", ConsoleColor.Cyan);
        }

        //Демонстраційні дані 

        private static Salon CreateDemoSalon()
        {
            Salon s = new Salon("Nail Studio", "м. Харків, вул. Сумська, 10", "+380501234567", 1.0);

            ManicureMaster olga = new ManicureMaster("Ольга", "+380671112233", 10000m, new DateTime(2023, 5, 10), Qualification.Top);
            PedicureMaster maria = new PedicureMaster("Марія", "+380672223344", 9000m, new DateTime(2024, 9, 1), Qualification.Middle);
            UniversalMaster iryna = new UniversalMaster("Ірина", "+380501112233", 12000m, new DateTime(2022, 2, 14), Qualification.Senior);
            iryna.Schedule.SetWorkDays(new List<DayOfWeek>
            {
                DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday
            });
            iryna.Schedule.SetHours(new TimeSpan(10, 0, 0), new TimeSpan(20, 0, 0));

            s.AddMaster(olga);
            s.AddMaster(maria);
            s.AddMaster(iryna);
            s.AddAdministrator(new Administrator("Катерина", "+380661234567", 15000m, new DateTime(2022, 1, 10)));

            s.AddClient(new Client("Анна", "+380931234567"));
            s.AddClient(new Client("Олена", "+380991234567"));

            s.AddProcedure(new Manicure("Гігієнічний манікюр", 350m, 45, false));
            s.AddProcedure(new Manicure("Апаратний манікюр", 350m, 45, true));
            s.AddProcedure(new Pedicure("Педикюр (пальчики)", 450m, 60, false));
            s.AddProcedure(new Pedicure("Повний педикюр", 450m, 90, true));
            s.AddProcedure(new NailExtension("Нарощення", 900m, 150, 2, false));
            s.AddProcedure(new NailExtension("Корекція нарощення", 900m, 120, 2, true));
            return s;
        }

        // Допоміжні методи введення

        private static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
                    return value;
                PrintColored($"Введіть ціле число від {min} до {max}.", ConsoleColor.Red);
            }
        }

        private static string ReadString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? text = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(text))
                    return text.Trim();
                PrintColored("Значення не може бути порожнім.", ConsoleColor.Red);
            }
        }

        private static DateTime ReadDateTime(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (DateTime.TryParseExact(Console.ReadLine(), "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out DateTime value))
                    return value;
                PrintColored("Формат: 15.12.2026 10:30", ConsoleColor.Red);
            }
        }

        private static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (DateTime.TryParseExact(Console.ReadLine(), "dd.MM.yyyy", CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out DateTime value))
                    return value;
                PrintColored("Формат: 15.12.2026", ConsoleColor.Red);
            }
        }

        private static bool ReadYesNo(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string answer = (Console.ReadLine() ?? "").Trim().ToLower();
                if (answer == "т" || answer == "так" || answer == "y") return true;
                if (answer == "н" || answer == "ні" || answer == "n") return false;
                PrintColored("Введіть «т» або «н».", ConsoleColor.Red);
            }
        }

        private static void PrintColored(string text, ConsoleColor color)
        {
            ConsoleColor old = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ForegroundColor = old;
        }
    }
}