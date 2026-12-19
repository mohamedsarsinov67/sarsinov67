using System;
using System.Text;

namespace Lab2_Csv
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("===== Лабораторная работа №2. CSV =====");
                Console.WriteLine("1 — Записать контакты в CSV (задание 1)");
                Console.WriteLine("2 — Вывести таблицу students.csv (задание 2)");
                Console.WriteLine("3 — Конвертировать CSV (задание 3)");
                Console.WriteLine("0 — Выход");
                Console.Write("Выбор: ");

                switch (Console.ReadLine())
                {
                    case "1": Task1_WriteContacts.Run(); break;
                    case "2": Task2_PrintTable.Run(); break;
                    case "3": Task3_ConvertCsv.Run(); break;
                    case "0": return;
                    default: Console.WriteLine("Неизвестный пункт меню."); break;
                }
            }
        }
    }
}