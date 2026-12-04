public class Conveyor : Machine
{
    public Conveyor(string name) : base(name)
    {
    }

    protected override int CalculateWear()
    {
        if(Wear < 50)
        {
        return 5;
        }
        else
        {
            return 15;
        }
    }
}