public class Swimming : Activity
{
    private double _laps;
    public Swimming( double laps,DateOnly date, double length) : base(date, length)
    {
        _laps = laps;
    }
}