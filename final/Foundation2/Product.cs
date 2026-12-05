using System.Data.Common;

public class Product
{
    //class variables
    private string _name;
    private int _id;
    private double _price;
    private int _quantity;
    
    //constructor
    public Product(string name, int id, double price, int quantity)
    {
        _name = name;
        _id = id;
        _price = price;
        _quantity = quantity;
    }

    //methods
    public double GetProductTotal()
    {
        double total;
        total = _price * _quantity;
        
        return total;
    }
    public string GetName()
    {
        return _name;
    }
    public int GetId()
    {
        return _id;
    }
    public int GetQuantity()
    {
        return _quantity;
    }


}