class Address
{
    // attributes
    private string _streetAddress;
    private string _city;
    private string _stateOrProvince;
    private string _country;

    // constructors
    public Address (string streetAddress, string city, string stateOrProvince, string country)
    {
        _streetAddress = streetAddress;
        _city = city;
        _stateOrProvince = stateOrProvince;
        _country = country;
    }

    // behaviors
    public bool IsUSA()
    {
        return _country == "United States of America";
    }

    public string GetAddress()
    {
        return $"{_streetAddress}, {_city},\n         {_stateOrProvince}, {_country}";
    }
}