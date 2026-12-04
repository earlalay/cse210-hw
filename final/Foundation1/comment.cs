class Comment
{
    // attributes
    private string _name;
    private string _commentText;

    // constructors
    public Comment (string name, string commentText)
    {
        _name = name;
        _commentText = commentText;
    }

    public string GetCommentInfo()
    {
        return $"{_name}: {_commentText}";
    }
}