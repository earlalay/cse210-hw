public abstract class Event {
    // attributes
    private string _title;
    private string _description;
    private string _date;
    private string _time;
    private string _address;

    // constructors
    public Event(string title, string description, string date, string time, string address)
    {
        _title = title;
        _description = description;
        _date = date;
        _time = time;
        _address = address;
    }

    // behaviors
    protected string GetEventType()
    {
        string type;

        if (this is Lecture)
        {
            type = "Lecture";
        }
        else if (this is Reception)
        {
            type = "Reception";
        }
        else if (this is Outdoor)
        {
            type = "Outdoor Event";
        }
        else
        {
            type = "Event";
        }

        return type;
    }

    protected string GetDateAndTime()
    {
        return $"{_date} - {_time}";
    }

    protected string GetTitle()
    {
        return _title;
    }

    protected string GetDescription()
    {
        return _description;
    }

    protected string GetAddress()
    {
        return _address;
    }

    public string StandardMessage()
    {
        return $"{_title}: {_description}\n{_date} - {_time}\n{_address}";
    }

    public abstract string FullMessage();

    public string ShortMessage()
    {
        string type = GetEventType();        

        return $"{type}: {_title}, {_date}";
    }
}