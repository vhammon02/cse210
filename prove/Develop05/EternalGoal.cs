using System.Text.Json.Serialization;

public class EternalGoal : Goal
{
    private int _timesCompleted;

    public EternalGoal(string name, string description, int points)
        : this(name, description, points, 0) { }

    [JsonConstructor]
    public EternalGoal(string name, string description, int points, int timesCompleted)
        : base(name, description, points)
    {
        _timesCompleted = timesCompleted;
    }

    public int TimesCompleted => _timesCompleted;
    [JsonIgnore]
    public override bool IsComplete => false;

    public override int RecordEvent()
    {
        _timesCompleted++;
        return Points;
    }

    public override string GetStatus() => $"[∞] Recorded {_timesCompleted} times";
}
