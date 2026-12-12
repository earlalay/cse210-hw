class StationaryBicycle : Activity
{
    // attributes
    private double _distance;

    // constructors
    public StationaryBicycle(string date, int length, double distance): base(date, length)
    {
        _distance = distance;
    }

    // behaviors
    protected override double GetDistance()
    {
        return _distance;
    }
}