public class Event
{
    private string _title;
    private string _description;
    private DateOnly _date;
    private TimeOnly _time;
    private Address _address;

    public Event(string title, string description, DateOnly date, TimeOnly time, Address address)
    {
        _title = title;
        _description = description;
        _date = date;
        _time = time;
        _address = address;
    }

    public virtual string GetEventType()
    {
        return "Event";
    }

    public virtual string GetTypeSpecificDetails()
    {
        return string.Empty;
    }

    public string GetStandardDetails()
    {
        return $"Title: {_title}\nDescription: {_description}\nDate: {_date:MMMM d, yyyy}\n" +
               $"Time: {_time:h:mm tt}\nAddress: {_address.GetAddress()}";
    }

    public string GetFullDetails()
    {
        return $"Type: {GetEventType()}\n{GetStandardDetails()}\n{GetTypeSpecificDetails()}";
    }

    public string GetShortDescription()
    {
        return $"{GetEventType()}: {_title} on {_date:MMMM d, yyyy}";
    }
}
