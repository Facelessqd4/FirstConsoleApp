public class MachineBrokenException : Exception
{
    public MachineBrokenException(string machineName)
        : base($"Станок {machineName} сломан: ТО невозможно, нужен аварийный ремонт")
    {
        MachineName = machineName;
    }

    public string MachineName { get; }
}