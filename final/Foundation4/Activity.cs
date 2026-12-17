public class Activity
{
    private DateOnly _date;
    private double _length;

    public Activity(DateOnly date, double length)
    {
        _date = date;
        _length = length;

    }
    //overridable get functions for distance, speed, pace, and activity type
    public virtual double GetDistance()
    {
        return 1;
    }
    public virtual double GetSpeed()
    {
        return 1;
    }
    public virtual double GetPace()
    {
        return 1;
    }
    public virtual string GetActivityType()
    {
        return "Activity";
    }
    //Build summary string
    public string GetSummary()
{
    string summary = $"{_date.ToString("dd MMM yyyy")} ";
    summary += $"{GetActivityType()} ({_length} min): ";
    summary += $"Distance: {Math.Round(GetDistance(), 2)} miles, ";
    summary += $"Speed: {Math.Round(GetSpeed(), 2)} mph, ";
    summary += $"Pace: {Math.Round(GetPace(), 2)} min per mile";

    return summary;
}
    //other getters
    public DateOnly GetDate()
    {
        return _date;
    }

    public double GetLength()
    {
        return _length;
    }
}