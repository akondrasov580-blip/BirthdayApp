using System;
using System.Collections.Generic;
using System.Linq;
using BirthdayApp.Models;

namespace BirthdayApp.Services
{
    /// <summary>
    /// Содержит всю бизнес-логику: добавление, удаление, редактирование,
    /// поиск ближайших дней рождения. Не знает ничего про консоль или файлы.
    /// </summary>
    public class BirthdayService
    {
        private readonly IStorageService _storage;
        private List<Person> _persons;

        public BirthdayService(IStorageService storage)
        {
            _storage = storage;
            _persons = _storage.LoadAll();
        }

        // ── Чтение ──────────────────────────────────────────────────────────

        /// <summary>Все записи, отсортированные по ближайшему ДР.</summary>
        public IReadOnlyList<Person> GetAll() =>
            _persons.OrderBy(p => p.DaysUntilBirthday).ToList();

        /// <summary>Именинники сегодня.</summary>
        public IReadOnlyList<Person> GetToday() =>
            _persons.Where(p => p.DaysUntilBirthday == 0)
                    .OrderBy(p => p.Name)
                    .ToList();

        /// <summary>Именинники в ближайшие N дней (не считая сегодня).</summary>
        public IReadOnlyList<Person> GetUpcoming(int days = 7) =>
            _persons.Where(p => p.DaysUntilBirthday > 0 && p.DaysUntilBirthday <= days)
                    .OrderBy(p => p.DaysUntilBirthday)
                    .ToList();

        public Person? GetById(Guid id) =>
            _persons.FirstOrDefault(p => p.Id == id);

        // ── Запись ──────────────────────────────────────────────────────────

        public void Add(Person person)
        {
            person.Id = Guid.NewGuid();
            _persons.Add(person);
            Save();
        }

        public bool Delete(Guid id)
        {
            var person = GetById(id);
            if (person == null) return false;
            _persons.Remove(person);
            Save();
            return true;
        }

        public bool Update(Person updated)
        {
            var existing = GetById(updated.Id);
            if (existing == null) return false;
            existing.Name = updated.Name;
            existing.BirthDate = updated.BirthDate;
            existing.Note = updated.Note;
            Save();
            return true;
        }

        // ── Вспомогательное ─────────────────────────────────────────────────

        private void Save() => _storage.SaveAll(_persons);
    }
}
