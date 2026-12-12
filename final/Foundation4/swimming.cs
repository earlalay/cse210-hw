class Swimming : Activity
{
    // attributes
    private double _laps;

    // constructors
    public Swimming(string date, int length, double laps): base(date, length)
    {
        _laps = laps;
    }

    // behaviors
    protected override double GetDistance()
    {
        double distance = _laps * 50 / 1000 * 0.62;
        return distance;
    }
}