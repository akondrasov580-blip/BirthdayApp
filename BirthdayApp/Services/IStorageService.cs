using System.Collections.Generic;
using BirthdayApp.Models;

namespace BirthdayApp.Services
{
    /// <summary>
    /// Контракт для любого хранилища данных (файл, БД и т.п.).
    /// Это позволяет легко поменять тип хранилища, не трогая логику.
    /// </summary>
    public interface IStorageService
    {
        List<Person> LoadAll();
        void SaveAll(List<Person> persons);
    }
}
