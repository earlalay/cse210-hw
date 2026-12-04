class Product
{
    // attributes
    private string _name;
    private int _productId;
    private double _price;
    private int _quantity;

    // constructors
    public Product (string name, int productId, double price, int quantity)
    {
        _name = name;
        _productId = productId;
        _price = price;
        _quantity = quantity;
    }

    // behaviors
    public string GetName()
    {
        return _name;
    }
    
    public int GetProductId()
    {
        return _productId;
    }

    public double TotalCost()
    {
        return _price * _quantity;
    }
}