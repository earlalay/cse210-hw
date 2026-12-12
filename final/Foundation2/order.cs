class Order
{
    // attributes
    private List<Product> _products = [];
    private Customer _customer;

    // constructors
    public Order(List<Product> products, Customer customer)
    {
        _products = products;
        _customer = customer;
    }

    // behaviors
    public double TotalPrice()
    {
        int shipping;
        if (_customer.IsUSA())
        {
            shipping = 5;
        }
        else
        {
            shipping = 35;
        }

        double total = shipping;

        foreach (Product product in _products)
        {
            total += product.TotalCost();
        }

        return total;
    }

    public string PackingLabel()
    {
        string packingLabel = "";

        foreach (Product product in _products)
        {
            string name = product.GetName();
            int productId = product.GetProductId();
            packingLabel += $"Product: {name}  |  Product ID: {productId}\n";
        }

        return packingLabel;
    }

    public string ShippingLabel()
    {
        string name = _customer.GetName();
        string address = _customer.GetAddress();

        return $"Customer: {name}\nAddress: {address}";
    }
}