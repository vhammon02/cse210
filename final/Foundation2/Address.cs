public class Address
{
    //attributes
    private string _streetAddress;
    private string _city;
    private string _state;
    private string _country;

    //constructor
    public Address(string streetAddress, string city, string state, string country)
    {
        _streetAddress = streetAddress;
        _city = city;
        _state = state;
        _country = country;
    }

    //methods
    public string GetFullAddress()
    {
        string fullAddress = $"{_streetAddress}\n{_city}, {_state}\n{_country}";
        return fullAddress;
    }
    public bool IsInUSA()
    {
        bool isInUSA = false; 
        if (_country == "USA")
        {
           isInUSA = true;
        }
        return isInUSA;
    }
}
