public class Robot : Machine
{
    public Robot(string name) : base(name)
    {
    }

    protected override int CalculateWear()
    {
        if(Wear < 80)
        {
        return 4;
        }
        else
        {
            return 20;
        }
    }
}