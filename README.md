# Салон манікюру — проєкт з ООП (C#)

Навчальний проєкт з дисципліни «Об'єктно-орієнтоване програмування» (ХАІ, каф. 603).
Предметна область — **салон манікюру**: співробітники (адміністратори та майстри різних спеціалізацій), клієнти, процедури з додатковими опціями та записи клієнтів до майстрів.

Виконала: **Кіндєєва А.О.**, група 621п.

## Статус проєкту

| Частина | Тема | Стан |
|---|---|---|
| **A** | Відношення між класами: асоціація, агрегація, композиція, реалізація | ✅ виконано |
| B | Успадкування. Абстрактні класи. Поліморфізм | ⏳ у роботі |

## Частина A

**Мета:** навчитися встановлювати різні типи зв'язків між класами, а також створювати й використовувати інтерфейси.

У частині A:

- спроєктовано модель предметної області у вигляді діаграми класів (у два етапи);
- створено каркас проєкту: кожен клас, інтерфейс і перелічення — в окремому файлі `.cs`;
- конструктори й методи містять лише заглушки `throw new NotImplementedException();`;
- написано unit-тести за принципом **TDD** (спершу тести, потім реалізація), тому зараз **усі тести мають статус Failed** — так і передбачено завданням.

## Діаграма класів

### Етап 1 — класи та зв'язки

![Діаграма класів, етап 1](docs/class-diagram-overview.png)

### Етап 2 — поля та методи

![Діаграма класів: люди](docs/class-diagram-people.png)

![Діаграма класів: салон, записи, процедури](docs/class-diagram-salon.png)

## Склад моделі

| Група | Типи |
|---|---|
| Люди | `Person` (abstract) → `Client`, `Employee` (abstract) → `Administrator`, `Master` (abstract) → `ManicureMaster`, `PedicureMaster`, `UniversalMaster` |
| Інтерфейси | `IManicurist`, `IPedicurist` |
| Процедури | `Procedure` (abstract) → `Manicure`, `Pedicure`, `NailExtension`; `ProcedureOption` |
| Записи | `Appointment` |
| Допоміжні | `WorkSchedule`, `Salon` |
| Перелічення | `Qualification` (Junior, Middle, Senior, Top), `AppointmentStatus` (Scheduled, Completed, Cancelled) |

## Відношення між класами

| Зв'язок | Тип | Як реалізовано в коді |
|---|---|---|
| `Salon` — `Master`, `Administrator`, `Client`, `Procedure` | агрегація | готові об'єкти передаються в `AddMaster(...)`, `AddClient(...)` тощо |
| `Salon` — `Appointment` | композиція | запис створюється всередині `CreateAppointment(...)` |
| `Master` — `WorkSchedule` | композиція | графік створюється в конструкторі майстра, не передається ззовні |
| `Procedure` — `ProcedureOption` | композиція | опція створюється всередині `AddOption(name, price, ...)` |
| `Appointment` — `Client`, `Master`, `Procedure` | агрегація | клієнт і майстер передаються в конструктор, процедури — в `AddProcedure(...)` |
| `Master` — `Qualification`, `Appointment` — `AppointmentStatus` | асоціація | поле типу перелічення |
| `ManicureMaster`, `PedicureMaster`, `UniversalMaster` — `IManicurist`, `IPedicurist` | реалізація | `UniversalMaster : Master, IManicurist, IPedicurist` — множинна реалізація інтерфейсів |
| ієрархії `Person` і `Procedure` | наслідування | `Client : Person`, `Manicure : Procedure` тощо |

## Структура репозиторію

```
oop_Project_A/
├── OOP_Project_A.slnx          — рішення (solution)
├── OOP_Project_A/              — основний проєкт NailSalon
│   ├── Person.cs, Client.cs, Employee.cs, Administrator.cs
│   ├── Master.cs, ManicureMaster.cs, PedicureMaster.cs, UniversalMaster.cs
│   ├── IManicurist.cs, IPedicurist.cs, WorkSchedule.cs
│   ├── Procedure.cs, Manicure.cs, Pedicure.cs, NailExtension.cs, ProcedureOption.cs
│   ├── Appointment.cs, Salon.cs
│   └── Qualification.cs, AppointmentStatus.cs
├── TestProject/                — unit-тести (MSTest)
│   ├── SalonTests.cs, AppointmentTests.cs
│   └── ProcedureTests.cs, MasterTests.cs
└── docs/                       — діаграми класів
```

## Unit-тести

Тест-проєкт `TestProject` (MSTest) містить **27 тестів** у 4 тест-класах:

| Тест-клас | Кількість | Що перевіряє |
|---|---|---|
| `SalonTests` | 6 | створення й пошук записів, скасування неіснуючого запису, `null` у `AddMaster` / `AddClient` |
| `AppointmentTests` | 6 | загальна ціна, час закінчення, перетин записів у часі, `null` у `AddProcedure` |
| `ProcedureTests` | 7 | ціна з коефіцієнтом кваліфікації майстра та опціями, тривалість, від'ємна ціна |
| `MasterTests` | 8 | коефіцієнти кваліфікації, `CanPerform`, зарплата майстра й адміністратора, графік роботи |

Тести побудовано за шаблоном **Arrange — Act — Assert**. Оскільки методи поки містять лише заглушки, усі тести завершуються з `NotImplementedException` (статус **Failed**). Після реалізації методів у частині B тести мають стати зеленими.

## Запуск

1. Відкрити `OOP_Project_A.slnx` у Visual Studio 2026 (.NET 10).
2. Зібрати рішення: **Build → Build Solution** (`Ctrl+Shift+B`).
3. Запустити тести: **Test → Run All Tests**.
