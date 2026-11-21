using System.Text.Json.Serialization;

public class SimpleGoal : Goal
{
    private bool _completed;

    public SimpleGoal(string name, string description, int points)
        : this(name, description, points, false) { }

    [JsonConstructor]
    public SimpleGoal(string name, string description, int points, bool completed)
        : base(name, description, points)
    {
        _completed = completed;
    }

    public bool Completed => _completed;
    [JsonIgnore]
    public override bool IsComplete => _completed;

    public override int RecordEvent()
    {
        if (_completed) return 0;
        _completed = true;
        return Points;
    }

    public override string GetStatus() => _completed ? "[X]" : "[ ]";
}
