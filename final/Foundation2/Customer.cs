public class Customer
{
    private string _name;
    private Address _address;

    //constructor
    public Customer(string name, Address address)
    {
        _name = name;
        _address = address;
    }

    //methods
    public bool GetIsInUSA()
    {
        bool isInUSA;
        isInUSA = _address.IsInUSA();
        return isInUSA;
    }
    public string GetName()
    {
        return _name;
    }
    public string GetAddress()
    {
        return _address.GetFullAddress();
    }
}