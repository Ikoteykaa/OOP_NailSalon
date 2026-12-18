# Салон манікюру — проєкт з ООП (C#)

Навчальний проєкт з дисципліни «Об'єктно-орієнтоване програмування» (ХАІ, каф. 603).
Предметна область — **салон манікюру**: співробітники (адміністратори та майстри різних спеціалізацій), клієнти, процедури з додатковими опціями та записи клієнтів до майстрів.

Виконала: **Кіндєєва А.О.**, група 621п.

## Статус проєкту

| Частина | Тема | Стан |
|---|---|---|
| **A** | Відношення між класами: асоціація, агрегація, композиція, реалізація | ✅ виконано |
| **B** | Успадкування. Абстрактні класи. Поліморфізм | ✅ виконано |
| **C** | Делегати. Події | ✅ виконано |

## Склад моделі

| Група | Типи |
|---|---|
| Люди | `Person` (abstract) → `Client`, `Employee` (abstract) → `Administrator`, `Master` (abstract) → `ManicureMaster`, `PedicureMaster`, `UniversalMaster` |
| Інтерфейси | власні `IManicurist`, `IPedicurist`; .NET `IComparable<Master>`, `ICloneable` |
| Процедури | `Procedure` (abstract) → `Manicure`, `Pedicure`, `NailExtension`; `ProcedureOption` |
| Записи | `Appointment` |
| Допоміжні | `WorkSchedule`, `Salon` |
| Делегат | `AppointmentHandler` |
| Перелічення | `Qualification` (Junior, Middle, Senior, Top), `AppointmentStatus` (Scheduled, Completed, Cancelled) |

## Частина A. Відношення між класами

Спроєктовано діаграму класів, створено каркас проєкту (методи із заглушками `throw new NotImplementedException();`) і написано 27 unit-тестів за принципом **TDD**. На цьому етапі всі тести мали статус Failed.

| Зв'язок | Тип | Як реалізовано в коді |
|---|---|---|
| `Salon` — `Master`, `Administrator`, `Client`, `Procedure` | агрегація | готові об'єкти передаються в `AddMaster(...)`, `AddClient(...)` тощо |
| `Salon` — `Appointment` | композиція | запис створюється всередині `CreateAppointment(...)` |
| `Master` — `WorkSchedule` | композиція | графік створюється в конструкторі майстра |
| `Procedure` — `ProcedureOption` | композиція | опція створюється всередині `AddOption(name, price, ...)` |
| `Appointment` — `Client`, `Master`, `Procedure` | агрегація | клієнт і майстер передаються в конструктор, процедури — в `AddProcedure(...)` |
| `Master` — `Qualification`, `Appointment` — `AppointmentStatus` | асоціація | поле типу перелічення |
| майстри — `IManicurist`, `IPedicurist` | реалізація | `UniversalMaster : Master, IManicurist, IPedicurist` |

## Частина B. Успадкування, абстрактні класи, поліморфізм

- **Інтерфейси .NET:** `Master : IComparable<Master>` (сортування майстрів за кваліфікацією), `Procedure : ICloneable` (у запис додається копія процедури з прайсу разом з опціями).
- **Множинна реалізація інтерфейсів:** `UniversalMaster : Master, IManicurist, IPedicurist`.
- **Абстрактні класи з абстрактними властивостями й методами:**
  - `Person` — абстрактна властивість `Role`;
  - `Employee` — абстрактний метод `CalculateSalary()`;
  - `Master` — абстрактний метод `CanPerform(Procedure)`;
  - `Procedure` — абстрактна властивість `Category` і абстрактний метод `CalculatePrice(Master)`.
- **Поліморфізм через віртуальні методи:** `GetInfo()` перевизначено в `Client`, `Employee`, `Master`; `CalculateSalary()` — в `Administrator` і `Master`; `CalculatePrice()` — в `Manicure`, `Pedicure`, `NailExtension`. Виклик через змінну базового типу (`Employee`, `Procedure`, `Person`) виконує версію похідного класу.
- **Поліморфізм через інтерфейси:** `Appointment.Complete()` перевіряє `master is IManicurist` / `master is IPedicurist` і викликає метод через змінну типу інтерфейсу; пошук майстрів у меню виконується умовою `m is IManicurist`.
- Усі заглушки замінено реалізацією, у властивостях є перевірки коректності значень.

### Розрахунок ціни

`ціна = (базова ціна + надбавки + опції) × коефіцієнт майстра`, далі знижка клієнтки та коефіцієнт регіону салону.

| Кваліфікація | Junior | Middle | Senior | Top |
|---|---|---|---|---|
| Коефіцієнт | 0.8 | 1.0 | 1.2 | 1.5 |

