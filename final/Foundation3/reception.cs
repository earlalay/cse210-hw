class Reception : Event
{
    // attributes
    private string _email;

    // constructors
    public Reception(string title, string description, string date, string time, string address, string email) : base(title, description, date, time, address)
    {
        _email = email;
    }

    // behaviors
    public override string FullMessage()
    {
        string type = GetEventType();
        string title = GetTitle();
        string description = GetDescription();
        string dateAndTime = GetDateAndTime();
        string address = GetAddress();

        return $"{type}: {title}\n{description}\nRSVP @ {_email}\n{dateAndTime}\n{address}";
    }
}