using System;
using BirthdayApp.Services;
using BirthdayApp.UI;

namespace BirthdayApp
{
    class Program
    {
        static void Main(string[] args)
        {
            var storage = new JsonStorageService("birthdays.json");
            var birthdayService = new BirthdayService(storage);
            var menu = new ConsoleMenu(birthdayService);

            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            menu.Run();
        }
    }
}