Надбавки: апаратний манікюр +50 грн, повний педикюр +150 грн, нарощення +100 грн за кожен рівень довжини понад 2, корекція — 80 % ціни. Знижка клієнтки: від 5 візитів — 5 %, від 10 — 10 %.

## Частина C. Делегати та події

| Делегат | Де використано |
|---|---|
| `AppointmentHandler` (власний) | `public delegate void AppointmentHandler(Appointment appointment);` — тип трьох подій салону |
| `Predicate<Appointment>` | `Salon.FindAppointments(condition)` — пошук записів за датою, клієнткою, статусом |
| `Func<Master, bool>` | `Salon.FindMasters(condition)` — пошук майстрів за спеціалізацією, кваліфікацією, часом роботи |
| `Action<string>` | `Salon.Logger` — журнал повідомлень салону |

| Подія | Коли виникає | Обробник у `Program` |
|---|---|---|
| `AppointmentCreated` | створено запис | метод `OnAppointmentCreated` — «SMS» про запис |
| `AppointmentCancelled` | запис скасовано | лямбда-вираз — «SMS» про скасування |
| `AppointmentCompleted` | візит завершено | лямбда-вираз — «SMS» з поточною знижкою |

Події викликаються безпечно: `AppointmentCreated?.Invoke(appointment);`.

## Меню програми

```
 1. Інформація про салон і прайс
 2. Співробітники (за кваліфікацією)
 3. Клієнти
 4. Додати клієнта
 5. Записати клієнта на процедуру
 6. Усі записи
 7. Завершити візит
 8. Скасувати запис
 9. Пошук записів          (Predicate<Appointment>)
10. Пошук майстрів         (Func<Master, bool>)
11. Зарплати співробітників (поліморфний CalculateSalary)
 0. Вихід
```

Під час запуску створюється демо-салон «Nail Studio»: майстри Ольга (манікюр, Top), Марія (педикюр, Middle), Ірина (універсальний майстер, Senior, Вт–Сб 10:00–20:00), адміністратор Катерина, клієнтки Анна та Олена і прайс із 6 процедур.

Запис перевіряє: чи працює майстер у цей день і час, чи не перетинається запис з іншими записами майстра, чи виконує майстер обрану процедуру.

## Unit-тести

Тест-проєкт `TestProject` (MSTest) містить **96 тестів у 16 тест-класах** — по одному тест-класу на кожен клас програми. Тести побудовано за шаблоном **Arrange — Act — Assert**, усі проходять успішно.

| Тест-клас | Тестів | Тест-клас | Тестів |
|---|---|---|---|
| `PersonTests` | 6 | `ProcedureTests` | 7 |
| `ClientTests` | 5 | `ManicureTests` | 4 |
| `EmployeeTests` | 4 | `PedicureTests` | 3 |
| `AdministratorTests` | 3 | `NailExtensionTests` | 4 |
| `MasterTests` | 7 | `ProcedureOptionTests` | 4 |
| `ManicureMasterTests` | 6 | `AppointmentTests` | 10 |
| `PedicureMasterTests` | 5 | `SalonTests` | 17 |
| `UniversalMasterTests` | 4 | `WorkScheduleTests` | 7 |

Для частини C у `SalonTests` додано тести подій (`AppointmentCreated`, `AppointmentCancelled`, `AppointmentCompleted`) і делегатів (`Action<string>`, `Func<Master, bool>`, `Predicate<Appointment>`).

## Структура репозиторію

```
OOP_NailSalon/
├── OOP_Project_A.slnx          — рішення (solution)
├── OOP_Project_A/              — основний проєкт NailSalon
│   ├── Person.cs, Client.cs, Employee.cs, Administrator.cs
│   ├── Master.cs, ManicureMaster.cs, PedicureMaster.cs, UniversalMaster.cs
│   ├── IManicurist.cs, IPedicurist.cs, WorkSchedule.cs
│   ├── Procedure.cs, Manicure.cs, Pedicure.cs, NailExtension.cs, ProcedureOption.cs
│   ├── Appointment.cs, Salon.cs, AppointmentHandler.cs
│   ├── Qualification.cs, AppointmentStatus.cs
│   └── Program.cs              — консольне меню
└── TestProject/                — unit-тести (MSTest), 16 тест-класів
```

## Запуск

1. Відкрити `OOP_Project_A.slnx` у Visual Studio 2026 (.NET 10).
2. Зібрати рішення: **Build → Build Solution** (`Ctrl+Shift+B`).
3. Запустити програму: **F5**.
4. Запустити тести: **Test → Run All Tests**.
