class Lecture : Event
{
    // attributes
    private string _speaker;
    private int _capacity;

    // constructors
    public Lecture(string title, string description, string date, string time, string address, string speaker, int capacity) : base(title, description, date, time, address)
    {
        _speaker = speaker;
        _capacity = capacity;
    }

    // behaviors
    public override string FullMessage()
    {
        string type = GetEventType();
        string title = GetTitle();
        string description = GetDescription();
        string dateAndTime = GetDateAndTime();
        string address = GetAddress();

        return $"{type}: {title}\n{description}\nSpeaker: {_speaker}   Capacity: {_capacity}\n{dateAndTime}\n{address}";
    }
}