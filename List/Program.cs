using System;

class Program
{
    static void Main()
    {
        string lists = Path.Combine(AppContext.BaseDirectory, "list.ls");
        string[] lines = ReadFile(lists);
        Console.WriteLine("Время: " + DateTime.Now);
    }
    static string[] ReadFile(string lists)
    {
        try
        {
            return File.ReadAllLines(lists);
        }
         catch (IOException ex)
        {
            Console.WriteLine($"Не удалось прочитать файл: {ex.Message}");
            return Array.Empty<string>();
        }
    }
    static void WriteList()
    {
        Console.WriteLine("Расписание на ");
    }

}