public class Swimming : Activity
{
    private double _laps;
    public Swimming( double laps, DateOnly date, double length) : base(date, length)
    {
        //number of 50 meter laps
        _laps = laps;
    }
    //overriden calculations
    public override double GetDistance()
    {
        double distance = _laps * 50 /1000 * 0.62;
        return distance;
    }
    public override double GetSpeed()
    {
        double speed = GetDistance() / GetLength() * 60;
        return speed;
    }
    public override double GetPace()
    {
        double pace = GetLength() / GetDistance();
        return pace;
    }
    public override string GetActivityType()
    {
        return "Swimming";
    }

}