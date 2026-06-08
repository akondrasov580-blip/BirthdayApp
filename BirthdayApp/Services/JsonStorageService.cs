using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using BirthdayApp.Models;

namespace BirthdayApp.Services
{
    /// <summary>
    /// Сохраняет и загружает список именинников из JSON-файла.
    /// </summary>
    public class JsonStorageService : IStorageService
    {
        private readonly string _filePath;

        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        public JsonStorageService(string filePath)
        {
            _filePath = filePath;
        }

        public List<Person> LoadAll()
        {
            if (!File.Exists(_filePath))
                return new List<Person>();

            try
            {
                string json = File.ReadAllText(_filePath);
                return JsonSerializer.Deserialize<List<Person>>(json, JsonOptions)
                       ?? new List<Person>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Ошибка загрузки файла]: {ex.Message}");
                return new List<Person>();
            }
        }

        public void SaveAll(List<Person> persons)
        {
            try
            {
                string json = JsonSerializer.Serialize(persons, JsonOptions);
                File.WriteAllText(_filePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Ошибка сохранения файла]: {ex.Message}");
            }
        }
    }
}
