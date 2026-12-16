public class Outdoor : Event
{
    private string _weatherStatement;

    public Outdoor(string title, string description, DateOnly date, TimeOnly time,
        Address address, string weatherStatement)
        : base(title, description, date, time, address)
    {
        _weatherStatement = weatherStatement;
    }

    public override string GetEventType()
    {
        return "Outdoor Gathering";
    }

    public override string GetTypeSpecificDetails()
    {
        return $"Weather: {_weatherStatement}";
    }
}
