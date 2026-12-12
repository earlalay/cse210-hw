public abstract class Activity
{
    // attributes
    private string _date;
    // Length is the duration of the activity in minutes.
    private int _length;

    // constructors
    public Activity(string date, int length)
    {
        _date = date;
        _length = length;
    }

    // behaviors
    protected string GetActivityType()
    {
        string type;

        if (this is Running)
        {
            type = "Running";
        }
        else if (this is StationaryBicycle)
        {
            type = "Stationary Bicycle";
        }
        else if (this is Swimming)
        {
            type = "Swimming";
        }
        else
        {
            type = "Exercise";
        }

        return type;
    }

    protected abstract double GetDistance();

    public string GetSummary()
    {
        string exerciseType = GetActivityType();
        double distance = GetDistance();
        double speed = Math.Round(CalcSpeed(distance), 3);
        double pace = Math.Round(CalcPace(distance), 3);
        return $"{_date} {exerciseType} ({_length} min): Distance {distance} miles, Speed {speed} mph, Pace: {pace} min/mile";
    }

    private double CalcSpeed(double distance)
    {
        return distance / _length * 60;
    }

    private double CalcPace(double distance)
    {
        return _length / distance;
    }
}