class Video
{
    // attributes
    private string _title;
    private string _author;
    private int _length;
    private List<Comment> _comments = [];

    // constructors
    public Video (string title, string author, int length)
    {
        _title = title;
        _author = author;
        _length = length;
    }

    // behaviors
    public void AddComment(Comment comment)
    {
        _comments.Add(comment);
    }
    public int GetNumComments()
    {
        return _comments.Count();
    }

    public void DisplayVideoInfo()
    {
        Console.WriteLine($"Video Title: {_title}");
        Console.WriteLine($"By: {_author}");
        Console.WriteLine($"Length: {_length} secs");
        Console.WriteLine("Comments:");

        foreach (Comment comment in _comments)
        {
            string commentInfo = comment.GetCommentInfo();
            Console.WriteLine($"  {commentInfo}");
        }
        Console.WriteLine();
    }
}