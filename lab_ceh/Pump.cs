public class Pump : Machine
{
    public Pump(string name) : base(name)
    {
    }

    protected override int CalculateWear()
    {
        return 10;
    }
}