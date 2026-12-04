class Customer
{
    // attributes
    private string _name;
    private Address _address;

    // constructors
    public Customer (string name, Address address)
    {
        _name = name;
        _address = address;
    }

    // behaviors
    public string GetName()
    {
        return _name;
    }

    public string GetAddress()
    {
        return _address.GetAddress();
    }
    public bool IsUSA()
    {
        return _address.IsUSA();
    }
}