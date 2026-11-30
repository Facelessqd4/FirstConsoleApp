﻿using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using System.Text;

class Program
{
    static readonly CultureInfo Culture = CultureInfo.InvariantCulture;
    static readonly DateTime ReportDate = new DateTime(2026, 11, 24);

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        string[] lines =
        {
            "INV-001;Подшипник 6204;12;340.50;2026-09-14",
            "INV-002;Манжета 40x60x7;3;120.00;2026-11-02",
            "INV-004;Пальма 23432;0;890.00;2026-05-21",
            "INV-003;Мышка 9992;0;890.00;2026-05-21",
            "INV-005;Собачья будка D-12;0;aa.00;2026-05-21",
            "INV-006;Блок грязи с Майнкрафта 64;0;sdf;2026-05-21",
            "ONV-007;Рулетка 232ТипаЗначимыеЦифры4234;0;sdf;2027-05-21",
        };

        int LineNumber = 0;
        var report = new StringBuilder();
        var mistakes = new StringBuilder();

        foreach (string line in lines)
        {
            LineNumber++;

            string[] parts = line.Split(';');
            string inv = parts[0].Trim();
            if(!DateTime.TryParse(parts[4], Culture, out DateTime issued))
            {
                mistakes.AppendLine($"В строке {LineNumber} неверно указано время.");
                mistakes.AppendLine();
            }
            if (!inv.Contains("INV-"))
            {
                mistakes.AppendLine($"В строке {LineNumber} неверно введен инвентарный номер.");
                mistakes.AppendLine();
            }
            string name = parts[1].Trim();
            if (int.TryParse(parts[2].Trim(), Culture, out int qty))
            {
                // https://www.myinstants.com/ru/instant/ooo-povezlo-povezlo-80018/?utm_source=copy&utm_medium=share
                // ради этой ссылки не добавил "!" в if
            }
            else
            {
                mistakes.AppendLine($"В строке {LineNumber} не удалось перевести количество товаров в Int"); 
                mistakes.AppendLine();
            }
            if (decimal.TryParse(parts[3].Trim(), Culture, out decimal price))
            {
                // https://www.myinstants.com/ru/instant/ooo-povezlo-povezlo-80018/?utm_source=copy&utm_medium=share
            }
            else
            {
                mistakes.AppendLine($"В строке {LineNumber} не удалось перевести цену в deciminal");
                mistakes.AppendLine();
            }
            TimeSpan idle = ReportDate - issued;
            string mark;
            if (idle.Days < 0)
            {
                mistakes.AppendLine("TimeSpan вывел отрицательное значение разницы времени");
                mistakes.AppendLine();
                continue;
            }
            else
            {
                if(idle.Days <= 90)
                {
                    mark = $" | без выдачи {idle.Days} дн.";
                }
                else
                {
                    mark = $" | без выдачи {idle.Days} дн. | залежалась";
                }
            }

            decimal total = qty * price;

            report.AppendLine($"{inv} | {name} | {qty} × {price.ToString("F2", Culture)} = {total.ToString("F2", Culture)} {mark}");
        }

        Console.Write(report.ToString());
        Console.Write("\n" + mistakes);
    }
}