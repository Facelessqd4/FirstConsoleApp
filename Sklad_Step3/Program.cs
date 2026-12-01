﻿using System.Globalization;
using System.Text;

class Program
{
    static readonly CultureInfo Culture = CultureInfo.InvariantCulture;
    static readonly DateTime ReportDate = new DateTime(2026, 11, 24);

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        string dataPath = Path.Combine(AppContext.BaseDirectory, "sklad.csv");
        string reportPath = Path.Combine(AppContext.BaseDirectory, "report.csv");
        
        string[] lines = FileRead(dataPath);

        
        var report = new StringBuilder();
        var mistakes = new StringBuilder();
        var positions = new List<(string inv, string name, int qty, decimal price, DateTime? issued)>();
        var byInv = new Dictionary<string, (string inv, string name, int qty, decimal price, DateTime? issued)>();
        var skipped = new List<string>();

        for(int i = 1; i < lines.Length; i++)
        {
            int LineNumber = 1 + i;

            string[] parts = lines[i].Split(';');

            if(parts.Length < 5)
            {
                skipped.Add($"  В строке {LineNumber} меньше 5 полей");
                continue;
            }

            string inv = parts[0].Trim();
            string name = parts[1].Trim();
            string qtyRaw = parts[2].Trim();
            string priceRaw = parts[3].Trim();
            string dateRaw = parts[4].Trim();

            if (!int.TryParse(qtyRaw, NumberStyles.Integer, Culture, out int qty))
            {
                skipped.Add($"  В строке {LineNumber}: {inv} не удалось прочитать количество товара");
                continue;
            }
            
            if(priceRaw.Length == 0)
            {
                skipped.Add($"  В строке {LineNumber}: {inv} не указана цена");
                continue;
            }

            if (!decimal.TryParse(priceRaw, NumberStyles.AllowDecimalPoint, Culture, out decimal price))
            {
                skipped.Add($"  В строке {LineNumber}: {inv} не удалось прочитать цену");
                continue;
            }

            DateTime? issued = null;


            if (dateRaw.Length > 0)
            {
                if (!DateTime.TryParseExact(dateRaw, "yyyy-MM-dd", Culture, DateTimeStyles.None, out DateTime parsed))
                {
                    skipped.Add($"  В строке {LineNumber}: {inv} не удалось прочитать время");
                    continue;
                }

                issued = parsed;
            } 

            if (byInv.ContainsKey(inv))
            {
                skipped.Add($"  В строке {LineNumber}: {inv} повторяется инвентарный номер ");
                continue;
            }

            var position = (inv, name, qty, price, issued);

            positions.Add(position);
            byInv.Add(inv, position);
        }

        var csv = new StringBuilder();
        csv.AppendLine("inv;name;qty;price;total;idle_days");

        decimal grandTotal = 0;

        foreach(var p in positions)
        {
            decimal total = p.qty * p.price;
            grandTotal += total;

            string idleText = "не выдавалась";
            string idleCsv = "";
            string mark = "";

            if (p.issued != null)
            {
                int idle = (ReportDate - p.issued.Value).Days;

                idleText = $"без выдачи {idle} дн.";
                idleCsv = idle.ToString(Culture);

                if (idle > 90)
                {
                    mark = " | залежалась";
                }
            }

            report.AppendLine($"{p.inv} | {p.name} | {p.qty} x {p.price.ToString("F2", Culture)} = {total.ToString("F2", Culture)} | {idleText}{mark}");

            csv.AppendLine($"{p.inv};{p.name};{p.qty};{p.price.ToString("F2", Culture)};{total.ToString("F2", Culture)};{idleCsv}");
        }

        string grandText = grandTotal.ToString("F2", Culture);

        report.AppendLine();
        report.AppendLine($"Позиций: {positions.Count}, сумма остатка: {grandText}");

        if (skipped.Count > 0)
        {
            report.AppendLine();
            report.AppendLine($"Пропущено {skipped.Count}:");

            foreach (string s in skipped)
            {
                report.AppendLine(s);
            }
        }


        Console.Write(report.ToString());

        File.WriteAllText(reportPath, csv.ToString(), Encoding.UTF8);

        Console.WriteLine("\nreport.csv записан");
    }
    static string[] FileRead(string datapath)
    {
        try
        {
            return File.ReadAllLines(datapath);
        }
        catch(IOException ex)
        {
            Console.WriteLine($"Не удалось прочитать файл {ex.Message}");
            return Array.Empty<string>();
        }  
    }
}