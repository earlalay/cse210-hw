class Outdoor : Event
{
    // attributes
    private string _weatherForecast;

    // constructors
    public Outdoor(string title, string description, string date, string time, string address, string weatherForecast) : base(title, description, date, time, address)
    {
        _weatherForecast = weatherForecast;
    }

    // behaviors
    public override string FullMessage()
    {
        string type = GetEventType();
        string title = GetTitle();
        string description = GetDescription();
        string dateAndTime = GetDateAndTime();
        string address = GetAddress();

        return $"{type}: {title}\n{description}\nWeather Prediction: {_weatherForecast}\n{dateAndTime}\n{address}";
    }
}