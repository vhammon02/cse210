public class EternalGoal : Goal
{
    //attributes
    private int _timesCompleted;

    //constructors for a new unifinished goal, and for a goal that is completed
    public EternalGoal(string name, string description, int points)
        : base(name, description, points) { }

    public EternalGoal(string name, string description, int points, int timesCompleted)
        : base(name, description, points)
    {
        _timesCompleted = timesCompleted;
    }

    public int TimesCompleted => _timesCompleted;
    public override bool IsComplete => false;

    public override int RecordEvent()
    {
        _timesCompleted++;
        return GetPoints();
    }

    public override string GetStatus() => $"[∞] Recorded {_timesCompleted} times";
}
