using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        var machines = new List<Machine>
        {
            new Pump("Насос Н-1"),
            new Conveyor("Конвейер К-2"),
            new Press("Пресс П-3")
        };

        var workshop = new Workshop(machines);
        workshop.Run(14);
    }
}
