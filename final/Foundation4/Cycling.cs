public class Cycling : Activity
{
    private double _speed;
    public Cycling(double speed, DateOnly date, double length) : base(date, length)
    {
        _speed = speed;
    }

}