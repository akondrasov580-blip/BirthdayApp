using System;

namespace BirthdayApp.Models
{
    /// <summary>
    /// Представляет запись об имениннике в списке дней рождения.
    /// </summary>
    public class Person
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public string? Note { get; set; }

        /// <summary>
        /// Возраст, который человек отмечает в этом году.
        /// Если день рождения ещё не наступил — это будущий возраст.
        /// </summary>
        public int UpcomingAge
        {
            get
            {
                int age = DateTime.Today.Year - BirthDate.Year;
                // Если в этом году ДР уже прошёл, следующий возраст — age+1, но
                // мы показываем "исполнится N лет", поэтому берём именно этот расчёт.
                if (BirthdayThisYear < DateTime.Today)
                    age++;
                return age;
            }
        }

        /// <summary>
        /// Дата дня рождения в текущем году.
        /// </summary>
        public DateTime BirthdayThisYear
        {
            get
            {
                int year = DateTime.Today.Year;
                // Обработка 29 февраля в невисокосном году
                int day = BirthDate.Day;
                int month = BirthDate.Month;
                if (month == 2 && day == 29 && !DateTime.IsLeapYear(year))
                    day = 28;
                return new DateTime(year, month, day);
            }
        }

        /// <summary>
        /// Сколько дней осталось до следующего дня рождения (0 = сегодня).
        /// </summary>
        public int DaysUntilBirthday
        {
            get
            {
                DateTime next = BirthdayThisYear;
                if (next < DateTime.Today)
                    next = next.AddYears(1);
                return (next - DateTime.Today).Days;
            }
        }

        public override string ToString() =>
            $"{Name} | {BirthDate:dd.MM.yyyy} | {DaysUntilBirthday} дн.";
    }
}
