public class RepairOnFailure : IMaintenanceStrategy
{
    public string Name => "Ремонт по отказу";

    public bool ShouldMaintain(Machine machine, int day)
    {
        return false;
    }
}