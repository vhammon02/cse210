public class Cycling : Activity
{
    private double _speed;
    public Cycling(double speed, DateOnly date, double length) : base(date, length)
    {
        _speed = speed;
    }
    //overriden calculations
    public override double GetDistance()
    {
        double distance = GetSpeed() * GetLength() / 60;
        return distance;
    }
    public override double GetSpeed()
    {
        return _speed;
    }
    public override double GetPace()
    {
        double pace = GetLength() / GetDistance();
        return pace;
    }
    public override string GetActivityType()
    {
        return "Cycling";
    }
}