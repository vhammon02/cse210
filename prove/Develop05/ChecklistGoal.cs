public class ChecklistGoal : Goal
{
    //attributes
    private readonly int _targetCount;
    private readonly int _bonusPoints;
    private int _timesCompleted;
    //constructors for a new unifinished goal, and for a goal that is completed

    public ChecklistGoal(string name, string description, int points, int targetCount, int bonusPoints)
        : base(name, description, points)
    {
        _targetCount = targetCount;
        _bonusPoints = bonusPoints;
    }

    public ChecklistGoal(string name, string description, int points, int targetCount,
        int bonusPoints, int timesCompleted)
        : base(name, description, points)
    {
        _targetCount = targetCount;
        _bonusPoints = bonusPoints;
        _timesCompleted = timesCompleted;
    }

    public int TargetCount => _targetCount;
    public int BonusPoints => _bonusPoints;
    public int TimesCompleted => _timesCompleted;
    public override bool IsComplete => _timesCompleted >= _targetCount;

    public override int RecordEvent()
    {
        if (IsComplete) return 0;
        _timesCompleted++;
        return GetPoints() + (IsComplete ? _bonusPoints : 0);
    }

    public override string GetStatus() => IsComplete
        ? $"[X] Completed {_timesCompleted}/{_targetCount} times"
        : $"[ ] Completed {_timesCompleted}/{_targetCount} times";
}
