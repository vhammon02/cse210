public class Running : Activity
{
    private double _distance;
    public Running( double distance, DateOnly date, double length) : base(date, length)
    {
        _distance = distance;
    }

     public override double GetDistance()
    {
        return _distance;
    }
    //Get speed uses miles per hour
    public override double GetSpeed()
    {
        double speed = GetDistance() / GetLength() * 60;
        return speed;
    }
    //Get speed uses minutes per mile
    public override double GetPace()
    {
        double pace = GetLength() / GetDistance();
        return pace;
    }
    public override string GetActivityType()
    {
        return "Running";
    }
}