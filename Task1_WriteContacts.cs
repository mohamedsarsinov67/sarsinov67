using System;
using System.IO;
using System.Text;

namespace Lab2_Csv
{
    public static class Task1_WriteContacts
    {
        public static void Run()
        {
            Console.Write("Введите количество контактов n: ");
            if (!int.TryParse(Console.ReadLine(), out int n) || n < 0)
            {
                Console.WriteLine("Некорректное число контактов.");
                return;
            }

            string path = "contacts.csv";

            using (var writer = new StreamWriter(path, false, new UTF8Encoding(true)))
            {
                writer.WriteLine("name;contact");         
                for (int i = 0; i < n; i++)
                {
                    Console.Write($"Контакт #{i + 1} — имя: ");
                    string name = Console.ReadLine() ?? "";

                    Console.Write($"Контакт #{i + 1} — контакт: ");
                    string contact = Console.ReadLine() ?? "";

                    writer.WriteLine($"{Escape(name)};{Escape(contact)}");
                }
            }

            Console.WriteLine($"Файл '{Path.GetFullPath(path)}' сохранён. Записей: {n}");
        }

        private static string Escape(string v)
        {
            if (v.Contains(';') || v.Contains('"') || v.Contains('\n'))
                return "\"" + v.Replace("\"", "\"\"") + "\"";
            return v;
        }
    }
}