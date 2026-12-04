public interface IMaintenanceStrategy
{
    string Name { get; }

    bool ShouldMaintain(Machine machine, int day);
}