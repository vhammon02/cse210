public class Order
{
    //variables
    private Customer _customer;
    private List<Product> _products;


    //constructor
    public Order(Customer customer, List<Product> products){
        _customer = customer;
        _products = products;
    }

    //methods
    public double CalculateTotalCost()
    {
        double total = 0;
        foreach(Product product in _products)
        {
            total += product.GetProductTotal();
        }
        if (_customer.GetIsInUSA() == true)
        {
            total += 5;
        }
        else
        {
            total += 35;
        }

        return total;
    }

    public string GetPackingLabel()
    {
        string packingLabel = "";
        foreach (Product product in _products)
        {
            packingLabel += $"{product.GetName()} | {product.GetId()}\n";
        }
        return packingLabel;
    }
    public string GetShippingLabel()
    {
        return $"{_customer.GetName()}\n{_customer.GetAddress()}";
    }

}
