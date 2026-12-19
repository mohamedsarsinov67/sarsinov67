using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Lab2_Csv
{
    public static class Task2_PrintTable
    {
        public static void Run()
        {
            string path = "students.csv";
            if (!File.Exists(path))
            {
                Console.WriteLine($"Файл '{path}' не найден. Создайте его в Excel/Р7 и сохраните как CSV.");
                return;
            }

            string[] lines = File.ReadAllLines(path, Encoding.UTF8)
                                 .Where(l => !string.IsNullOrWhiteSpace(l))
                                 .ToArray();
            if (lines.Length == 0) { Console.WriteLine("Файл пуст."); return; }

            char delimiter = lines[0].Contains(';') ? ';' : ',';

            var rows = lines.Select(l => ParseCsvLine(l, delimiter)).ToList();
            int cols = rows.Max(r => r.Length);

            int[] widths = new int[cols];
            foreach (var r in rows)
                for (int i = 0; i < r.Length; i++)
                    widths[i] = Math.Max(widths[i], r[i].Length);

            string sep = "+" + string.Join("+", widths.Select(w => new string('-', w + 2))) + "+";

            Console.WriteLine(sep);
            for (int r = 0; r < rows.Count; r++)
            {
                Console.Write("| ");
                for (int c = 0; c < cols; c++)
                {
                    string cell = c < rows[r].Length ? rows[r][c] : "";
                    Console.Write(cell.PadRight(widths[c]) + " | ");
                }
                Console.WriteLine();
                if (r == 0) Console.WriteLine(sep);
            }
            Console.WriteLine(sep);
        }

        private static string[] ParseCsvLine(string line, char delimiter)
        {
            var res = new List<string>();
            var sb = new StringBuilder();
            bool q = false;
            for (int i = 0; i < line.Length; i++)
            {
                char ch = line[i];
                if (ch == '"')
                {
                    if (q && i + 1 < line.Length && line[i + 1] == '"') { sb.Append('"'); i++; }
                    else q = !q;
                }
                else if (ch == delimiter && !q) { res.Add(sb.ToString()); sb.Clear(); }
                else sb.Append(ch);
            }
            res.Add(sb.ToString());
            return res.ToArray();
        }
    }
}