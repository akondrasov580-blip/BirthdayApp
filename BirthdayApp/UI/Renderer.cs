using System;
using System.Collections.Generic;
using BirthdayApp.Models;

namespace BirthdayApp.UI
{
    public static class Renderer
    {
        private const ConsoleColor AccentColor  = ConsoleColor.Magenta;
        private const ConsoleColor TitleColor   = ConsoleColor.Cyan;
        private const ConsoleColor TodayColor   = ConsoleColor.Yellow;
        private const ConsoleColor SoonColor    = ConsoleColor.Green;
        private const ConsoleColor DimColor     = ConsoleColor.DarkGray;
        private const ConsoleColor ErrorColor   = ConsoleColor.Red;
        private const ConsoleColor SuccessColor = ConsoleColor.Green;

        // ── Заголовок секции ─────────────────────────────────────────────────
        public static void Header(string title)
        {
            Console.WriteLine();
            Console.ForegroundColor = TitleColor;
            Console.WriteLine("  " + new string('=', 64));
            Console.WriteLine("    " + title);
            Console.WriteLine("  " + new string('=', 64));
            Console.ResetColor();
            Console.WriteLine();
        }

        // ── Тонкий разделитель ───────────────────────────────────────────────
        public static void Line()
        {
            Console.ForegroundColor = DimColor;
            Console.WriteLine("  " + new string('-', 64));
            Console.ResetColor();
        }

        // ── Сообщения ────────────────────────────────────────────────────────
        public static void Success(string msg)
        {
            Console.ForegroundColor = SuccessColor;
            Console.WriteLine($"\n  OK  {msg}");
            Console.ResetColor();
        }

        public static void Error(string msg)
        {
            Console.ForegroundColor = ErrorColor;
            Console.WriteLine($"\n  !!  {msg}");
            Console.ResetColor();
        }

        public static void Info(string msg)
        {
            Console.ForegroundColor = DimColor;
            Console.WriteLine($"  {msg}");
            Console.ResetColor();
        }

        // ── Список именинников — чистый, без рамок ───────────────────────────
        public static void PersonTable(IReadOnlyList<Person> persons, bool showIndex = false)
        {
            if (persons.Count == 0)
            {
                Console.ForegroundColor = DimColor;
                Console.WriteLine("    (список пуст)");
                Console.ResetColor();
                return;
            }

            // Шапка колонок
            Console.ForegroundColor = DimColor;
            string idx = showIndex ? " #   " : "     ";
            Console.WriteLine($"  {idx}{"Имя",-26}{"Дата рождения",-14}{"Лет",-8}{"До ДР"}");
            Line();
            Console.ResetColor();

            for (int i = 0; i < persons.Count; i++)
            {
                var p = persons[i];

                ConsoleColor color;
                string badge;

                if (p.DaysUntilBirthday == 0)
                {
                    color = TodayColor;
                    badge = "*** СЕГОДНЯ! ***";
                }
                else if (p.DaysUntilBirthday <= 3)
                {
                    color = ConsoleColor.Red;
                    badge = $"через {p.DaysUntilBirthday} дн.  (скоро!)";
                }
                else if (p.DaysUntilBirthday <= 7)
                {
                    color = SoonColor;
                    badge = $"через {p.DaysUntilBirthday} дн.";
                }
                else if (p.DaysUntilBirthday <= 30)
                {
                    color = ConsoleColor.DarkCyan;
                    badge = $"через {p.DaysUntilBirthday} дн.";
                }
                else
                {
                    color = DimColor;
                    badge = $"{p.DaysUntilBirthday} дн.";
                }

                string num  = showIndex ? $" {i + 1,-3} " : "     ";
                string name = p.Name.Length > 24
                    ? p.Name[..24] + ".."
                    : p.Name.PadRight(26);
                string date = p.BirthDate.ToString("dd.MM.yyyy").PadRight(14);
                string age  = $"{p.UpcomingAge}".PadRight(8);

                Console.ForegroundColor = color;
                Console.WriteLine($"  {num}{name}{date}{age}{badge}");

                if (!string.IsNullOrWhiteSpace(p.Note))
                {
                    Console.ForegroundColor = DimColor;
                    Console.WriteLine($"       >> {p.Note}");
                }

                Console.ResetColor();
            }

            Line();
        }

        // ── Карточка именинника ───────────────────────────────────────────────
        public static void PersonCard(Person p)
        {
            Console.WriteLine();
            Console.ForegroundColor = AccentColor;
            Console.WriteLine("  " + new string('*', 46));
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"    {p.Name}");
            Console.ForegroundColor = AccentColor;
            Console.WriteLine("  " + new string('-', 46));
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"    Дата рождения : {p.BirthDate:dd.MM.yyyy}");
            Console.WriteLine($"    Исполнится    : {p.UpcomingAge} лет");
            string until = p.DaysUntilBirthday == 0
                ? "СЕГОДНЯ!!!"
                : $"через {p.DaysUntilBirthday} дней";
            Console.WriteLine($"    До ДР         : {until}");
            if (!string.IsNullOrWhiteSpace(p.Note))
                Console.WriteLine($"    Заметка       : {p.Note}");
            Console.ForegroundColor = AccentColor;
            Console.WriteLine("  " + new string('*', 46));
            Console.ResetColor();
            Console.WriteLine();
        }

        // ── Промпт ввода ─────────────────────────────────────────────────────
        public static void Prompt(string text)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.Write($"  {text}: ");
            Console.ForegroundColor = ConsoleColor.White;
        }

        // ── Пункт меню ───────────────────────────────────────────────────────
        public static void MenuItem(string key, string label,
            ConsoleColor labelColor = ConsoleColor.White)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"    {key,2}.  ");
            Console.ForegroundColor = labelColor;
            Console.WriteLine(label);
            Console.ResetColor();
        }

        // ── Пауза ────────────────────────────────────────────────────────────
        public static void PressAnyKey()
        {
            Console.WriteLine();
            Console.ForegroundColor = DimColor;
            Console.Write("  Нажмите любую клавишу...");
            Console.ResetColor();
            Console.ReadKey(intercept: true);
        }
    }
}
