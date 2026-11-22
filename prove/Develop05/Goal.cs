public abstract class Goal
{
    // attributes
    private string _name;
    private string _description;
    private int _points;

    // protected constructor to set attibutes and protect it from being called on its own
    protected Goal(string name, string description, int points)
    {
        _name = name;
        _description = description;
        _points = points;
    }

    //methods
    //getters and setters for attributes
    public string GetName() => _name;
    public void SetName(string name) => _name = name;

    public string GetDescription() => _description;
    public void SetDescription(string description) => _description = description;

    public int GetPoints() => _points;
    public void SetPoints(int points) => _points = points;

    //public abstract read-only property with behavior determined by the goal type
    public abstract bool IsComplete { get; }
    //declares abstract methods that are overriden in the types of goals
    public abstract int RecordEvent();
    public abstract string GetStatus();
}
