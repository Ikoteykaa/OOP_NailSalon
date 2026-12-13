using System;
using System.Collections.Generic;

namespace NailSalon
{
    public class WorkSchedule
    {
        private List<DayOfWeek> workDays;
        private TimeSpan startTime;
        private TimeSpan endTime;

        public IReadOnlyList<DayOfWeek> WorkDays
        {
            get { return workDays; }
        }

        public TimeSpan StartTime
        {
            get { return startTime; }
        }

        public TimeSpan EndTime
        {
            get { return endTime; }
        }

        public WorkSchedule()
        {
            workDays = new List<DayOfWeek>
            {
                DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday,
                DayOfWeek.Thursday, DayOfWeek.Friday
            };
            startTime = new TimeSpan(9, 0, 0);
            endTime = new TimeSpan(18, 0, 0);
        }

        public void SetWorkDays(List<DayOfWeek> days)
        {
            if (days == null || days.Count == 0)
                throw new ArgumentException("Потрібно вказати хоча б один робочий день.");
            workDays = new List<DayOfWeek>(days);
        }

        public void SetHours(TimeSpan start, TimeSpan end)
        {
            if (start < TimeSpan.Zero || end > new TimeSpan(24, 0, 0))
                throw new ArgumentOutOfRangeException(nameof(start), "Години мають бути в межах доби.");
            if (start >= end)
                throw new ArgumentException("Початок роботи має бути раніше за кінець.");
            startTime = start;
            endTime = end;
        }

        public bool IsWorking(DateTime dateTime)
        {
            TimeSpan time = dateTime.TimeOfDay;
            return workDays.Contains(dateTime.DayOfWeek) && time >= startTime && time < endTime;
        }

        public bool IsWorking(DateTime start, DateTime end)
        {
            if (end <= start || start.Date != end.Date)
                return false;
            return workDays.Contains(start.DayOfWeek)
                   && start.TimeOfDay >= startTime
                   && end.TimeOfDay <= endTime;
        }

        public override string ToString()
        {
            return $"{string.Join(", ", workDays)}: {startTime:hh\\:mm}–{endTime:hh\\:mm}";
        }
    }
}