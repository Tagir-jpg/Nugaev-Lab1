using System;

namespace LabRab1
{
    /// <summary>
    /// Класс «Дата»: три числа — день, месяц, год.
    /// Метод 1 — увеличить год на 1.
    /// Метод 2 — уменьшить дату на 2 дня.
    /// </summary>
    public class MyDate
    {
        // Поля класса
        private int day;     // день (1..31)
        private int month;   // месяц (1..12)
        private int year;    // год (1..9999)

        // Свойства с проверкой корректности
        public int Day
        {
            get { return day; }
            set
            {
                if (value < 1 || value > 31)
                    throw new ArgumentException("День должен быть от 1 до 31");
                day = value;
            }
        }

        public int Month
        {
            get { return month; }
            set
            {
                if (value < 1 || value > 12)
                    throw new ArgumentException("Месяц должен быть от 1 до 12");
                month = value;
            }
        }

        public int Year
        {
            get { return year; }
            set
            {
                if (value < 1 || value > 9999)
                    throw new ArgumentException("Год должен быть от 1 до 9999");
                year = value;
            }
        }

        // Конструктор: создаёт дату из трёх чисел
        public MyDate(int day, int month, int year)
        {
            Day = day;
            Month = month;
            Year = year;
        }

        // Метод 1: увеличить год на 1
        public void IncreaseYear()
        {
            if (year >= 9999)
                throw new InvalidOperationException("Год достиг максимального значения");
            year += 1;
        }

        // Метод 2: уменьшить дату на 2 дня.
        // Используем DateTime, чтобы корректно перейти через месяц и год
        // (например, 1 марта -> 27 февраля, 2 января -> 31 декабря прошлого года)
        public void DecreaseTwoDays()
        {
            DateTime d = new DateTime(year, month, day);
            d = d.AddDays(-2);
            day = d.Day;
            month = d.Month;
            year = d.Year;
        }

        // Строковое представление даты: ДД.ММ.ГГГГ
        public override string ToString()
        {
            return string.Format("{0:00}.{1:00}.{2:0000}", day, month, year);
        }

        // Проверка существования даты с учётом числа дней в месяце
        public static bool Exists(int day, int month, int year)
        {
            if (month < 1 || month > 12 || year < 1 || year > 9999) return false;
            int maxDay = DateTime.DaysInMonth(year, month);
            return day >= 1 && day <= maxDay;
        }
    }
}
