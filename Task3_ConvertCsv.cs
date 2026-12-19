using System;
using System.IO;
using System.Text;

namespace Lab2_Csv
{
    public static class Task3_ConvertCsv
    {
        public static void Run()
        {
            Console.Write("Имя исходного CSV-файла: ");
            string srcPath = Console.ReadLine()?.Trim('"') ?? "";

            Console.Write("Новая кодировка (utf-8 / windows-1251 / utf-16): ");
            string encName = Console.ReadLine()?.Trim() ?? "utf-8";

            Console.Write("Новый разделитель (; , | \\t): ");
            string din = Console.ReadLine() ?? ",";
            if (din == "\\t") din = "\t";
            char newDelim = din.Length > 0 ? din[0] : ',';

            Console.Write("Имя нового файла: ");
            string dstPath = Console.ReadLine()?.Trim('"') ?? "";

            if (!File.Exists(srcPath)) { Console.WriteLine($"Файл '{srcPath}' не найден."); return; }

            Encoding target;
            try { target = Encoding.GetEncoding(encName); }
            catch { Console.WriteLine($"Кодировка '{encName}' неизвестна. Использую UTF-8."); target = Encoding.UTF8; }

            Encoding source = DetectEncoding(srcPath);

            try
            {
                string[] lines = File.ReadAllLines(srcPath, source);
                if (lines.Length == 0) { Console.WriteLine("Исходный файл пуст."); return; }

                char oldDelim = DetectDelimiter(lines[0]);

                using (var writer = new StreamWriter(dstPath, false, target))
                {
                    foreach (string line in lines)
                        writer.WriteLine(ChangeDelimiter(line, oldDelim, newDelim));
                }

                Console.WriteLine($"\nГотово. Файл '{dstPath}' создан.");
                Console.WriteLine($"Было:  разделитель '{oldDelim}', кодировка {source.WebName}");
                Console.WriteLine($"Стало: разделитель '{newDelim}', кодировка {target.WebName}");
            }
            catch (Exception ex) { Console.WriteLine("Ошибка: " + ex.Message); }
        }

        private static Encoding DetectEncoding(string path)
        {
            var bom = new byte[4];
            using (var fs = File.OpenRead(path)) fs.Read(bom, 0, 4);
            if (bom[0] == 0xEF && bom[1] == 0xBB && bom[2] == 0xBF) return Encoding.UTF8;
            if (bom[0] == 0xFF && bom[1] == 0xFE) return Encoding.Unicode;
            if (bom[0] == 0xFE && bom[1] == 0xFF) return Encoding.BigEndianUnicode;
            try { return Encoding.GetEncoding("windows-1251"); } catch { return Encoding.UTF8; }
        }

        private static char DetectDelimiter(string header)
        {
            if (header.Contains(';')) return ';';
            if (header.Contains('\t')) return '\t';
            if (header.Contains('|')) return '|';
            return ',';
        }

        private static string ChangeDelimiter(string line, char oldDelim, char newDelim)
        {
            var sb = new StringBuilder();
            bool q = false;
            for (int i = 0; i < line.Length; i++)
            {
                char ch = line[i];
                if (ch == '"')
                {
                    if (q && i + 1 < line.Length && line[i + 1] == '"') { sb.Append("\"\""); i++; }
                    else { q = !q; sb.Append(ch); }
                }
                else if (ch == oldDelim && !q) sb.Append(newDelim);
                else sb.Append(ch);
            }
            return sb.ToString();
        }
    }
}