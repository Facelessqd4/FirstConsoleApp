public class Press : Machine
{
    public Press(string name) : base(name)
    {
    }

    protected override int CalculateWear()
    {

        return 8 + (Wear/10);
    }
}