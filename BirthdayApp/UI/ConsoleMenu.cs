using System;
using System.Collections.Generic;
using BirthdayApp.Models;
using BirthdayApp.Services;

namespace BirthdayApp.UI
{
    public class ConsoleMenu
    {
        private readonly BirthdayService _service;

        public ConsoleMenu(BirthdayService service)
        {
            _service = service;
        }

        public void Run()
        {
            Console.Title = "Pozdravlyator";
            Console.CursorVisible = true;
            ShowUpcoming();

            while (true)
            {
                ShowMainMenu();
                string choice = ReadLine().Trim();

                switch (choice)
                {
                    case "1": ShowUpcoming();  break;
                    case "2": ShowAll();       break;
                    case "3": AddPerson();     break;
                    case "4": EditPerson();    break;
                    case "5": DeletePerson();  break;
                    case "0": Exit(); return;
                    default:
                        Renderer.Error("Неверный пункт. Введите число от 0 до 5.");
                        System.Threading.Thread.Sleep(900);
                        break;
                }
            }
        }

        // ── Главное меню ─────────────────────────────────────────────────────
        private void ShowMainMenu()
        {
            Console.Clear();

            string date = DateTime.Today.ToString("dd MMMM yyyy",
                new System.Globalization.CultureInfo("ru-RU"));

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine();
            Console.WriteLine("  " + new string('=', 64));
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"    ПОЗДРАВЛЯТОР                          {date}");
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("  " + new string('=', 64));
            Console.ResetColor();
            Console.WriteLine();

            Renderer.MenuItem("1", "Сегодня и ближайшие дни рождения");
            Renderer.MenuItem("2", "Полный список именинников");
            Console.WriteLine();
            Renderer.MenuItem("3", "Добавить именинника",  ConsoleColor.Green);
            Renderer.MenuItem("4", "Редактировать запись", ConsoleColor.Cyan);
            Renderer.MenuItem("5", "Удалить запись",       ConsoleColor.Red);
            Console.WriteLine();
            Renderer.MenuItem("0", "Выход",                ConsoleColor.DarkGray);

            Console.WriteLine();
            Renderer.Line();

            // Статус
            var all   = _service.GetAll();
            var today = _service.GetToday();

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write($"  Записей в списке: ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(all.Count);

            if (today.Count > 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write($"     Сегодня именинников: {today.Count}  — не забудьте поздравить!");
            }
            Console.ResetColor();

            Renderer.Prompt("Ваш выбор");
        }

        // ── 1. Ближайшие ─────────────────────────────────────────────────────
        private void ShowUpcoming()
        {
            Console.Clear();

            var today = _service.GetToday();
            if (today.Count > 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine();
                Console.WriteLine("  " + new string('*', 64));
                Console.WriteLine("           СЕГОДНЯ ДЕНЬ РОЖДЕНИЯ!");
                Console.WriteLine("  " + new string('*', 64));
                Console.ResetColor();
                Renderer.PersonTable(today);
            }

            Renderer.Header("БЛИЖАЙШИЕ ДНИ РОЖДЕНИЯ");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("  В БЛИЖАЙШИЕ 7 ДНЕЙ:");
            Console.ResetColor();
            Renderer.PersonTable(_service.GetUpcoming(7));

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("  В БЛИЖАЙШИЕ 30 ДНЕЙ:");
            Console.ResetColor();
            Renderer.PersonTable(_service.GetUpcoming(30));

            Renderer.PressAnyKey();
        }

        // ── 2. Полный список ─────────────────────────────────────────────────
        private void ShowAll()
        {
            Console.Clear();
            Renderer.Header("ПОЛНЫЙ СПИСОК ИМЕНИННИКОВ");
            var all = _service.GetAll();
            Renderer.PersonTable(all, showIndex: true);
            Renderer.Info($"Всего: {all.Count} записей");
            Renderer.PressAnyKey();
        }

        // ── 3. Добавить ──────────────────────────────────────────────────────
        private void AddPerson()
        {
            Console.Clear();
            Renderer.Header("ДОБАВИТЬ ИМЕНИННИКА");

            Renderer.Prompt("Имя");
            string name = ReadLine().Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                Renderer.Error("Имя не может быть пустым.");
                Renderer.PressAnyKey();
                return;
            }

            DateTime? date = AskDate("Дата рождения (дд.мм.гггг)");
            if (date == null) { Renderer.PressAnyKey(); return; }

            Renderer.Prompt("Заметка (Enter — пропустить)");
            string? note = ReadLine().Trim();

