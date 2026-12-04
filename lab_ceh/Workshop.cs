public class Workshop
{
    private readonly List<Machine> machines;

    public Workshop(List<Machine> machines)
    {
        this.machines = machines;
    }

    public void Run(int days)
    {
        int downtimeHours = 0;

        for (int day = 1; day <= days; day++)
        {
            var states = new List<string>();

            foreach (Machine machine in machines)
            {
                string state;

                if (machine.Status == MachineStatus.Broken)
                {
                    machine.Repair();
                    downtimeHours += 8;
                    state = "ремонт";
                }
                else
                {
                    machine.Work();

                    if (machine.Status == MachineStatus.Broken)
                    {
                        state = "ОТКАЗ";
                    }
                    else
                    {
                        state = $"{machine.Wear}%";
                    }
                }

                states.Add($"{machine.Name} {state}");
            }

            Console.WriteLine($"День {day}: {string.Join(" | ", states)}");
        }

        Console.WriteLine($"\nПростой за {days} дн.: {downtimeHours} ч");
    }
}