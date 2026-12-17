public class Activity
{
    private DateOnly _date;
    private double _length;

    public Activity(DateOnly date, double length)
    {
        _date = date;
        _length = length;
    }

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
    public string GetSummary()
    {
        string summary = "";
        return summary;
    }
}