            var person = new Person
            {
                Name      = name,
                BirthDate = date.Value,
                Note      = string.IsNullOrWhiteSpace(note) ? null : note
            };

            _service.Add(person);
            Renderer.Success("Запись добавлена!");
            Renderer.PersonCard(person);
            Renderer.PressAnyKey();
        }

        // ── 4. Редактировать ─────────────────────────────────────────────────
        private void EditPerson()
        {
            Console.Clear();
            Renderer.Header("РЕДАКТИРОВАТЬ ЗАПИСЬ");

            var all = _service.GetAll();
            if (all.Count == 0)
            {
                Renderer.Error("Список пуст.");
                Renderer.PressAnyKey();
                return;
            }

            Renderer.PersonTable(all, showIndex: true);
            var person = SelectPerson(all, "Номер записи");
            if (person == null) { Renderer.PressAnyKey(); return; }

            Console.Clear();
            Renderer.Header("РЕДАКТИРОВАНИЕ");
            Renderer.PersonCard(person);
            Renderer.Info("Нажмите Enter, чтобы оставить текущее значение.");

            Renderer.Prompt($"Имя [{person.Name}]");
            string newName = ReadLine().Trim();
            if (!string.IsNullOrWhiteSpace(newName)) person.Name = newName;

            Renderer.Prompt($"Дата [{person.BirthDate:dd.MM.yyyy}]");
            string rawDate = ReadLine().Trim();
            if (!string.IsNullOrWhiteSpace(rawDate))
            {
                if (DateTime.TryParseExact(rawDate, "dd.MM.yyyy",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out DateTime d))
                    person.BirthDate = d;
                else
                    Renderer.Error("Неверный формат — дата не изменена.");
            }

            Renderer.Prompt($"Заметка [{person.Note ?? "—"}]");
            string newNote = ReadLine().Trim();
            if (!string.IsNullOrWhiteSpace(newNote)) person.Note = newNote;

            _service.Update(person);
            Renderer.Success("Запись обновлена!");
            Renderer.PersonCard(person);
            Renderer.PressAnyKey();
        }

        // ── 5. Удалить ───────────────────────────────────────────────────────
        private void DeletePerson()
        {
            Console.Clear();
            Renderer.Header("УДАЛИТЬ ЗАПИСЬ");

            var all = _service.GetAll();
            if (all.Count == 0)
            {
                Renderer.Error("Список пуст.");
                Renderer.PressAnyKey();
                return;
            }

            Renderer.PersonTable(all, showIndex: true);
            var person = SelectPerson(all, "Номер записи для удаления");
            if (person == null) { Renderer.PressAnyKey(); return; }

            Renderer.PersonCard(person);
            Renderer.Prompt($"Удалить [{person.Name}]? (д / н)");
            string confirm = ReadLine().Trim().ToLowerInvariant();

            if (confirm is "д" or "да" or "y" or "yes")
            {
                _service.Delete(person.Id);
                Renderer.Success($"Запись [{person.Name}] удалена.");
            }
            else
            {
                Renderer.Info("Удаление отменено.");
            }
            Renderer.PressAnyKey();
        }

        // ── Выход ─────────────────────────────────────────────────────────────
        private void Exit()
        {
            Console.Clear();
            Console.WriteLine("\n\n");
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("  " + new string('=', 46));
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("    До свидания!");
            Console.WriteLine("    Не забывайте поздравлять близких :)");
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("  " + new string('=', 46));
            Console.ResetColor();
            Console.WriteLine();
            System.Threading.Thread.Sleep(1200);
        }

        // ── Вспомогательные ──────────────────────────────────────────────────
        private DateTime? AskDate(string label)
        {
            for (int attempt = 0; attempt < 3; attempt++)
            {
                Renderer.Prompt(label);
                string raw = ReadLine().Trim();
                if (DateTime.TryParseExact(raw, "dd.MM.yyyy",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out DateTime date))
                    return date;
                Renderer.Error($"Неверный формат. Пример: 25.07.1990  (попытка {attempt + 1}/3)");
            }
            Renderer.Error("Слишком много ошибок, возврат в меню.");
            return null;
        }

        private Person? SelectPerson(IReadOnlyList<Person> list, string prompt)
        {
            Renderer.Prompt(prompt);
            if (int.TryParse(ReadLine(), out int idx) && idx >= 1 && idx <= list.Count)
                return (Person)list[idx - 1];
            Renderer.Error("Неверный номер.");
            return null;
        }

        private static string ReadLine() => Console.ReadLine() ?? string.Empty;
    }
}
