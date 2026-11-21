public class EternalGoal : Goal
{
    private int _timesCompleted;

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
        return Points;
    }

    public override string GetStatus() => $"[∞] Recorded {_timesCompleted} times";
}
