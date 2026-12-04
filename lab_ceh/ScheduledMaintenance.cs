public class ScheduledMaintenance : IMaintenanceStrategy
{
    private readonly int everyDays;

    public ScheduledMaintenance(int everyDays)
    {
        if (everyDays <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(everyDays), "Интервал ТО должен быть больше нуля");
        }

        this.everyDays = everyDays;
    }

    public string Name => $"Плановое ТО каждые {everyDays} дн.";

    public bool ShouldMaintain(Machine machine, int day)
    {
        return day % everyDays == 0;
    }
}